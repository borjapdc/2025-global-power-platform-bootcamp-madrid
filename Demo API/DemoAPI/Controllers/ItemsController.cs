// Ignore Spelling: Timestamp

using System.Net.Mime;

using Azure;
using Azure.Data.Tables;

using DemoAPI.Services;

using Microsoft.AspNetCore.Mvc;

using Swashbuckle.AspNetCore.Annotations;

namespace DemoAPI.Controllers;

/// <summary>
/// API controller for interacting with items in the table storage.
/// </summary>
[ApiController]
[Route(@"api/[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
public class ItemsController : ControllerBase
{
    private readonly TableStorageService _tableStorageService;
    private const string TableName = @"Items";

    /// <summary>
    /// Initializes a new instance of the <see cref="ItemsController"/> class.
    /// </summary>
    /// <param name="tableStorageService">A valid instance of a <see cref="TableStorageService"/>.</param>
    public ItemsController(TableStorageService tableStorageService)
    {
        _tableStorageService = tableStorageService;
    }

    /// <summary>
    /// Retrieves all items from the table storage.
    /// </summary>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <returns>A list of items.</returns>
    [HttpGet]
    [SwaggerOperation(OperationId = @"getItems", Description = @"Retrieves all items from the table storage.", Summary = @"Retrieves all items from the table storage.")]
    [SwaggerResponse(StatusCodes.Status200OK, @"A list of items.", typeof(IEnumerable<ItemEntity>))]
    public async Task<IActionResult> GetItemsAsync(CancellationToken cancellationToken)
    {
        return Ok(await _tableStorageService.QueryEntitiesAsync<ItemEntity>(TableName, string.Empty, cancellationToken));
    }

    /// <summary>
    /// Retrieves a specific item from the table storage.
    /// </summary>
    /// <param name="partitionKey">The partition key of the item.</param>
    /// <param name="rowKey">The row key of the item.</param>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <returns>The requested item.</returns>
    [HttpGet("{partitionKey}/{rowKey}")]
    [SwaggerOperation(OperationId = @"getItem", Description = @"Retrieves a specific item from the table storage.", Summary = @"Retrieves a specific item from the table storage.")]
    [SwaggerResponse(StatusCodes.Status200OK, @"A specific item.", typeof(ItemEntity))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, @"Invalid request.")]
    public async Task<IActionResult> GetItemAsync(string partitionKey, string rowKey, CancellationToken cancellationToken)
    {
        var item = await _tableStorageService.GetEntityAsync<ItemEntity>(TableName, partitionKey, rowKey, cancellationToken);

        return item is null ? NotFound() : Ok(item);
    }

    /// <summary>
    /// Creates a new item in the table storage.
    /// </summary>
    /// <param name="item">The item to create.</param>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <returns>The created item.</returns>
    [HttpPost]
    [SwaggerOperation(OperationId = @"postItem", Description = @"Creates a new item from the table storage.", Summary = @"Creates a new item from the table storage.")]
    [SwaggerResponse(StatusCodes.Status201Created, @"The created item.", typeof(ItemEntity))]
    public async Task<IActionResult> CreateItemAsync([FromBody] ItemEntity item, CancellationToken cancellationToken)
    {
        await _tableStorageService.AddEntityAsync(TableName, item, cancellationToken);
        return CreatedAtAction(nameof(GetItemAsync), new { partitionKey = item.PartitionKey, rowKey = item.RowKey }, item);
    }

    /// <summary>
    /// Updates an existing item in the table storage.
    /// </summary>
    /// <param name="item">The item to update.</param>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <returns>No content.</returns>
    [HttpPut]
    [SwaggerOperation(OperationId = @"putItem", Description = @"Updates a specific item from the table storage.", Summary = @"Updates a specific item from the table storage.")]
    [SwaggerResponse(StatusCodes.Status204NoContent, @"The item was updated successfully.")]
    public async Task<IActionResult> UpdateItemAsync([FromBody] ItemEntity item, CancellationToken cancellationToken)
    {
        await _tableStorageService.UpdateEntityAsync(TableName, item, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Deletes an item from the table storage.
    /// </summary>
    /// <param name="partitionKey">The partition key of the item.</param>
    /// <param name="rowKey">The row key of the item.</param>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{partitionKey}/{rowKey}")]
    [SwaggerOperation(OperationId = @"putItem", Description = @"Removes or deletes a specific item from the table storage.", Summary = @"Removes or deletes a specific item from the table storage.")]
    [SwaggerResponse(StatusCodes.Status204NoContent, @"The item was deleted successfully.")]
    public async Task<IActionResult> DeleteItemAsync(string partitionKey, string rowKey, CancellationToken cancellationToken)
    {
        await _tableStorageService.DeleteEntityAsync(TableName, partitionKey, rowKey, cancellationToken);
        return NoContent();
    }
}

/// <summary>
/// Represents an item entity in the table storage.
/// </summary>
public class ItemEntity : ITableEntity
{
    /// <summary>
    /// Gets or sets the partition key for the item entity.
    /// </summary>
    public string? PartitionKey { get; set; }

    /// <summary>
    /// Gets or sets the row key for the item entity.
    /// </summary>
    public string? RowKey { get; set; }

    /// <summary>
    /// Gets or sets the timestamp for the item entity.
    /// </summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    /// Gets or sets the ETag for the item entity.
    /// </summary>
    public ETag ETag { get; set; }

    /// <summary>
    /// Gets the name of the item.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the description of the item.
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Gets the base64 encoded image of the item.
    /// </summary>
    public string ImageBase64 { get; init; } = string.Empty;
}
