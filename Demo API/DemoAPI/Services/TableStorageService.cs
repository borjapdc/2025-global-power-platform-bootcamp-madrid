using Azure;
using Azure.Data.Tables;

namespace DemoAPI.Services;

/// <summary>
/// Service for interacting with Azure Table Storage.
/// </summary>
public class TableStorageService
{
    private readonly TableServiceClient _tableServiceClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TableStorageService"/> class.
    /// </summary>
    /// <param name="connectionString">The connection string to the Azure Table Storage account.</param>
    public TableStorageService(string connectionString)
    {
        _tableServiceClient = new TableServiceClient(connectionString);
    }

    /// <summary>
    /// Creates a table if it does not already exist.
    /// </summary>
    /// <param name="tableName">The name of the table to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task CreateTableAsync(string tableName, CancellationToken cancellationToken)
    {
        await _tableServiceClient.CreateTableIfNotExistsAsync(tableName, cancellationToken);
    }

    /// <summary>
    /// Adds an entity to the specified table.
    /// </summary>
    /// <typeparam name="T">The type of the entity.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="entity">The entity to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task AddEntityAsync<T>(string tableName, T entity, CancellationToken cancellationToken) where T : class, ITableEntity, new()
    {
        await _tableServiceClient.GetTableClient(tableName).AddEntityAsync(entity, cancellationToken);
    }

    /// <summary>
    /// Retrieves an entity from the specified table.
    /// </summary>
    /// <typeparam name="T">The type of the entity.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="partitionKey">The partition key of the entity.</param>
    /// <param name="rowKey">The row key of the entity.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    public async Task<T?> GetEntityAsync<T>(string tableName, string partitionKey, string rowKey, CancellationToken cancellationToken) where T : class, ITableEntity, new()
    {
        try
        {
            return await _tableServiceClient.GetTableClient(tableName).GetEntityAsync<T>(partitionKey, rowKey, cancellationToken: cancellationToken);
        }
        catch (RequestFailedException rfe) when (rfe.Status == 404)
        {
            return null;
        }
    }

    /// <summary>
    /// Updates an entity in the specified table.
    /// </summary>
    /// <typeparam name="T">The type of the entity.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="entity">The entity to update.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task UpdateEntityAsync<T>(string tableName, T entity, CancellationToken cancellationToken) where T : class, ITableEntity, new()
    {
        await _tableServiceClient.GetTableClient(tableName).UpdateEntityAsync(entity, ETag.All, TableUpdateMode.Replace, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Deletes an entity from the specified table.
    /// </summary>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="partitionKey">The partition key of the entity.</param>
    /// <param name="rowKey">The row key of the entity.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task DeleteEntityAsync(string tableName, string partitionKey, string rowKey, CancellationToken cancellationToken)
    {
        await _tableServiceClient.GetTableClient(tableName).DeleteEntityAsync(partitionKey, rowKey, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Queries entities in the specified table.
    /// </summary>
    /// <typeparam name="T">The type of the entities.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="filter">The filter to apply to the query.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A list of entities that match the query.</returns>
    public async Task<List<T>> QueryEntitiesAsync<T>(string tableName, string filter, CancellationToken cancellationToken) where T : class, ITableEntity, new()
    {
        var tableClient = _tableServiceClient.GetTableClient(tableName);
        var entities = new List<T>();

        await foreach (var entity in tableClient.QueryAsync<T>(filter, cancellationToken: cancellationToken))
        {
            entities.Add(entity);
        }

        return entities;
    }
}
