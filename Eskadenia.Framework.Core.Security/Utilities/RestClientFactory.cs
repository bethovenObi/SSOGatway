using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.Runtime.InteropServices;

namespace Eskadenia.Framework.Core.Security
{
 
    public class RestClientFactory
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<RestClientFactory> _logger;
        private readonly Dictionary<string, string> _persistentCookies;

        public RestClientFactory(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, ILogger<RestClientFactory> logger = null)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _logger = logger;
            _persistentCookies = new Dictionary<string, string>();
        }

        /// <summary>
        /// Creates a safe, per-request HttpRequestMessage with enhanced header injection
        /// </summary>
        public HttpRequestMessage CreateRequest(HttpMethod method, string uri)
        {
            var requestMessage = new HttpRequestMessage(method, uri);
            var context = _httpContextAccessor.HttpContext;

            try
            {
                // Add EIAM-specific headers based on provider type
                if (CoreIntegrationConfigurationManager.IsEiamProvider)
                {
                    InjectEiamHeaders(requestMessage, context);
                }
                else
                {
                    InjectCoreHeaders(requestMessage, context);
                }

                // Log request creation if enabled
                if (CoreIntegrationConfigurationManager.EiamEnableRequestLogging)
                {
                    LogRequestCreation(requestMessage);
                }
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"Error creating request: {ex.Message}");
                _logger?.LogError(ex, "Failed to create HTTP request for {Method} {Uri}", method, uri);
                throw;
            }

            return requestMessage;
        }

        /// <summary>
        /// Injects EIAM-specific headers with enhanced authentication and organization context
        /// </summary>
        private void InjectEiamHeaders(HttpRequestMessage requestMessage, HttpContext context)
        {
            // Handle cookie-based authentication
            InjectAuthenticationCookies(requestMessage, context);

            // Inject required EIAM headers
            var organizationid =Convert.ToInt32( context.Request.Headers.FirstOrDefault(a => a.Key == "organizationid").Value);
            var applicationid = Convert.ToInt32(context.Request.Headers.FirstOrDefault(a => a.Key == "applicationid").Value);
            var branchid = Convert.ToInt32(context.Request.Headers.FirstOrDefault(a => a.Key == "branchid").Value);
            var eiamHeaders = CoreIntegrationConfigurationManager.GetEiamHeaders(applicationid, organizationid, branchid);
            
            foreach (var header in eiamHeaders)
            {
                if (!string.IsNullOrEmpty(header.Value))
                {
                    requestMessage.Headers.Add(header.Key, header.Value);
                }
            }

            // Extract organization and branch from token claims if available
            if (context?.User?.Identity?.IsAuthenticated == true)
            {
                var organizationId = ExtractClaimValue(context, "OrganizationId");
                var branchId = ExtractClaimValue(context, "BranchId");
                var cultureCode = ExtractClaimValue(context, "CultureCode");

                if (!string.IsNullOrEmpty(organizationId))
                    requestMessage.Headers.Remove("OrganizationId");
                    requestMessage.Headers.Add("OrganizationId", organizationId);

                if (!string.IsNullOrEmpty(branchId))
                    requestMessage.Headers.Remove("BranchId");
                    requestMessage.Headers.Add("BranchId", branchId);

                if (!string.IsNullOrEmpty(cultureCode))
                    requestMessage.Headers.Remove("CultureCode");
                    requestMessage.Headers.Add("CultureCode", cultureCode);
            }

            // Add request tracking headers
            requestMessage.Headers.Add("X-Request-Id", Guid.NewGuid().ToString());
            requestMessage.Headers.Add("X-Timestamp", DateTimeOffset.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
            
            requestMessage.Headers.Add("User-Agent", "EIAM-Gateway-Client/1.1");
        }

        private void InjectAuthenticationCookies(HttpRequestMessage requestMessage, HttpContext context)
        {
            var cookieValues = new List<string>();

            if (context != null)
            {             
                var tokenCookie = context.Request.Cookies[CoreIntegrationConfigurationManager.SecurityPlatformTokenCookie];
                var refreshCookie = context.Request.Cookies[CoreIntegrationConfigurationManager.SecurityPlatformRefreshCookie];
                var cookiemenu = context.Request.Cookies[CoreIntegrationConfigurationManager.cookiemenu];
                if (!string.IsNullOrEmpty(tokenCookie))
                {
                    cookieValues.Add($"{CoreIntegrationConfigurationManager.SecurityPlatformTokenCookie}={tokenCookie}");
                    _persistentCookies[CoreIntegrationConfigurationManager.SecurityPlatformTokenCookie] = tokenCookie;
                }

                if (!string.IsNullOrEmpty(refreshCookie))
                {
                    cookieValues.Add($"{CoreIntegrationConfigurationManager.SecurityPlatformRefreshCookie}={refreshCookie}");
                    _persistentCookies[CoreIntegrationConfigurationManager.SecurityPlatformRefreshCookie] = refreshCookie;
                }
                if (!string.IsNullOrEmpty(cookiemenu))
                {
                    cookieValues.Add($"{CoreIntegrationConfigurationManager.cookiemenu}={cookiemenu}");
                    _persistentCookies[CoreIntegrationConfigurationManager.cookiemenu] = cookiemenu;
                }
            }

          
            if (cookieValues.Count == 0)
            {
                foreach (var persistentCookie in _persistentCookies)
                {
                    cookieValues.Add($"{persistentCookie.Key}={persistentCookie.Value}");
                }
            }

            if (cookieValues.Count > 0)
            {
                requestMessage.Headers.Add("Cookie", string.Join("; ", cookieValues));
            }
        }

        /// <summary>
        /// Injects Core API headers for non-EIAM providers
        /// </summary>
        private void InjectCoreHeaders(HttpRequestMessage requestMessage, HttpContext context)
        {
            string token = null;

            if (context.Request.Headers.TryGetValue("Authorization", out var authHeader) && !string.IsNullOrWhiteSpace(authHeader))
            {
                token = authHeader.ToString().Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase).Trim();
            }

            if (string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(CoreIntegrationConfigurationManager.LongLifeToken))
            {
                token = CoreIntegrationConfigurationManager.LongLifeToken;
            }

            if (!string.IsNullOrEmpty(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }


        /// <summary>
        /// Enhanced request sender with retry logic and comprehensive error handling
        /// </summary>
        public HttpResponseMessage SendRequest(HttpMethod method, string uri, HttpContent content = null)
        {
            return SendRequestAsync(method, uri, content).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Async version of SendRequest with enhanced retry mechanism
        /// </summary>
        public async Task<HttpResponseMessage> SendRequestAsync(HttpMethod method, string uri, HttpContent content = null, CancellationToken cancellationToken = default)
        {
            var attempt = 0;
            var maxAttempts = CoreIntegrationConfigurationManager.EiamRetryCount + 1;
            Exception lastException = null;

            while (attempt < maxAttempts)
            {
                try
                {
                    var client = CreateHttpClient();
                    var request = CreateRequest(method, uri);

                    if (content != null)
                        request.Content = content;

                    // Log request if enabled
                    if (CoreIntegrationConfigurationManager.EiamEnableRequestLogging)
                    {
                        await LogRequestAsync(request, attempt);
                    }

                    var response = await client.SendAsync(request, cancellationToken);

                    // Log response if enabled
                    if (CoreIntegrationConfigurationManager.EiamEnableResponseLogging)
                    {
                        await LogResponseAsync(response, attempt);
                    }

                    // Handle response cookies
                    ProcessResponseCookies(response);

                    // Check if retry is needed
                    if (ShouldRetry(response, attempt, maxAttempts))
                    {
                        attempt++;
                        await Task.Delay(CalculateRetryDelay(attempt), cancellationToken);
                        continue;
                    }

                    return response;
                }
                catch (Exception ex) when (ShouldRetryException(ex, attempt, maxAttempts))
                {
                    lastException = ex;
                    attempt++;
                    
                    _logger?.LogWarning(ex, "Request attempt {Attempt} failed for {Method} {Uri}, retrying...", 
                        attempt, method, uri);
                    
                    if (attempt < maxAttempts)
                    {
                        await Task.Delay(CalculateRetryDelay(attempt), cancellationToken);
                    }
                }
            }

            // All retries failed
            var errorMessage = $"Request failed after {maxAttempts} attempts: {method} {uri}";
            CoreIntegrationHelper.LogError($"{errorMessage}. Last exception: {lastException?.Message}");
            
            if (lastException != null)
                throw new HttpRequestException(errorMessage, lastException);
            
            throw new HttpRequestException(errorMessage);
        }

        /// <summary>
        /// Creates configured HTTP client with enhanced settings
        /// </summary>
        private HttpClient CreateHttpClient()
        {
            var client = _httpClientFactory.CreateClient("RestClient");
            
            // Set base address
            var baseUrl = CoreIntegrationConfigurationManager.GetEffectiveBaseUrl();
            if (!string.IsNullOrEmpty(baseUrl))
            {
                client.BaseAddress = new Uri(baseUrl);
            }

            // Set timeout
            client.Timeout = TimeSpan.FromSeconds(CoreIntegrationConfigurationManager.EiamTimeout);

            // Configure default headers
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
            client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("deflate"));

            return client;
        }

        /// <summary>
        /// Processes response cookies and updates persistent storage
        /// </summary>
        private void ProcessResponseCookies(HttpResponseMessage response)
        {
            if (response.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders))
            {
                var context = _httpContextAccessor.HttpContext;
                
                foreach (var setCookie in setCookieHeaders)
                {
                    var cookieParts = setCookie.Split(';')[0].Split('=');
                    if (cookieParts.Length == 2)
                    {
                        var name = cookieParts[0].Trim();
                        var value = cookieParts[1].Trim();

                        // Update persistent cookies
                        _persistentCookies[name] = value;

                        // Set cookie in response if context is available
                        if (context != null)
                        {
                            var cookieOptions = new CookieOptions
                            {
                                HttpOnly = true,
                                Secure = CoreIntegrationConfigurationManager.EiamEnforceHttps,
                                SameSite = SameSiteMode.Lax,
                                Expires = DateTimeOffset.UtcNow.AddHours(8),
                                Domain = CoreIntegrationConfigurationManager.CookieDomain
                            };

                            context.Response.Cookies.Append(name, value, cookieOptions);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Determines if a response should trigger a retry
        /// </summary>
        private bool ShouldRetry(HttpResponseMessage response, int attempt, int maxAttempts)
        {
            if (attempt >= maxAttempts - 1) return false;

            // Retry on server errors and specific client errors
            var statusCode = (int)response.StatusCode;
            return statusCode >= 500 || // Server errors
                   statusCode == 408 || // Request timeout
                   statusCode == 429;   // Too many requests
        }

        /// <summary>
        /// Determines if an exception should trigger a retry
        /// </summary>
        private bool ShouldRetryException(Exception ex, int attempt, int maxAttempts)
        {
            if (attempt >= maxAttempts - 1) return false;

            return ex is HttpRequestException ||
                   ex is TaskCanceledException ||
                   ex is TimeoutException;
        }

        /// <summary>
        /// Calculates retry delay with exponential backoff
        /// </summary>
        private int CalculateRetryDelay(int attempt)
        {
            var baseDelay = CoreIntegrationConfigurationManager.EiamRetryDelayMs;
            return baseDelay * (int)Math.Pow(2, attempt - 1); // Exponential backoff
        }

        /// <summary>
        /// Extracts claim value from HTTP context
        /// </summary>
        private string ExtractClaimValue(HttpContext context, string claimType)
        {
            return context?.User?.FindFirst(claimType)?.Value;
        }

        /// <summary>
        /// Logs request creation for debugging
        /// </summary>
        private void LogRequestCreation(HttpRequestMessage request)
        {
            try
            {
                var headers = string.Join(", ", request.Headers.Select(h => $"{h.Key}:{string.Join(",", h.Value)}"));
                CoreIntegrationHelper.LogError($"Request Created: {request.Method} {request.RequestUri} | Headers: {headers}");
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"Failed to log request creation: {ex.Message}");
            }
        }

        /// <summary>
        /// Logs HTTP request details
        /// </summary>
        private async Task LogRequestAsync(HttpRequestMessage request, int attempt)
        {
            try
            {
                var logBuilder = new StringBuilder();
                logBuilder.AppendLine($"[Attempt {attempt + 1}] HTTP Request: {request.Method} {request.RequestUri}");
                
                // Log headers
                foreach (var header in request.Headers)
                {
                    // Don't log sensitive headers
                    if (IsSensitiveHeader(header.Key)) continue;
                    logBuilder.AppendLine($"  {header.Key}: {string.Join(", ", header.Value)}");
                }

                // Log content headers
                if (request.Content != null)
                {
                    foreach (var header in request.Content.Headers)
                    {
                        logBuilder.AppendLine($"  {header.Key}: {string.Join(", ", header.Value)}");
                    }

                    // Log content (be careful with sensitive data)
                    if (ShouldLogContent(request))
                    {
                        var content = await request.Content.ReadAsStringAsync();
                        if (!string.IsNullOrEmpty(content))
                        {
                            logBuilder.AppendLine($"  Content: {TruncateContent(content, 1000)}");
                        }
                    }
                }

                _logger?.LogInformation(logBuilder.ToString());
                CoreIntegrationHelper.LogError(logBuilder.ToString());
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"Failed to log request: {ex.Message}");
            }
        }

        /// <summary>
        /// Logs HTTP response details
        /// </summary>
        private async Task LogResponseAsync(HttpResponseMessage response, int attempt)
        {
            try
            {
                var logBuilder = new StringBuilder();
                logBuilder.AppendLine($"[Attempt {attempt + 1}] HTTP Response: {(int)response.StatusCode} {response.ReasonPhrase}");

                // Log response headers
                foreach (var header in response.Headers)
                {
                    if (IsSensitiveHeader(header.Key)) continue;
                    logBuilder.AppendLine($"  {header.Key}: {string.Join(", ", header.Value)}");
                }

                // Log content headers
                if (response.Content != null)
                {
                    foreach (var header in response.Content.Headers)
                    {
                        logBuilder.AppendLine($"  {header.Key}: {string.Join(", ", header.Value)}");
                    }

                    // Log response content for errors or when explicitly enabled
                    if (!response.IsSuccessStatusCode || CoreIntegrationConfigurationManager.EiamEnableResponseLogging)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (!string.IsNullOrEmpty(content))
                        {
                            logBuilder.AppendLine($"  Content: {TruncateContent(content, 2000)}");
                        }
                    }
                }

                var logLevel = response.IsSuccessStatusCode ? LogLevel.Information : LogLevel.Warning;
                _logger?.Log(logLevel, logBuilder.ToString());
                CoreIntegrationHelper.LogError(logBuilder.ToString());
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"Failed to log response: {ex.Message}");
            }
        }

        /// <summary>
        /// Checks if header contains sensitive information
        /// </summary>
        private bool IsSensitiveHeader(string headerName)
        {
            var sensitiveHeaders = new[] { "authorization", "cookie", "integrationpermission" };
            return sensitiveHeaders.Contains(headerName.ToLowerInvariant());
        }

        /// <summary>
        /// Determines if request content should be logged
        /// </summary>
        private bool ShouldLogContent(HttpRequestMessage request)
        {
            // Don't log content for login requests or other sensitive operations
            var uri = request.RequestUri?.ToString()?.ToLowerInvariant();
            if (uri?.Contains("login") == true || uri?.Contains("password") == true)
                return false;

            return CoreIntegrationConfigurationManager.EiamEnableRequestLogging;
        }

        /// <summary>
        /// Truncates content for logging
        /// </summary>
        private string TruncateContent(string content, int maxLength)
        {
            if (string.IsNullOrEmpty(content) || content.Length <= maxLength)
                return content;

            return content.Substring(0, maxLength) + "... [truncated]";
        }

        /// <summary>
        /// Refreshes authentication cookies from persistent storage
        /// </summary>
        public void RefreshAuthenticationCookies()
        {
            // This method can be called to refresh cookies when needed
            // Implementation would depend on external cookie management system
        }

        /// <summary>
        /// Clears all persistent cookies
        /// </summary>
        public void ClearPersistentCookies()
        {
            _persistentCookies.Clear();
        }

        /// <summary>
        /// Gets current persistent cookies
        /// </summary>
        public Dictionary<string, string> GetPersistentCookies()
        {
            return new Dictionary<string, string>(_persistentCookies);
        }
    }
}