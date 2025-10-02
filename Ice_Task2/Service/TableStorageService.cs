using Azure;
using Azure.Data.Tables;
using Ice_Task2.Models;

namespace Ice_Task2.Service
{
    public class TableStorageService
    {
        private readonly TableClient _client;

        public TableStorageService()
        {
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=st10440685cldv6212;AccountKey=AHwk5TO+VzZ3ce97q9WVZj1Xu+dI0B435jIiH/zGq9l73iBS6klqlRKD4pXaLctwGuSHltgjn69g+AStqWPYhw==;EndpointSuffix=core.windows.net";

            TableServiceClient serviceClient = new TableServiceClient(connectionString);

            _client = serviceClient.GetTableClient("Products");
            _client.CreateIfNotExists();
        }

        public async Task AddOrUpdateProductAsync(Product product)
        {
            await _client.UpsertEntityAsync(product, TableUpdateMode.Replace);
        }

        public async Task<Product> GetProductAsync(string partitionKey, string rowKey)
        {
            Response<Product> response = await _client.GetEntityAsync<Product>(partitionKey, rowKey);
            return response.Value;
        }

        public async Task<List<Product>> GetProductsByCategoryAsync(string category)
        {
            List<Product> entities = new List<Product>();

            await foreach (Product product in _client.QueryAsync<Product>(p => p.PartitionKey == category))
            {
                entities.Add(product);
            }

            return entities;
        }

        public async Task SeedSampleProductAsync()
        {
            Product entity = new Product()
            {
                RowKey = "aaaaaaaa-0000-1111-2222-bbbbbbbbbbbb",
                PartitionKey = "gear-surf-surfboards",
                Name = "Surfboard",
                Quantity = 10,
                Price = 300.00m,
                Clearance = true
            };

            await _client.UpsertEntityAsync(entity, TableUpdateMode.Replace);
        }

        public async Task<Product> GetProductQueryAsync(string partitionKey, string rowKey)
        {
            Response<Product> response = await _client.GetEntityAsync<Product>(
                partitionKey: partitionKey,
                rowKey: rowKey
            );

            return response.Value;
        }
    }
}
