// Ignore Spelling: Timestamp

using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Net.Mime;
using System.Text.Json;

using Microsoft.AspNetCore.Mvc;

using Swashbuckle.AspNetCore.Annotations;

namespace DemoAPI.Controllers;

/// <summary>
/// API controller for interacting with items in the table storage.
/// </summary>
[ApiController]
[Route(@"[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class InventoryController : ControllerBase
{
    #region Inventory

    private static readonly ConcurrentBag<InventoryItem> inventoryItems =
    [
        #region Daggers

        new InventoryItem()
        {
            Id = Guid.NewGuid(),
            Name = @"Vampiric Dagger",
            Description = @"Vampiric Dagger is a common variant of the Daggers family of weapons. It is a simple melee weapon wielded in one hand. As a finesse weapon, it can benefit from the wielder's Dexterity and not just their Strength. It's a light weapon that anyone can dual-wield without special training. Its design lends itself well to be thrown at enemies as a projectile.",
            Quote = @"This dagger's handle is smooth and light, its jagged blade sharpened into a thin, cruel edge.",
            Type = @"dagger",
            Dice = "1d4",
            Weight = 0.45m,
            ImageUrl = new Uri(@"https://bg3.wiki/w/images/thumb/a/a8/Vampiric_Dagger_Faded.webp/300px-Vampiric_Dagger_Faded.webp.png"),
        },
        new InventoryItem()
        {
            Id = Guid.NewGuid(),
            Name = @"Polished Dagger",
            Description = @"Polished Dagger is a common variant of the Daggers family of weapons. It is a simple melee weapon wielded in one hand. As a finesse weapon, it can benefit from the wielder's Dexterity and not just their Strength. It's a light weapon that anyone can dual-wield without special training. Its design lends itself well to be thrown at enemies as a projectile.",
            Quote = @"The dagger's leather grip is stamped with a stag's head - the symbol of the Emerald Enclave.",
            Type = @"dagger",
            Dice = "1d4",
            Weight = 0.45m,
            ImageUrl = new Uri(@"https://bg3.wiki/w/images/thumb/d/de/Dagger_Icon.png/300px-Dagger_Icon.png"),
        },

        #endregion

        #region Rings

        new InventoryItem()
        {
            Id = Guid.NewGuid(),
            Name = @"Damaged Magic Ring",
            Description = @"It is actually a common ring which can be sold or bartered with.",
            Quote = @"The runes encircling this ring appear to have been scratched into the metal with a rock.",
            Type = @"ring",
            Weight = 0.05m,
            ImageUrl = new Uri(@"https://bg3.wiki/w/images/thumb/d/da/Ring_A_Simple_Gold_Faded.png/300px-Ring_A_Simple_Gold_Faded.png"),
        },

        #endregion
    ];

    #endregion

    /// <summary>
    /// Retrieves all items from the table storage.
    /// </summary>
    /// <param name="name">The name of the item to retrieve.</param>
    /// <param name="type">The type of the item to retrieve.</param>
    /// <param name="weight">The weight of the item to retrieve.</param>
    /// <returns>A list of items.</returns>
    [HttpGet]
    [SwaggerOperation(OperationId = @"getInventoryItems",
                      Description = @"Returns detailed information about inventory items identified from filters like name of the item, type of item, or weight. Multiple filters can be used in combination to refine the list of inventory items returned",
                      Summary = @"Get inventory items based on its name, type, or weight")]
    [SwaggerResponse(StatusCodes.Status200OK, @"Successful response with a list of inventory items.", typeof(Inventory))]
    public IActionResult GetInventoryItems(
        [FromQuery, SwaggerParameter(Required = false)] string? name = null,
        [FromQuery, SwaggerParameter(Required = false)] string? type = null,
        [FromQuery, SwaggerParameter(Required = false)] decimal? weight = null)
    {
        Console.WriteLine($@"Retrieving inventory items with filters: Name='{name}', Type='{type}', Weight='{weight}'");

        var items = new List<InventoryItem>();

        if (!string.IsNullOrWhiteSpace(name))
        {
            items.AddRange(inventoryItems.Where(item => item.Name.Contains(name, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            items.AddRange(inventoryItems.Where(item => item.Name.Contains(type, StringComparison.OrdinalIgnoreCase)));
        }

        if (weight != null)
        {
            items.AddRange(inventoryItems.Where(item => item.Weight == weight));
        }

        return Ok(new Inventory()
        {
            Items = items.Distinct(new InventoryItemEqualityComparer()),
        });
    }

    /// <summary>
    /// Retrieves a single item by its unique identifier
    /// </summary>
    /// <param name="id">The unique identifier of the item to look for.</param>
    /// <returns>The item found.</returns>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(OperationId = @"getInventoryItem",
                      Description = @"Returns detailed information about one single inventory item given its unique identifier",
                      Summary = @"Get a single inventory by id")]
    [SwaggerResponse(StatusCodes.Status200OK, @"Successful response with the found item.", typeof(Inventory))]
    [SwaggerResponse(StatusCodes.Status404NotFound, @"The item with the given ID was not found.")]
    public IActionResult GetInventoryItem(Guid id)
    {
        Console.WriteLine($@"Retrieving inventory item with ID '{id}'");

        var item = inventoryItems.SingleOrDefault(item => item.Id == id);

        return item == null
            ? NotFound()
            : Ok(item);
    }

    /// <summary>
    /// Adds an item into the inventory.
    /// </summary>
    /// <param name="item">The item to add.</param>
    /// <returns>An action that represents the result.</returns>
    [HttpPost]
    [SwaggerResponse(StatusCodes.Status201Created, @"The item was successfully created.", typeof(InventoryItem))]
    public IActionResult AddInventoryItem([FromBody] InventoryItem item)
    {
        Console.WriteLine($@"Adding new inventory item! -> {JsonSerializer.Serialize(item)}");

        inventoryItems.Add(item);
        return CreatedAtAction(nameof(GetInventoryItem), new { id = item.Id }, item);
    }

    /// <summary>
    /// Represents the inventory of items.
    /// </summary>
    public class Inventory
    {
        /// <summary>
        /// Gets or sets the items in the inventory.
        /// </summary>
        public IEnumerable<InventoryItem> Items { get; set; } = [];
    }

    /// <summary>
    /// Provides a way to compare inventory items.
    /// </summary>
    internal sealed class InventoryItemEqualityComparer : IEqualityComparer<InventoryItem>
    {
        /// <inheritdoc/>
        public bool Equals(InventoryItem? x, InventoryItem? y) => x?.Id == y?.Id;

        /// <inheritdoc/>
        public int GetHashCode([DisallowNull] InventoryItem obj) => obj.GetHashCode();
    }

    /// <summary>
    /// Represents an item in the inventory.
    /// </summary>
    public class InventoryItem
    {
        /// <summary>
        /// Gets or sets the unique identifier of the item.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the name of the item.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets a description of the item.
        /// </summary>
        public required string Description { get; set; }

        /// <summary>
        /// Gets or sets an optional quote that describes the story of this item.
        /// </summary>
        public string? Quote { get; set; } = null;

        /// <summary>
        /// Gets or sets the type of the item.
        /// </summary>
        public required string Type { get; set; }

        /// <summary>
        /// Gets or sets the weight of the item.
        /// </summary>
        public required decimal Weight { get; set; }

        /// <summary>
        /// Gets or sets the optional dice used for this item.
        /// </summary>
        public string? Dice { get; set; }

        /// <summary>
        /// Gets or sets the URL of the image of the item.
        /// </summary>
        public required Uri ImageUrl { get; set; }
    }
}
