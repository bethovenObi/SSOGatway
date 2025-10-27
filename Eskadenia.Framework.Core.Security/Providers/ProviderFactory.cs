using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;

namespace Eskadenia.Framework.Core.Security
{
 
    public interface ICoreIntegrationProviderFactory
    {
        IBaseProvider CreateProvider();
    }

    public class CoreIntegrationProviderFactory : ICoreIntegrationProviderFactory
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private static readonly ConcurrentDictionary<string, Type> _providerTypes = new();

        // Provider name to fully qualified type name mapping
        private static readonly Dictionary<string, string> _providerTypeMapping = new()
        {
            { "EIAM", "Eskadenia.Framework.Core.Security.EIAM111Provider" },
            { "Core", "Eskadenia.Framework.Core.Security.CoreAPIProvider" },
          
        };

        public CoreIntegrationProviderFactory(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public IBaseProvider CreateProvider()
        {
            try
            {
                var typeName = CoreIntegrationConfigurationManager.ActiveProvider;

                if (string.IsNullOrWhiteSpace(typeName))
                {
                    throw new InvalidOperationException("ActiveProvider configuration is null or empty. Please check your appsettings.json CoreIntegrationConfig:ActiveProvider setting.");
                }

                var type = _providerTypes.GetOrAdd(typeName, t => ResolveProviderType(t));

                using var scope = _scopeFactory.CreateScope();

                // Verify required services are registered
                ValidateRequiredServices(scope.ServiceProvider, type);

                var instance = ActivatorUtilities.CreateInstance(scope.ServiceProvider, type) as IBaseProvider;

                if (instance == null)
                {
                    throw new InvalidOperationException(
                        $"Failed to create provider instance for type: {type.Name}. " +
                        $"The created instance is null or does not implement IBaseProvider."
                    );
                }

                return instance;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Provider creation failed. ActiveProvider: '{CoreIntegrationConfigurationManager.ActiveProvider}'. " +
                    $"Error: {ex.Message}", ex
                );
            }
        }

        private static Type ResolveProviderType(string typeName)
        {
            // First, try to get the type using the provided name as-is (in case it's already fully qualified)
            var resolvedType = Type.GetType(typeName);
            if (resolvedType != null)
                return resolvedType;

            // If not found, check our mapping dictionary
            if (_providerTypeMapping.TryGetValue(typeName, out var fullyQualifiedTypeName))
            {
                resolvedType = Type.GetType(fullyQualifiedTypeName);
                if (resolvedType != null)
                    return resolvedType;
            }

            // If still not found, try to find it in the current assembly
            var currentAssembly = Assembly.GetExecutingAssembly();
            var assemblyQualifiedName = $"Eskadenia.Framework.Core.Security.{typeName}, {currentAssembly.FullName}";
            resolvedType = Type.GetType(assemblyQualifiedName);
            if (resolvedType != null)
                return resolvedType;

            // Try to find by name in the current assembly (fallback)
            foreach (var type in currentAssembly.GetTypes())
            {
                if (type.Name == typeName && typeof(IBaseProvider).IsAssignableFrom(type))
                {
                    return type;
                }
            }

            // If all attempts fail, throw a detailed exception
            throw new InvalidOperationException(
                $"Cannot resolve provider type: '{typeName}'. " +
                $"Available providers: {string.Join(", ", _providerTypeMapping.Keys)}. " +
                $"Make sure the provider class exists and implements IBaseProvider interface."
            );
        }

        private static void ValidateRequiredServices(IServiceProvider serviceProvider, Type providerType)
        {
            var errors = new List<string>();

            // Check for EIAM specific dependencies
            if (providerType.Name == "EIAM")
            {
                // Validate RestClientFactory
                try
                {
                    var restClientFactory = serviceProvider.GetService<RestClientFactory>();
                    if (restClientFactory == null)
                    {
                        errors.Add("RestClientFactory is not registered in the service container. Make sure to call services.AddScoped<RestClientFactory>() in Program.cs");
                    }
                }
                catch (Exception ex)
                {
                    errors.Add($"Failed to resolve RestClientFactory: {ex.Message}");
                }

                // Validate IHttpContextAccessor
                try
                {
                    var httpContextAccessor = serviceProvider.GetService<Microsoft.AspNetCore.Http.IHttpContextAccessor>();
                    if (httpContextAccessor == null)
                    {
                        errors.Add("IHttpContextAccessor is not registered in the service container. Make sure to call services.AddHttpContextAccessor() in Program.cs");
                    }
                }
                catch (Exception ex)
                {
                    errors.Add($"Failed to resolve IHttpContextAccessor: {ex.Message}");
                }

                // Validate HttpClient services
                try
                {
                    var httpClientFactory = serviceProvider.GetService<System.Net.Http.IHttpClientFactory>();
                    if (httpClientFactory == null)
                    {
                        errors.Add("IHttpClientFactory is not registered in the service container. Make sure to call services.AddHttpClient() in Program.cs");
                    }
                }
                catch (Exception ex)
                {
                    errors.Add($"Failed to resolve IHttpClientFactory: {ex.Message}");
                }
            }

            if (errors.Count > 0)
            {
                throw new InvalidOperationException(
                    $"Required services are not properly registered for {providerType.Name}:\n" +
                    string.Join("\n", errors.Select(e => $"- {e}"))
                );
            }
        }
    }
}
