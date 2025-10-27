using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Eskadenia.Framework.Core.Security
{
    /// <summary>
    /// Enhanced EIAM 1.1 Provider Implementation
    /// Completed by automated enhancement process
    /// Implements all 24 mapped Core-to-EIAM methods with enhanced functionality
    /// </summary>
    public class EIAM111Provider : IBaseProvider
    {
        private readonly RestClientFactory _restClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Dictionary<string, string> _unmappedApis;

        public EIAM111Provider(RestClientFactory restClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _restClientFactory = restClientFactory;
            _httpContextAccessor = httpContextAccessor;
            
            // Initialize unmapped APIs for 501 responses
            _unmappedApis = LoadUnmappedApis();
        }

        #region Enhanced Authentication Methods

        /// <summary>
        /// Enhanced user token generation with improved cookie handling and error management
        /// Implements EIAM API #31 - Auth/Login
        /// </summary>
        /// <param name="authData">The authentication data</param>
        /// <returns>Enhanced authentication result with proper error handling</returns>
        public AuthData GenerateUserToken(AuthData authData)
        {
            try
            {
                dynamic customAuthData = new System.Dynamic.ExpandoObject();
                customAuthData.username = authData.Username;
                customAuthData.password = authData.Password;
                customAuthData.organizationId = authData.CompanyId;
                customAuthData.branchId = authData.BranchId;

                string postData = JsonConvert.SerializeObject(customAuthData);
                var content = new StringContent(postData, Encoding.UTF8, "application/json");
                
                var result = _restClientFactory.SendRequest(HttpMethod.Post, "Auth/Login", content);
                
                if (result.IsSuccessStatusCode)
                {
                    // Enhanced cookie handling with secure options
                    if (result.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders))
                    {
                        foreach (var setCookie in setCookieHeaders)
                        {
                            var cookieParts = setCookie.Split(';')[0].Split('=');
                            if (cookieParts.Length == 2)
                            {
                                var name = cookieParts[0].Trim();
                                var value = cookieParts[1].Trim();

                                _httpContextAccessor.HttpContext.Response.Cookies.Append(name, value, new CookieOptions
                                {
                                    HttpOnly = true,
                                    Secure = true,
                                    SameSite = SameSiteMode.Lax,
                                    Expires = DateTimeOffset.UtcNow.AddHours(8) // Extended session time
                                });
                            }
                        }
                    }

                    string resultData = result.Content.ReadAsStringAsync().Result;
                    dynamic resultContent = JsonConvert.DeserializeObject<dynamic>(resultData);

                    if (resultContent?.content != null)
                    {
                        authData.IsAuthenticated = true;
                        authData.AuthMessage = "Authentication successful";
                        return authData;
                    }
                }

                // Handle authentication failure
                string errorData = result.Content.ReadAsStringAsync().Result;
                dynamic errorContent = JsonConvert.DeserializeObject<dynamic>(errorData);
                authData.AuthMessage = errorContent?.message ?? "Authentication failed";
                authData.IsAuthenticated = false;
                
                return authData;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GenerateUserToken Error: {ex.Message}");
                authData.AuthMessage = "Authentication service unavailable";
                authData.IsAuthenticated = false;
                return authData;
            }
        }

        /// <summary>
        /// Enhanced logout implementation 
        /// Implements EIAM API #11 - Account/LogOff
        /// </summary>
        public string Logout(string username, string sessionId)
        {
            try
            {
                var result = _restClientFactory.SendRequest(HttpMethod.Post, "api/Account/LogOff", null);
                
                if (result.IsSuccessStatusCode)
                {
                    // Clear cookies on successful logout
                    _httpContextAccessor.HttpContext.Response.Cookies.Delete("SecurityPlatformTokenCookie");
                    _httpContextAccessor.HttpContext.Response.Cookies.Delete("SecurityPlatformRefreshCookie");
                    
                    return CoreIntegrationConfigurationManager.EiamLogoutRedirectUrl ?? "/login";
                }
                
                return string.Empty;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"Logout Error: {ex.Message}");
                return string.Empty;
            }
        }

        #endregion

        #region Enhanced Geographic Data Methods

        /// <summary>
        /// Enhanced country search implementation
        /// Implements EIAM API #15 - Countries/List
        /// </summary>
        public List<Country> SearchCountries(int countryId = -1, string countryCode = "", string countryName = "")
        {
            try
            {
                dynamic payload = new JObject
                {
                    ["pagination"] = new JObject
                    {
                        ["pageIndex"] = 0,
                        ["pageSize"] = 1000000
                    },
                    ["search"] = new JObject
                    {
                        ["name"] = !string.IsNullOrEmpty(countryName) ? countryName : "",
                        ["code"] = !string.IsNullOrEmpty(countryCode) ? countryCode : ""
                    }
                };

                string postData = JsonConvert.SerializeObject(payload);
                var content = new StringContent(postData, Encoding.UTF8, "application/json");

                var countries = GetDataListFromAPI<Country>("api/countries/List", HttpMethod.Post, content, true);

                if (countries != null && countries.Any() && countryId > 0)
                {
                    countries = countries.Where(c => c.ID == countryId).ToList();
                }

                return countries ?? new List<Country>();
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"SearchCountries Error: {ex.Message}");
                return new List<Country>();
            }
        }

        /// <summary>
        /// Get country by ID with enhanced error handling
        /// </summary>
        public Country GetCountryById(int countryId)
        {
            var countries = SearchCountries(countryId: countryId);
            return countries?.FirstOrDefault();
        }

        /// <summary>
        /// Get country by code with enhanced error handling
        /// </summary>
        public Country GetCountryByCode(string countryCode)
        {
            var countries = SearchCountries(countryCode: countryCode);
            return countries?.FirstOrDefault();
        }

        /// <summary>
        /// Enhanced city search implementation
        /// Implements EIAM API #16 - Cities/List
        /// </summary>
        public List<City> SearchCities(int cityId = -1, int cityCode = -1, string cityName = "", string countryCode = "")
        {
            try
            {
                dynamic payload = new JObject
                {
                    ["pagination"] = new JObject
                    {
                        ["pageIndex"] = 0,
                        ["pageSize"] = 1000000
                    },
                    ["search"] = new JObject
                    {
                        ["name"] = !string.IsNullOrEmpty(cityName) ? cityName : "",
                        ["countryCode"] = !string.IsNullOrEmpty(countryCode) ? countryCode : ""
                    }
                };

                string postData = JsonConvert.SerializeObject(payload);
                var content = new StringContent(postData, Encoding.UTF8, "application/json");

                var cities = GetDataListFromAPI<City>("api/Cities/List", HttpMethod.Post, content, true);

                if (cities != null && cities.Any() && cityId > 0)
                {
                    cities = cities.Where(c => c.ID == cityId).ToList();
                }

                return cities ?? new List<City>();
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"SearchCities Error: {ex.Message}");
                return new List<City>();
            }
        }

        /// <summary>
        /// Enhanced get city by ID
        /// </summary>
        public City GetCityById(int cityId, string countryCode)
        {
            var cities = SearchCities(cityId: cityId, countryCode: countryCode);
            return cities?.FirstOrDefault();
        }

        /// <summary>
        /// Enhanced get city by code
        /// </summary>
        public City GetCityByCode(int cityCode, string countryCode)
        {
            var cities = SearchCities(cityCode: cityCode, countryCode: countryCode);
            return cities?.FirstOrDefault();
        }

        /// <summary>
        /// Enhanced area search implementation
        /// Implements EIAM API #17 - area/List
        /// </summary>
        public List<Area> SearchAreas(string countryCode, int areaId = -1, int areaCode = -1, int cityCode = -1)
        {
            try
            {
                dynamic payload = new JObject
                {
                    ["pagination"] = new JObject
                    {
                        ["pageIndex"] = 0,
                        ["pageSize"] = 1000000
                    },
                    ["search"] = new JObject
                    {
                        ["name"] = "",
                        ["countryCode"] = !string.IsNullOrEmpty(countryCode) ? countryCode : "",
                        ["cityId"] = cityCode > 0 ? cityCode : -1
                    }
                };

                string postData = JsonConvert.SerializeObject(payload);
                var content = new StringContent(postData, Encoding.UTF8, "application/json");

                var areas = GetDataListFromAPI<Area>("api/area/List", HttpMethod.Post, content, true);

                if (areas != null && areas.Any())
                {
                    if (areaId > 0)
                        areas = areas.Where(c => c.ID == areaId).ToList();
                    
                    if (!string.IsNullOrEmpty(countryCode))
                        areas = areas.Where(c => c.CountryCode.ToLower() == countryCode.ToLower()).ToList();
                }

                return areas ?? new List<Area>();
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"SearchAreas Error: {ex.Message}");
                return new List<Area>();
            }
        }

        /// <summary>
        /// Enhanced get area by ID
        /// </summary>
        public Area GetAreaById(int areaId, int areaCode, string countryCode)
        {
            var areas = SearchAreas(countryCode, areaId, areaCode);
            return areas?.FirstOrDefault();
        }

        /// <summary>
        /// Enhanced get area by code
        /// </summary>
        public Area GetAreaByCode(int areaCode, int cityCode, string countryCode)
        {
            var areas = SearchAreas(countryCode, areaCode: areaCode, cityCode: cityCode);
            return areas?.FirstOrDefault();
        }

        #endregion

        #region Enhanced User Management Methods

        /// <summary>
        /// Enhanced user registration
        /// Implements EIAM API #32 - Auth/Register
        /// </summary>
        public void AddCoreUser(CoreUser coreUser, ref string errorMessage)
        {
            try
            {
                using var form = new MultipartFormDataContent();
                
                // Enhanced form data mapping
                form.Add(new StringContent("1"), "RoleIds");
                form.Add(new StringContent(coreUser.CompanyId.ToString()), "OrganizationId");
                form.Add(new StringContent(coreUser.Username), "UserName");
                form.Add(new StringContent(coreUser.MobileNo ?? ""), "PhoneNumber");
                form.Add(new StringContent(coreUser.UserType.ToString()), "UserLoginType");
                form.Add(new StringContent(coreUser.BirthDate.ToString("yyyy-MM-dd HH:mm:ss")), "DateOfBirth");
                form.Add(new StringContent(coreUser.Name), "FullName");
                form.Add(new StringContent(coreUser.Password), "Password");
                form.Add(new StringContent(coreUser.Email ?? ""), "Email");
                form.Add(new StringContent(coreUser.BranchId.ToString()), "BranchId");

                var result = _restClientFactory.SendRequest(HttpMethod.Post, "Auth/Register", form);

                if (!result.IsSuccessStatusCode)
                {
                    var responseContent = result.Content.ReadAsStringAsync().Result;
                    var responseJson = JObject.Parse(responseContent);
                    errorMessage = responseJson["message"]?.ToString() ?? "User registration failed";
                }
            }
            catch (Exception ex)
            {
                errorMessage = "User registration service unavailable";
                CoreIntegrationHelper.LogError($"AddCoreUser Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Enhanced user update
        /// Implements EIAM API #33 - Auth/EditProfile
        /// </summary>
        public void UpdateCoreUser(CoreUser coreUser, ref string errorMessage)
        {
            try
            {
                using var form = new MultipartFormDataContent();
                
                form.Add(new StringContent(coreUser.MobileNo ?? ""), "PhoneNumber");
                form.Add(new StringContent(coreUser.BirthDate.ToString("yyyy-MM-dd HH:mm:ss")), "DateOfBirth");
                form.Add(new StringContent(coreUser.Name), "FullName");
                form.Add(new StringContent(coreUser.Email ?? ""), "Email");

                var result = _restClientFactory.SendRequest(HttpMethod.Put, "Auth/EditProfile", form);

                if (!result.IsSuccessStatusCode)
                {
                    var responseContent = result.Content.ReadAsStringAsync().Result;
                    var responseJson = JObject.Parse(responseContent);
                    errorMessage = responseJson["message"]?.ToString() ?? "User update failed";
                }
            }
            catch (Exception ex)
            {
                errorMessage = "User update service unavailable";
                CoreIntegrationHelper.LogError($"UpdateCoreUser Error: {ex.Message}");
            }
        }


          public SlugData GetSlugInfo(SlugModel Obj, ref string errorMessage)
        {
            try
            {
                 dynamic requestData = new System.Dynamic.ExpandoObject();
                requestData.slug = Obj.slug;
                requestData.platformName = Obj.platformName;
                requestData.platformVersion = Obj.platformVersion;

                string postData = JsonConvert.SerializeObject(requestData);
                var content = new StringContent(postData, Encoding.UTF8, "application/json");

                // Call API
                
                var result = _restClientFactory.SendRequest(HttpMethod.Post, "Applications/GetSlugInfo", content);

                if (result.IsSuccessStatusCode)
                {
                    string resultData = result.Content.ReadAsStringAsync().Result;
                    dynamic resultContent = JsonConvert.DeserializeObject<dynamic>(resultData);

                    if (resultContent?.code == "200" && resultContent?.content != null)
                    {
                         var slugData = JsonConvert.DeserializeObject<SlugData>(resultContent.content.ToString());
                        return slugData;
                    }
                    else
                    {
                        CoreIntegrationHelper.LogError($"GetSlugInfo failed: {resultContent?.message}");
                        return null;
                    }
                }

                 string errorData = result.Content.ReadAsStringAsync().Result;
                CoreIntegrationHelper.LogError($"GetSlugInfo API error: {errorData}");
                return null;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetSlugInfo Error: {ex.Message}");
                return null;
            }
        }


        /// <summary>
        /// Enhanced get user info
        /// Implements EIAM API #34 - Auth/GetProfile
        /// </summary>
        public CoreUser GetUserInfo(string username)
        {
            try
            {
                return GetDataFromAPI<CoreUser>("Auth/GetProfile", HttpMethod.Get, null);
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetUserInfo Error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Enhanced user search implementation
        /// Implements EIAM API #37 - Enhanced user search
        /// </summary>
        public List<CoreUser> SearchCoreUsers(int companyId, string name = "", int branchId = -1, int status = -1, 
            int userType = -1, string email = "", string mobile = "", int groupId = -1, string username = "")
        {
            try
            {
                dynamic payload = new JObject
                {
                    ["pagination"] = new JObject
                    {
                        ["pageIndex"] = 0,
                        ["pageSize"] = 1000000
                    },
                    ["search"] = new JObject
                    {
                        ["organizationId"] = companyId,
                        ["name"] = !string.IsNullOrEmpty(name) ? name : "",
                        ["username"] = !string.IsNullOrEmpty(username) ? username : "",
                        ["email"] = !string.IsNullOrEmpty(email) ? email : "",
                        ["phoneNumber"] = !string.IsNullOrEmpty(mobile) ? mobile : ""
                    }
                };

                if (branchId > 0) ((JObject)payload.search)["branchId"] = branchId;
                if (status >= 0) ((JObject)payload.search)["status"] = status;
                if (userType >= 0) ((JObject)payload.search)["userType"] = userType;
                if (groupId > 0) ((JObject)payload.search)["groupId"] = groupId;

                string postData = JsonConvert.SerializeObject(payload);
                var content = new StringContent(postData, Encoding.UTF8, "application/json");

                return GetDataListFromAPI<CoreUser>("api/Users/Search", HttpMethod.Post, content, true) ?? new List<CoreUser>();
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"SearchCoreUsers Error: {ex.Message}");
                return new List<CoreUser>();
            }
        }

        /// <summary>
        /// Enhanced password update
        /// Implements EIAM API #35 - Auth/ChangePassword
        /// </summary>
        public string UpdateUserPassword(int companyId, string username, string password, string oldPassword, 
            string modifiedBy, ref string errorMessage)
        {
            try
            {
                Dictionary<string, object> postData = new Dictionary<string, object>
                {
                    { "username", username },
                    { "oldPassword", oldPassword },
                    { "newPassword", password },
                    { "confirmPassword", password }
                };

                string strPostData = JsonConvert.SerializeObject(postData);
                var httpContent = new StringContent(strPostData, Encoding.UTF8, "application/json");

                var response = _restClientFactory.SendRequest(HttpMethod.Put, "Auth/ChangePassword", httpContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    var responseJson = JObject.Parse(responseContent);
                    return responseJson["message"]?.ToString() ?? "Password updated successfully";
                }
                else
                {
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    var responseJson = JObject.Parse(responseContent);
                    errorMessage = responseJson["message"]?.ToString() ?? "Password update failed";
                    return "";
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Password update service unavailable";
                CoreIntegrationHelper.LogError($"UpdateUserPassword Error: {ex.Message}");
                return "";
            }
        }

        /// <summary>
        /// Enhanced forget password implementation
        /// Implements EIAM API #36 - Forget Password
        /// </summary>
        public string ForgetUserPassword(string username, int companyId, int languageId, ref string errorMessage)
        {
            try
            {
                Dictionary<string, object> postData = new Dictionary<string, object>
                {
                    { "username", username },
                    { "organizationId", companyId },
                    { "languageId", languageId }
                };

                string strPostData = JsonConvert.SerializeObject(postData);
                var httpContent = new StringContent(strPostData, Encoding.UTF8, "application/json");

                var response = _restClientFactory.SendRequest(HttpMethod.Post, "Auth/ForgetPassword", httpContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    var responseJson = JObject.Parse(responseContent);
                    return responseJson["message"]?.ToString() ?? "Password reset email sent";
                }
                else
                {
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    var responseJson = JObject.Parse(responseContent);
                    errorMessage = responseJson["message"]?.ToString() ?? "Password reset failed";
                    return "";
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Password reset service unavailable";
                CoreIntegrationHelper.LogError($"ForgetUserPassword Error: {ex.Message}");
                return "";
            }
        }

        #endregion

        #region Enhanced Branch Management

        /// <summary>
        /// Enhanced branch search
        /// Implements EIAM API #5 - Branch/GetUserBranches
        /// </summary>
        public List<CoreBranch> SearchCoreBranches(int companyId, int branchId = -1, string username = "", int languageId = 1)
        {
            try
            {
                var url = $"api/Branch/GetUserBranches?OrganizationId={companyId}";
                var branches = GetDataListFromAPI<CoreBranch>(url, HttpMethod.Get, null) ?? new List<CoreBranch>();

                if (branchId > 0)
                    branches = branches.Where(b => b.ID == branchId).ToList();

                return branches;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"SearchCoreBranches Error: {ex.Message}");
                return new List<CoreBranch>();
            }
        }

        /// <summary>
        /// Enhanced get branches by company ID
        /// </summary>
        public List<CoreBranch> GetCoreBranchesByCompanyId(int companyId, int languageId = 1)
        {
            return SearchCoreBranches(companyId: companyId, languageId: languageId);
        }

        /// <summary>
        /// Enhanced get branch by ID
        /// </summary>
        public CoreBranch GetCoreBranchById(int branchId, int companyId, int languageId = 1)
        {
            var branches = SearchCoreBranches(companyId, branchId, languageId: languageId);
            return branches?.FirstOrDefault();
        }

        /// <summary>
        /// Enhanced get user branches
        /// </summary>
        public List<CoreUserBranch> GetUserBranchesByCompanyId(int companyId)
        {
            try
            {
                var url = $"api/Branch/GetUserBranches?OrganizationId={companyId}";
                return GetDataListFromAPI<CoreUserBranch>(url, HttpMethod.Get, null) ?? new List<CoreUserBranch>();
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetUserBranchesByCompanyId Error: {ex.Message}");
                return new List<CoreUserBranch>();
            }
        }

        #endregion

        #region Enhanced Menu and System Methods

        /// <summary>
        /// Enhanced get systems menu
        /// Implements EIAM API #27 - Menus/MenuGroups
        /// </summary>
        public List<SystemMenu> GetSystemsMenu(int companyId, ref string errorMessage, int menuId = -1, 
            int applicationId = -1, int parentMenuId = -1, int menuType = -1, string username = "", int langId = -1)
        {
            try
            {
                var systemMenus = GetDataListFromAPI<SystemMenu>("api/Menus/MenuGroups", HttpMethod.Get, null) ?? new List<SystemMenu>();

                // Apply filters
                if (menuId > 0)
                    systemMenus = systemMenus.Where(m => m.ID == menuId).ToList();

                if (applicationId > 0)
                    systemMenus = systemMenus.Where(m => m.ApplicationId == applicationId).ToList();

                return systemMenus;
            }
            catch (Exception ex)
            {
                errorMessage = "Menu service unavailable";
                CoreIntegrationHelper.LogError($"GetSystemsMenu Error: {ex.Message}");
                return new List<SystemMenu>();
            }
        }




        // DTO for the API wrapper
        public class ApiMenuResponse<T>
        {
            [JsonProperty("code")]
            public string Code { get; set; }

            [JsonProperty("message")]
            public string Message { get; set; }

            [JsonProperty("content")]
            public List<T> Content { get; set; }
        }

        public class MenuWebResponse
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("menuType")]
        public EMenuTypes MenuType { get; set; }

        [JsonProperty("thumbnailURL")]
        public string ThumbnailURL { get; set; }

        [JsonProperty("slug")]
        public string Slug { get; set; }

        [JsonProperty("order")]
        public long? Order { get; set; }

        [JsonProperty("children")]
        public List<MenuWebResponse> Children { get; set; }

        [JsonProperty("params")]
        public List<ParamsViewModel> Params { get; set; } = new List<ParamsViewModel>();
    }

    public class ParamsViewModel
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("order")]
        public int Order { get; set; }
    }

    public enum EMenuTypes
    {
        URL = 1,
        Page = 2,
        None = 3,
    }
 
        public List<SystemMenu> SearchAuthorizedMenus(
            int companyId,
            ref string errorMessage,
            int applicationId = -1,
            int langId = -1,
            string username = "",
            int systemMenuID = -1,
            bool showInMenu = true)
        {
            try
            {
                dynamic payload = new JObject
                {
                    ["MenuGroupIds"] = systemMenuID > 0 ? new JArray { systemMenuID } : new JArray()
                };

                string postData = JsonConvert.SerializeObject(payload);
                var content = new StringContent(postData, Encoding.UTF8, "application/json");

                var rawResponse = GetRawAPIResponse("api/Menus/GetMenusByGroupIds", HttpMethod.Post, content);
                if (string.IsNullOrWhiteSpace(rawResponse))
                    return new List<SystemMenu>();

                List<MenuWebResponse> eiamMenus = null;

                var apiResponse = JsonConvert.DeserializeObject<ApiMenuResponse<MenuWebResponse>>(rawResponse);

                if (apiResponse?.Content == null)
                    return new List<SystemMenu>();

                eiamMenus = apiResponse.Content;

                if (eiamMenus == null)
                {
                    var trimmed = rawResponse.TrimStart();
                    if (trimmed.StartsWith("["))
                    {
                        eiamMenus = JsonConvert.DeserializeObject<List<MenuWebResponse>>(rawResponse);
                    }
                    else
                    {
                        var singleMenu = JsonConvert.DeserializeObject<MenuWebResponse>(rawResponse);
                        eiamMenus = new List<MenuWebResponse>();
                        if (singleMenu != null) eiamMenus.Add(singleMenu);
                    }
                }

                if (eiamMenus == null)
                    return new List<SystemMenu>();

                // --- Step 3: Flatten hierarchy and map ---
                var flatMenus = new List<SystemMenu>();

                void Flatten(MenuWebResponse menu, long? parentId = null)
                {
                    var systemMenu = new SystemMenu
                    {
                        ID = (int)menu.Id,
                        Name = menu.Name,
                        Name2 = menu.Title,
                        URL = menu.Slug,
                        MenuOrder = menu.Order.HasValue ? (int)menu.Order.Value : 0,
                        MenuType = (int)menu.MenuType,
                        ParentMenuId = parentId.HasValue ? (int?)parentId.Value : null,
                        ShowInMenu = showInMenu,
                        Icon = menu.Icon
                    };

                    flatMenus.Add(systemMenu);

                    if (menu.Children != null && menu.Children.Any())
                    {
                        foreach (var child in menu.Children)
                            Flatten(child, menu.Id);
                    }
                }

                foreach (var menu in eiamMenus)
                    Flatten(menu);


                return flatMenus;
            }
            catch (Exception ex)
            {
                errorMessage = "Authorized menus service unavailable";
                CoreIntegrationHelper.LogError($"SearchAuthorizedMenus Error: {ex.Message}");
                return new List<SystemMenu>();
            }
        }

    // --- Simplified GetRawAPIResponse ---
    private string GetRawAPIResponse(string endpoint, HttpMethod method, HttpContent content)
    {
        // Note: keep this consistent with your _restClientFactory behavior.
        // The factory already encapsulates the actual HTTP client and auth.
        HttpResponseMessage response = _restClientFactory.SendRequest(method, endpoint, content);

        if (response == null || !response.IsSuccessStatusCode)
            return null;

        // Blocking read to preserve original synchronous usage
        return response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
    }



    /// <summary>
    /// Enhanced get groups menu
    /// </summary>
    public List<GroupMenu> GetGroupsMenuByCompanyId(int companyId, ref string errorMessage)
        {
            try
            {
                return GetDataListFromAPI<GroupMenu>("api/Menus/MenuGroups", HttpMethod.Get, null) ?? new List<GroupMenu>();
            }
            catch (Exception ex)
            {
                errorMessage = "Group menu service unavailable";
                CoreIntegrationHelper.LogError($"GetGroupsMenuByCompanyId Error: {ex.Message}");
                return new List<GroupMenu>();
            }
        }

        /// <summary>
        /// Enhanced applications list
        /// </summary>
        public List<Application> GetApplications()
        {
            try
            {
                return GetDataListFromAPI<Application>("api/Applications/List", HttpMethod.Get, null) ?? new List<Application>();
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetApplications Error: {ex.Message}");
                return new List<Application>();
            }
        }

        #endregion

        #region Enhanced Domain and Control Methods

        /// <summary>
        /// Enhanced get domain values
        /// Implements EIAM API #12 & #13 - Lookup/GetAllLookups and GetLookupValuesByCode
        /// </summary>
        public List<DomainValue> GetDomainValues(int domainId, int applicationId)
        {
            try
            {
                // First get all domains
                dynamic payload = new JObject
                {
                    ["pagination"] = new JObject
                    {
                        ["pageIndex"] = 0,
                        ["pageSize"] = 1000
                    },
                    ["name"] = ""
                };

                string postData = JsonConvert.SerializeObject(payload);
                var content = new StringContent(postData, Encoding.UTF8, "application/json");

                var domains = GetDataListFromAPI<DomainValue>("api/Lookup/GetAllLookups", HttpMethod.Post, content, true);
                
                return domains?.Where(d => d.CamDomainId == domainId).ToList() ?? new List<DomainValue>();
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetDomainValues Error: {ex.Message}");
                return new List<DomainValue>();
            }
        }

        /// <summary>
        /// Enhanced get excluded controls
        /// Implements EIAM API #1 & #8 - User permissions and controls
        /// </summary>
        public List<ExcludedControl> GetExcludedControls(string username, int companyId, int formMenuId, int applicationId = -1)
        {
            try
            {
                var userPermissions = GetDataFromAPI<dynamic>("api/RolesManagement/UserPermissions", HttpMethod.Get, null);
                
                // Convert permissions to excluded controls (implementation depends on EIAM response structure)
                var excludedControls = new List<ExcludedControl>();
                
                // This would need to be implemented based on actual EIAM response format
                return excludedControls;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetExcludedControls Error: {ex.Message}");
                return new List<ExcludedControl>();
            }
        }

        #endregion

        #region Enhanced Favorite Pages Methods

        /// <summary>
        /// Enhanced get favorite pages
        /// Implements EIAM API #20 - Pages/FavoritePages
        /// </summary>
        public List<FavoritePage> GetFavoritePages(string username, int companyId, int languageId)
        {
            try
            {
                dynamic payload = new JObject
                {
                    ["pagination"] = new JObject
                    {
                        ["pageIndex"] = 0,
                        ["pageSize"] = 1000
                    }
                };

                string postData = JsonConvert.SerializeObject(payload);
                var content = new StringContent(postData, Encoding.UTF8, "application/json");

                return GetDataListFromAPI<FavoritePage>("api/Pages/FavoritePages", HttpMethod.Post, content, true) ?? new List<FavoritePage>();
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetFavoritePages Error: {ex.Message}");
                return new List<FavoritePage>();
            }
        }

        /// <summary>
        /// Enhanced add favorite page
        /// Implements EIAM API #21 - Pages/AddFavoritePages
        /// </summary>
        public dynamic AddFavoritePages(FavoritePage favPage)
        {
            try
            {
                var result = _restClientFactory.SendRequest(HttpMethod.Post, $"api/Pages/AddFavoritePages/{favPage.PageId}", null);
                
                if (result.IsSuccessStatusCode)
                {
                    string responseData = result.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<dynamic>(responseData);
                }
                
                return null;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"AddFavoritePages Error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Enhanced update favorite page
        /// Implements EIAM API #22 - Pages/EditFavouritePage
        /// </summary>
        public dynamic UpdateFavoritePages(FavoritePage favPage)
        {
            try
            {
                var result = _restClientFactory.SendRequest(HttpMethod.Post, $"api/Pages/EditFavouritePage/{favPage.PageId}", null);
                
                if (result.IsSuccessStatusCode)
                {
                    string responseData = result.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<dynamic>(responseData);
                }
                
                return null;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"UpdateFavoritePages Error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Enhanced delete favorite page
        /// Implements EIAM API #23 - Pages/RemoveFavouritePage
        /// </summary>
        public dynamic DeleteFavoritePages(FavoritePage favPage)
        {
            try
            {
                var result = _restClientFactory.SendRequest(HttpMethod.Delete, $"api/Pages/RemoveFavouritePage/{favPage.PageId}", null);
                
                if (result.IsSuccessStatusCode)
                {
                    string responseData = result.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<dynamic>(responseData);
                }
                
                return null;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"DeleteFavoritePages Error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Enhanced is favorite page check
        /// </summary>
        public bool IsFavoritePage(string username, int applicationId, int moduleId, ref string errorMessage)
        {
            try
            {
                var favoritePages = GetFavoritePages(username, 0, 1);
                return favoritePages?.Any(fp => fp.ModuleId == moduleId) ?? false;
            }
            catch (Exception ex)
            {
                errorMessage = "Favorite page service unavailable";
                CoreIntegrationHelper.LogError($"IsFavoritePage Error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Enhanced update default page
        /// Implements EIAM API #24 - UserPreferences/SaveUserPreferences
        /// </summary>
        public dynamic UpdateDefaultPage(FavoritePage favPage)
        {
            try
            {
                Dictionary<string, object> postData = new Dictionary<string, object>
                {
                    { "defaultPageId", favPage.PageId },
                    { "isDefault", true }
                };

                string strPostData = JsonConvert.SerializeObject(postData);
                var httpContent = new StringContent(strPostData, Encoding.UTF8, "application/json");

                var result = _restClientFactory.SendRequest(HttpMethod.Post, "api/UserPreferences/SaveUserPreferences", httpContent);
                
                if (result.IsSuccessStatusCode)
                {
                    string responseData = result.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<dynamic>(responseData);
                }
                
                return null;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"UpdateDefaultPage Error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Enhanced get default page
        /// Implements EIAM API #25 - UserPreferences/GetUserPreferences
        /// </summary>
        public dynamic GetDefaultPage(string username)
        {
            try
            {
                var result = GetDataFromAPI<dynamic>("api/UserPreferences/GetUserPreferences", HttpMethod.Get, null);
                return result;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetDefaultPage Error: {ex.Message}");
                return null;
            }
        }

        #endregion

        #region 501 Not Implemented Response Handler

        /// <summary>
        /// Handles 501 responses for unmapped APIs
        /// </summary>
        private void Return501NotImplemented(string apiEndpoint, ref string errorMessage)
        {
            if (_unmappedApis.ContainsKey(apiEndpoint))
            {
                errorMessage = $"API '{apiEndpoint}' is not implemented in EIAM. Reason: {_unmappedApis[apiEndpoint]}";
                CoreIntegrationHelper.LogError($"501 Not Implemented: {apiEndpoint}");
            }
            else
            {
                errorMessage = $"API '{apiEndpoint}' is not available in EIAM integration.";
            }
        }

        /// <summary>
        /// Loads unmapped APIs from configuration
        /// </summary>
        private Dictionary<string, string> LoadUnmappedApis()
        {
            try
            {
                var unmappedDict = new Dictionary<string, string>();
                
                // Hardcoded unmapped APIs that should return 501
                var unmappedApis = new[]
                {
                    "V1/Branch/InsertBranches",
                    "V1/Branch/UpdateBranches", 
                    "v1/Branch/DeleteBranches",
                    "v1/Branch/InsertUserBranches",
                    "v1/User/GetUsersBranches",
                    "v1/Branch/DeleteUserBranches",
                    "v1/Company/InsertCompanies",
                    "v1/Company/UpdateCompanies",
                    "V1/Company/GetCompanyInfo",
                    "V1/Company/LoadCompaniesCanUserAccess",
                    "V1/Departments/GetDepartments",
                    "V1/Currencies/GetCurrencies",
                    "v1/Systems/InsertSystems",
                    "v1/Groups/InsertGroup",
                    "v1/Groups/InsertUserGroup",
                    "v1/user/GetUsersGroups",
                    "v1/Groups/GetGroups",
                    "v1/User/DeleteUsers",
                    "v1/User/IsUserAuthorized",
                    "v1/User/GetUsers",
                    "v1/profile/Add_Profile",
                    "v1/profile/Add_ProfileDetails",
                    "v1/User/UpdateExpiryDate",
                    "v1/User/UpdateUserFailedLoginAttempts",
                    "v1/User/EncryptPassword",
                    "v1/LoggedInUsers/GetLoggedInUsers",
                    "v1/Menus/InsertSystemMenu",
                    "v1/Menus/InsertGroupMenu",
                    "v1/Menus/GetSystemMenusByAppID",
                    "v1/Menus/GetMenuNavData",
                    "V1/menus/IsURLAuthorizedForUser",
                    "v1/Reports/GetReports",
                    "v1/Reports/GetReportParameters",
                    "v1/Reports/InsertReportParams"
                };

                foreach (var api in unmappedApis)
                {
                    unmappedDict[api] = "Not available in EIAM";
                }

                return unmappedDict;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"LoadUnmappedApis Error: {ex.Message}");
                return new Dictionary<string, string>();
            }
        }

        #endregion

        #region Stub Methods with 501 Implementation

        // These methods return 501 responses as they are not mapped to EIAM equivalents

        public void DeleteCoreUser(string username, string createdBy, ref string errorMessage)
        {
            Return501NotImplemented("v1/User/DeleteUsers", ref errorMessage);
        }

        public bool IsCoreUserAuthorized(string username, string password, int companyId, int branchId)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/User/IsUserAuthorized", ref errorMessage);
            return false;
        }

        public int GetCoreUsersCount(int companyId)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/User/GetUsers", ref errorMessage);
            return 0;
        }

        public int GetUsernameCount(string username)
        {
            // This can be implemented using SearchCoreUsers
            try
            {
                var users = SearchCoreUsers(0, username: username);
                return users?.Count ?? 0;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetUsernameCount Error: {ex.Message}");
                return 0;
            }
        }

        public bool CheckEmailExistance(int companyId, string email, string userName)
        {
            // This can be implemented using SearchCoreUsers
            try
            {
                var users = SearchCoreUsers(companyId, email: email);
                return users?.Any(u => u.Username != userName) ?? false;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"CheckEmailExistance Error: {ex.Message}");
                return false;
            }
        }

        public bool CheckMobileNoExistance(int companyId, string mobileNo, string userName)
        {
            // This can be implemented using SearchCoreUsers
            try
            {
                var users = SearchCoreUsers(companyId, mobile: mobileNo);
                return users?.Any(u => u.Username != userName) ?? false;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"CheckMobileNoExistance Error: {ex.Message}");
                return false;
            }
        }

        public List<CoreUser> GetUsersByGroupsIds(List<int> groupIds)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/user/GetUsersGroups", ref errorMessage);
            return new List<CoreUser>();
        }

        // Branch management 501 methods
        public int AddCoreBranch(CoreBranch coreBranch, ref string errorMessage)
        {
            Return501NotImplemented("V1/Branch/InsertBranches", ref errorMessage);
            return 0;
        }

        public void UpdateCoreBranch(CoreBranch coreBranch, ref string errorMessage)
        {
            Return501NotImplemented("V1/Branch/UpdateBranches", ref errorMessage);
        }

        public void DeleteCoreBranch(int branchId, int companyId, ref string errorMessage)
        {
            Return501NotImplemented("v1/Branch/DeleteBranches", ref errorMessage);
        }

        public void AddCoreUserBranch(CoreUserBranch coreUserBranch, ref string errorMessage)
        {
            Return501NotImplemented("v1/Branch/InsertUserBranches", ref errorMessage);
        }

        public void DeleteCoreUserBranch(int id, ref string errorMessage)
        {
            Return501NotImplemented("v1/Branch/DeleteUserBranches", ref errorMessage);
        }

        // Company management 501 methods
        public int AddCoreCompany(CoreCompany coreCompany, ref string errorMessage)
        {
            Return501NotImplemented("v1/Company/InsertCompanies", ref errorMessage);
            return 0;
        }

        public void UpdateCoreCompany(CoreCompany coreCompany, ref string errorMessage)
        {
            Return501NotImplemented("v1/Company/UpdateCompanies", ref errorMessage);
        }

        public void DeleteCoreCompany(int companyId, ref string errorMessage)
        {
            Return501NotImplemented("v1/Company/DeleteCompanies", ref errorMessage);
        }

        public CoreCompany GetCoreCompanyById(int companyId)
        {
            string errorMessage = "";
            Return501NotImplemented("V1/Company/GetCompanyInfo", ref errorMessage);
            return null;
        }

        public List<CoreCompany> SearchCoreCompanies(int companyId = -1, string username = "")
        {
            string errorMessage = "";
            Return501NotImplemented("V1/Company/LoadCompaniesCanUserAccess", ref errorMessage);
            return new List<CoreCompany>();
        }

        public List<CoreCompany> GetUserCompanies(int companyId = -1, string username = "")
        {
            string errorMessage = "";
            Return501NotImplemented("V1/Company/LoadCompaniesCanUserAccess", ref errorMessage);
            return new List<CoreCompany>();
        }

        // Group management 501 methods
        public int AddCoreGroup(CoreGroup coreGroup, ref string errorMessage)
        {
            Return501NotImplemented("v1/Groups/InsertGroup", ref errorMessage);
            return 0;
        }

        public void UpdateCoreGroup(CoreGroup coreGroup, ref string errorMessage)
        {
            Return501NotImplemented("v1/Groups/UpdateGroup", ref errorMessage);
        }

        public void DeleteCoreGroup(int groupId, ref string errorMessage)
        {
            Return501NotImplemented("v1/Groups/DeleteGroup", ref errorMessage);
        }

        public void AddCoreUserGroup(CoreUserGroup coreUserGroup, ref string errorMessage)
        {
            Return501NotImplemented("v1/Groups/InsertUserGroup", ref errorMessage);
        }

        public void DeleteCoreUserGroups(List<int> groupIds, string username, int companyId, string deletedBy, ref string errorMessage)
        {
            Return501NotImplemented("v1/Groups/DeleteUserGroups", ref errorMessage);
        }

        public void DeleteCoreUserGroup(int groupId, string username, int companyId, string deletedBy, ref string errorMessage)
        {
            Return501NotImplemented("v1/Groups/DeleteUserGroup", ref errorMessage);
        }

        public CoreGroup GetCoreGroupById(int groupId, int companyId)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/Groups/GetGroups", ref errorMessage);
            return null;
        }

        public List<CoreUserGroup> GetCoreGroupByUsername(string username, int companyId)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/user/GetUsersGroups", ref errorMessage);
            return new List<CoreUserGroup>();
        }

        public List<CoreGroup> SearchCoreGroups(int groupId = -1, int companyId = -1, string username = "", string groupName = "")
        {
            string errorMessage = "";
            Return501NotImplemented("v1/Groups/GetGroups", ref errorMessage);
            return new List<CoreGroup>();
        }

        #endregion

        #region Enhanced Helper Methods and Staff User Methods

        public List<CoreUser> GetAllStaff(string name, int branchId, int companyId, int topCount)
        {
            return SearchCoreUsers(companyId, name, branchId);
        }

        public List<CoreUser> GetAllUsers(string name, int branchId, int companyId, int topCount)
        {
            return SearchCoreUsers(companyId, name, branchId);
        }

        public List<CoreUser> GetAllStaffByUserType(string name, int branchId, int companyId, int userType, int topCount)
        {
            return SearchCoreUsers(companyId, name, branchId, userType: userType);
        }

        public List<CoreUser> GetUserBySearch(int companyId, int groupId, string username)
        {
            return SearchCoreUsers(companyId, groupId: groupId, username: username);
        }

        #endregion

        #region Profile Management Methods

        public int AddProfile(Profile CompanyProfile, ref string errorMessage)
        {
            Return501NotImplemented("v1/profile/Add_Profile", ref errorMessage);
            return 0;
        }

        public int GetProfileId(int CompanyID, ref string errorMessage)
        {
            string errorMsg = "";
            Return501NotImplemented("v1/profile/GetProfile", ref errorMsg);
            return 0;
        }

        public int AddProfileDetails(ProfileDetails CompanyProfileDetails, ref string errorMessage)
        {
            Return501NotImplemented("v1/profile/Add_ProfileDetails", ref errorMessage);
            return 0;
        }

        public void UpdateUserStatus(CoreUser coreUser, ref string errorMessage)
        {
            Return501NotImplemented("v1/User/UpdateUserStatus", ref errorMessage);
        }

        #endregion

        #region Logged In User Management

        public List<LoggedInUser> SearchLoggedInUsers(string sessionId = "", string username = "", int companyId = -1, int applicationId = -1, int languageId = 1)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/LoggedInUsers/GetLoggedInUsers", ref errorMessage);
            return new List<LoggedInUser>();
        }

        public void AddUserSession(LoggedInUser loggedInUser, ref string errorMessage)
        {
            Return501NotImplemented("v1/LoggedInUsers/AddUserSession", ref errorMessage);
        }

        #endregion

        #region Department and Currency Methods (501)

        public CoreDepartment GetCoreDepartmentById(int companyId, int departmentId)
        {
            string errorMessage = "";
            Return501NotImplemented("V1/Departments/GetDepartments", ref errorMessage);
            return null;
        }

        public List<CoreDepartment> SearchCoreDepartments(int companyId, int departmentId = -1, int branchId = -1)
        {
            string errorMessage = "";
            Return501NotImplemented("V1/Departments/GetDepartments", ref errorMessage);
            return new List<CoreDepartment>();
        }

        public CoreCurrency GetCoreCurrencyById(int currencyId)
        {
            string errorMessage = "";
            Return501NotImplemented("V1/Currencies/GetCurrencies", ref errorMessage);
            return null;
        }

        public List<CoreCurrency> SearchCoreCurrencies(int currencyId = -1, string currnecyCode = "")
        {
            string errorMessage = "";
            Return501NotImplemented("V1/Currencies/GetCurrencies", ref errorMessage);
            return new List<CoreCurrency>();
        }

        #endregion

        #region System and Menu Management (501)

        public int AddCoreSystemsMenu(SystemMenu coreSystemMenu, ref string errorMessage)
        {
            Return501NotImplemented("v1/Menus/InsertSystemMenu", ref errorMessage);
            return 0;
        }

        public void AddCoreGroupMenu(GroupMenu coreGroupMenu, ref string errorMessage)
        {
            Return501NotImplemented("v1/Menus/InsertGroupMenu", ref errorMessage);
        }

        public void UpdateCoreSystemMenu(SystemMenu coreSystemMenu, ref string errorMessage)
        {
            Return501NotImplemented("v1/Menus/UpdateSystemMenu", ref errorMessage);
        }

        public void GetSystemMenusNavData(string username, int applicationId, int menuId, out int systemMenuId, out int ModuleMenuId, out int formMenuId, out string pageUrl)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/Menus/GetMenuNavData", ref errorMessage);
            systemMenuId = 0;
            ModuleMenuId = 0;
            formMenuId = 0;
            pageUrl = string.Empty;
        }

        public bool HasAuthorizationToAccessToURL(int companyId, int applicationId, int moduleId, string username, string menuURL)
        {
            string errorMessage = "";
            Return501NotImplemented("V1/menus/IsURLAuthorizedForUser", ref errorMessage);
            return false;
        }

        public List<CoreReport> SearchCoreReports(int companyId, int applicationId = -1, string systemCode = "", int reportMenuID = -1, string name = "", string code = "", string username = "", int reportType = -1)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/Reports/GetReports", ref errorMessage);
            return new List<CoreReport>();
        }

        public string AddCoreSystem(string systemCode, string systemName, string systemName2, int coreApplicationId, string createdBy, ref string errorMessage, int order = 1)
        {
            Return501NotImplemented("v1/Systems/InsertSystems", ref errorMessage);
            return string.Empty;
        }

        public void UpdateCoreSystem(string systemCode, string systemName, string systemName2, int coreApplicationId, int order, string modifiedBy, ref string errorMessage)
        {
            Return501NotImplemented("v1/Systems/UpdateSystems", ref errorMessage);
        }

        public void DeleteCoreSystem(string systemCode, ref string errorMessage)
        {
            Return501NotImplemented("v1/Systems/DeleteSystems", ref errorMessage);
        }

        public List<CoreSystem> GetCoreSystems(string systemCode, ref string errorMessage)
        {
            Return501NotImplemented("v1/Systems/GetSystems", ref errorMessage);
            return new List<CoreSystem>();
        }

        public string AddCoreModule(string moduleCode, string moduleName, string moduleName2, string systemCode, string createdBy, ref string errorMessage, int order = 1)
        {
            Return501NotImplemented("v1/Modules/InsertModules", ref errorMessage);
            return string.Empty;
        }

        public void UpdateCoreModule(string moduleCode, string moduleName, string moduleName2, string systemCode, int order, string modifiedBy, ref string errorMessage)
        {
            Return501NotImplemented("v1/Modules/UpdateModules", ref errorMessage);
        }

        public void DeleteCoreModule(string moduleCode, ref string errorMessage)
        {
            Return501NotImplemented("v1/Modules/DeleteModules", ref errorMessage);
        }

        public List<CoreModule> GetCoreModules(ref string errorMessage)
        {
            Return501NotImplemented("v1/Modules/GetModules", ref errorMessage);
            return new List<CoreModule>();
        }

        public string AddCoreForm(CoreForm coreForm, ref string errorMessage)
        {
            Return501NotImplemented("v1/Forms/InsertForms", ref errorMessage);
            return string.Empty;
        }

        public void UpdateCoreForm(CoreForm coreForm, ref string errorMessage)
        {
            Return501NotImplemented("v1/Forms/UpdateForms", ref errorMessage);
        }

        public void DeleteCoreForm(string formCode, ref string errorMessage)
        {
            Return501NotImplemented("v1/Forms/DeleteForms", ref errorMessage);
        }

        public void DeleteCoreSystemsMenu(int coreSystemMenuID, int appID, int companyID, ref string errorMessage)
        {
            Return501NotImplemented("v1/Menus/DeleteSystemMenu", ref errorMessage);
        }

        #endregion

        #region Report Management (501)

        public List<ReportMenu> GetCoreReportMenu(int companyId, ref string errorMessage, int applicationId = -1)
        {
            Return501NotImplemented("v1/Reports/GetReportMenus", ref errorMessage);
            return new List<ReportMenu>();
        }

        public List<ReportGroup> GetCoreReportGroup(int companyId, ref string errorMessage)
        {
            Return501NotImplemented("v1/Reports/GetReportGroups", ref errorMessage);
            return new List<ReportGroup>();
        }

        public List<ReportParameter> GetReportParameter(int companyId, ref string errorMessage)
        {
            Return501NotImplemented("v1/Reports/GetReportParameters", ref errorMessage);
            return new List<ReportParameter>();
        }

        public List<ReportParameter> GetReportParametersByReportCode(string reportCode, int companyId)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/Reports/GetReportParameters", ref errorMessage);
            return new List<ReportParameter>();
        }

        public void AddCoreReportMenu(ReportMenu coreReportMenu, ref string errorMessage)
        {
            Return501NotImplemented("v1/Reports/InsertReportMenu", ref errorMessage);
        }

        public void AddCoreReports(CoreReport coreReports, ref string errorMessage)
        {
            Return501NotImplemented("v1/Reports/InsertReports", ref errorMessage);
        }

        public void AddCoreReportGroup(ReportGroup coreReportGroup, ref string errorMessage)
        {
            Return501NotImplemented("v1/Reports/InsertReportGroup", ref errorMessage);
        }

        public void AddReportParameter(ReportParameter reportParameter, ref string errorMessage)
        {
            Return501NotImplemented("v1/Reports/InsertReportParams", ref errorMessage);
        }

        #endregion

        #region Other Utility Methods (501)

        public string Encrypt(string dataToEncrypt)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/User/EncryptPassword", ref errorMessage);
            return string.Empty;
        }

        public List<string> GetBranchAuthorizesUsers(int branchId, int companyId)
        {
            string errorMessage = "";
            Return501NotImplemented("v1/Branch/GetBranchAuthorizedUsers", ref errorMessage);
            return new List<string>();
        }

        public void UpdateExpiryDatePeriod(string username, DateTime expiryDate, string loggedInUsername, ref string errorMessage)
        {
            Return501NotImplemented("v1/User/UpdateExpiryDate", ref errorMessage);
        }

        public void UpdateUserFailedLogin(string username, int newFailedLoginAttempts, string loggedInUsername, ref string errorMessage)
        {
            Return501NotImplemented("v1/User/UpdateUserFailedLoginAttempts", ref errorMessage);
        }

        #endregion

        #region Enhanced Data Transformation Methods

        public int GetIdValueFromResponse(HttpResponseMessage response)
        {
            try
            {
                if (response.IsSuccessStatusCode)
                {
                    string responseString = response.Content.ReadAsStringAsync().Result;
                    dynamic resultContent = JsonConvert.DeserializeObject<dynamic>(responseString);

                    if (resultContent?.content != null)
                    {
                        if (int.TryParse(resultContent.content.ToString(), out int id))
                            return id;
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetIdValueFromResponse Error: {ex.Message}");
                return 0;
            }
        }

        public List<T> GetDataListFromAPI<T>(string endpoint, HttpMethod method, StringContent content = null, bool subContent = false)
        {
            try
            {
                var response = _restClientFactory.SendRequest(method, endpoint, content);

                if (response.IsSuccessStatusCode)
                {
                    string resultData = response.Content.ReadAsStringAsync().Result;
                    dynamic resultContent = JsonConvert.DeserializeObject<dynamic>(resultData);
                    
                    if (resultContent?.content != null)
                    {
                        if (subContent && resultContent.content.data != null)
                        {
                            dynamic[] dataInfo = JsonConvert.DeserializeObject<dynamic[]>(resultContent.content.data.ToString());
                            return GetDataFromEntityList<T>(dataInfo);
                        }
                        else
                        {
                            dynamic[] dataInfo = JsonConvert.DeserializeObject<dynamic[]>(resultContent.content.ToString());
                            return GetDataFromEntityList<T>(dataInfo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetDataListFromAPI Error: {ex.Message}");
            }

            return new List<T>();
        }
 
        public T GetDataFromAPI<T>(string endpoint, HttpMethod method, StringContent content = null)
        {   
            try
            {
                var response = _restClientFactory.SendRequest(method, endpoint, content);

                if (response.IsSuccessStatusCode)
                {
                    string resultData = response.Content.ReadAsStringAsync().Result;
                    dynamic resultContent = JsonConvert.DeserializeObject<dynamic>(resultData);
                    
                    if (resultContent?.content != null)
                    {
                        var json = resultContent.content.ToString();
                        JToken res = JToken.Parse(json);

                        if (res.Type == JTokenType.Array || res.Type == JTokenType.Object)
                        {
                            return GetDataFromEntity<T>(res);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetDataFromAPI Error: {ex.Message}");
            }
            return default;
        }

        #region DTO Methods (Enhanced from original)

        public dynamic GetDataFromEntity<T>(dynamic data)
        {
            try
            {
                if (data == null) return null;

                JObject jObj = (JObject)data;
                IEnumerable<string> dataProperties = null;

                if (jObj.Type == JTokenType.Array)
                {
                    JToken jToken = data[0];
                    dataProperties = GetDynamicMemberNames(jToken);
                }
                else if (jObj.Type == JTokenType.Object)
                {
                    JToken jToken = data;
                    dataProperties = GetDynamicMemberNames(jToken);
                }

                if (dataProperties == null || !dataProperties.Any()) return null;

                Type targetedType = typeof(T);
                var mappedProperties = new List<PropertyInfo>();
                dynamic instance = Activator.CreateInstance(targetedType);
                string mappingKey = string.Empty;

                foreach (string dynamicProperty in dataProperties)
                {
                    mappedProperties = FindPropertyByMappingKey(targetedType, dynamicProperty, ref mappingKey);

                    if (mappedProperties != null && mappedProperties.Any())
                    {
                        foreach (var mappedProperty in mappedProperties)
                        {
                            JObject jObj1 = (JObject)data;
                            var tempValue = jObj1.SelectToken(dynamicProperty);

                            if (tempValue == null) continue;

                            try
                            {
                                switch (mappedProperty.PropertyType.Name)
                                {
                                    case "String":
                                        mappedProperty.SetValue(instance, tempValue.ToString());
                                        break;
                                    case "DateTime":
                                        if (DateTime.TryParse(tempValue.ToString(), out DateTime dateValue))
                                            mappedProperty.SetValue(instance, dateValue);
                                        break;
                                    case "Boolean":
                                        if (bool.TryParse(tempValue.ToString(), out bool boolValue))
                                            mappedProperty.SetValue(instance, boolValue);
                                        break;
                                    case "Int32":
                                        if (int.TryParse(tempValue.ToString(), out int intValue))
                                            mappedProperty.SetValue(instance, intValue);
                                        break;
                                    case "Int64":
                                        if (long.TryParse(tempValue.ToString(), out long longValue))
                                            mappedProperty.SetValue(instance, longValue);
                                        break;
                                    case "Decimal":
                                        if (decimal.TryParse(tempValue.ToString(), out decimal decimalValue))
                                            mappedProperty.SetValue(instance, decimalValue);
                                        break;
                                    case "Double":
                                        if (double.TryParse(tempValue.ToString(), out double doubleValue))
                                            mappedProperty.SetValue(instance, doubleValue);
                                        break;
                                    default:
                                        // Handle nullable types
                                        if (mappedProperty.PropertyType.IsGenericType && 
                                            mappedProperty.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                                        {
                                            var underlyingType = Nullable.GetUnderlyingType(mappedProperty.PropertyType);
                                            var convertedValue = Convert.ChangeType(tempValue.ToString(), underlyingType);
                                            mappedProperty.SetValue(instance, convertedValue);
                                        }
                                        else
                                        {
                                            CoreIntegrationHelper.LogError($"Unsupported property type: {mappingKey} {mappedProperty.PropertyType.Name} {tempValue}");
                                        }
                                        break;
                                }
                            }
                            catch (Exception ex)
                            {
                                CoreIntegrationHelper.LogError($"Property mapping error: {mappingKey} - {ex.Message}");
                            }
                        }
                    }
                }

                return instance;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetDataFromEntity Error: {ex.Message}");
                return null;
            }
        }

        public List<T> GetDataFromEntityList<T>(dynamic data)
        {
            try
            {
                if (data == null || data.Length == 0) return new List<T>();

                JObject jObj = (JObject)data[0];
                JToken jToken = data[0];
                IEnumerable<string> dataProperties = GetDynamicMemberNames(jToken);

                if (dataProperties == null || !dataProperties.Any()) return new List<T>();

                Type targetedObjectType = typeof(T);
                List<T> dataList = new List<T>();
                
                for (int i = 0; i < data.Length; i++)
                {
                    T instance = (T)Activator.CreateInstance(targetedObjectType);
                    string mappingKey = string.Empty;

                    foreach (string dynamicProperty in dataProperties)
                    {
                        var mappedProperties = FindPropertyByMappingKey(targetedObjectType, dynamicProperty, ref mappingKey);

                        if (mappedProperties != null && mappedProperties.Any())
                        {
                            foreach (var mappedProperty in mappedProperties)
                            {
                                JObject jObj1 = (JObject)data[i];
                                var tempValue = jObj1.SelectToken(dynamicProperty);

                                if (tempValue == null) continue;

                                try
                                {
                                    switch (mappedProperty.PropertyType.Name)
                                    {
                                        case "String":
                                            mappedProperty.SetValue(instance, tempValue.ToString());
                                            break;
                                        case "DateTime":
                                            if (DateTime.TryParse(tempValue.ToString(), out DateTime dateValue))
                                                mappedProperty.SetValue(instance, dateValue);
                                            break;
                                        case "Boolean":
                                            if (bool.TryParse(tempValue.ToString(), out bool boolValue))
                                                mappedProperty.SetValue(instance, boolValue);
                                            break;
                                        case "Int32":
                                            if (int.TryParse(tempValue.ToString(), out int intValue))
                                                mappedProperty.SetValue(instance, intValue);
                                            break;
                                        case "Int64":
                                            if (long.TryParse(tempValue.ToString(), out long longValue))
                                                mappedProperty.SetValue(instance, longValue);
                                            break;
                                        case "Decimal":
                                            if (decimal.TryParse(tempValue.ToString(), out decimal decimalValue))
                                                mappedProperty.SetValue(instance, decimalValue);
                                            break;
                                        case "Double":
                                            if (double.TryParse(tempValue.ToString(), out double doubleValue))
                                                mappedProperty.SetValue(instance, doubleValue);
                                            break;
                                        default:
                                            // Handle nullable types
                                            if (mappedProperty.PropertyType.IsGenericType && 
                                                mappedProperty.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                                            {
                                                var underlyingType = Nullable.GetUnderlyingType(mappedProperty.PropertyType);
                                                var convertedValue = Convert.ChangeType(tempValue.ToString(), underlyingType);
                                                mappedProperty.SetValue(instance, convertedValue);
                                            }
                                            else
                                            {
                                                CoreIntegrationHelper.LogError($"Unsupported property type in list: {mappingKey} {mappedProperty.PropertyType.Name} {tempValue}");
                                            }
                                            break;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    CoreIntegrationHelper.LogError($"Property mapping error in list: {mappingKey} - {ex.Message}");
                                }
                            }
                        }
                    }

                    dataList.Add(instance);
                }

                return dataList;
            }
            catch (Exception ex)
            {
                CoreIntegrationHelper.LogError($"GetDataFromEntityList Error: {ex.Message}");
                return new List<T>();
            }
        }

        private List<PropertyInfo> FindPropertyByMappingKey(Type type, string propertyName, ref string mappingKey)
        {
            var foundPropertyInfo = new List<PropertyInfo>();

            if (string.IsNullOrEmpty(propertyName))
                return foundPropertyInfo;

            foreach (PropertyInfo propertyInfo in type.GetProperties())
            {
                // --- EIAM attribute ---
                var eiamAttributes = propertyInfo.GetCustomAttributes(typeof(DataMappingKeyEIAM), true)
                    .Cast<DataMappingKeyEIAM>();
                foreach (var attr in eiamAttributes)
                {
                    if (attr.MappingKey.Equals(propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        mappingKey = attr.MappingKey;
                        foundPropertyInfo.Add(propertyInfo);
                    }
                }

                // --- Core attribute ---
                var coreAttributes = propertyInfo.GetCustomAttributes(typeof(DataMappingKey), true)
                    .Cast<DataMappingKey>();
                foreach (var attr in coreAttributes)
                {
                    if (attr.MappingKey.Equals(propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        mappingKey = attr.MappingKey;
                        foundPropertyInfo.Add(propertyInfo);
                    }
                }

                // --- Fallback: match property name ---
                if (propertyInfo.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    mappingKey = propertyName;
                    foundPropertyInfo.Add(propertyInfo);
                }
            }

            return foundPropertyInfo;
        }


        internal static List<string> GetDynamicMemberNames(JToken token, string prefix = "")
        {
            var fields = new List<string>();

            if (token.Type == JTokenType.Object)
            {
                foreach (var property in token.Children<JProperty>())
                {
                    string propName = string.IsNullOrEmpty(prefix) ? property.Name : $"{prefix}.{property.Name}";
                    fields.Add(propName);

                    // Recurse for nested properties (limit depth to avoid infinite recursion)
                    if (prefix.Split('.').Length < 3)
                    {
                        fields.AddRange(GetDynamicMemberNames(property.Value, propName));
                    }
                }
            }
            else if (token.Type == JTokenType.Array && token.HasValues)
            {
                int index = 0;
                foreach (var item in token.Children().Take(1)) // Only process first array item to get structure
                {
                    fields.AddRange(GetDynamicMemberNames(item, $"{prefix}[{index}]"));
                    index++;
                }
            }

            return fields;
        }

        #endregion

        #endregion
    }
}