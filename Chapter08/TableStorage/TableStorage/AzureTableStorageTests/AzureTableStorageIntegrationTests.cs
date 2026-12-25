using AzureTableStorage.Models;
using AzureTableStorage.Extensions;
using AzureTableStorage.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Memory;
using Microsoft.Extensions.DependencyInjection;
using Azure;
using Testcontainers.Azurite;

namespace AzureTableStorageTests
{
    public class AzureTableStorageIntegrationTests : IAsyncLifetime
    {
        private readonly AzuriteContainer _container = new AzuriteBuilder("mcr.microsoft.com/azure-storage/azurite:3.35.0").Build();
        private ServiceProvider? _provider;

        public async Task InitializeAsync()
        {
            await _container.StartAsync();

            var serviceCollection = new ServiceCollection();
            var config = new ConfigurationRoot(
            [
                new MemoryConfigurationProvider(new MemoryConfigurationSource
                {
                    InitialData = new Dictionary<string, string?>
                    {
                        {"AzureStorageConnectionString", _container.GetConnectionString()},
                        {nameof(MasterFileOptions.TableName), "TestFile"}
                    }
                })
            ]);

            serviceCollection.AddSingleton<IConfiguration>(config);
            serviceCollection.AddOptions<MasterFileOptions>()
                            .Configure<IConfiguration>((settings, configuration) =>
                            {
                                configuration.Bind(settings);
                            });
            serviceCollection.RegisterStorageTableServices(config);
            _provider = serviceCollection.BuildServiceProvider();
        }

        public async Task DisposeAsync()
        {
            _provider?.Dispose();
            await _container.DisposeAsync();
        }

        [Fact]
        public async Task UpsertEntityReturnsNoContent()
        {
            var entity = new MasterFileTableModel
            {
                PartitionKey = Guid.NewGuid().ToString(),
                RowKey = Guid.NewGuid().ToString(),
                Timestamp = DateTime.UtcNow,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow,
                VehicleId = Guid.NewGuid().ToString(),
                FileName = "outside.zip",
                FileSize = 3141592,
                SasUrl = ""
            };

            Response response = await _provider!.GetRequiredService<IStorageTableService>().UpsertEntityAsync(entity);

            Assert.Equal(204, response.Status);
        }
    }
}
