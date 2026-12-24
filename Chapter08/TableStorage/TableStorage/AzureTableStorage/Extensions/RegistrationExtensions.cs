using Azure.Data.Tables;
using AzureTableStorage.Abstractions;
using AzureTableStorage.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AzureTableStorage.Extensions
{
    public static class RegistrationExtensions
    {
        public static IServiceCollection RegisterStorageTableServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IStorageTableService, StorageTableService>();
            var connectionString = configuration["AzureStorageConnectionString"] ?? "UseDevelopmentStorage=true";
            services.AddSingleton(new TableServiceClient(connectionString));
            return services;
        }
    }
}
