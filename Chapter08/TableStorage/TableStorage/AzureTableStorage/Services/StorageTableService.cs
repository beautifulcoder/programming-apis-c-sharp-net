using Azure;
using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using AzureTableStorage.Abstractions;
using AzureTableStorage.Models;
using Microsoft.Extensions.Options;

namespace AzureTableStorage.Services
{
    public class StorageTableService(
        TableServiceClient _tableServiceClient,
        IOptions<MasterFileOptions> _options) : IStorageTableService
    {
        private readonly Task<Response<TableItem>> _tableCreationTask =
            _tableServiceClient.CreateTableIfNotExistsAsync(_options.Value.TableName);

        public async Task<Response> UpsertEntityAsync(MasterFileTableModel entity)
        {
            var response = await _tableCreationTask;
            var table = _tableServiceClient.GetTableClient(response.Value.Name);
            return await table.UpsertEntityAsync(entity);
        }
    }
}
