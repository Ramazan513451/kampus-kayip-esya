namespace CampusLostFound.Models;

public class ItemFilterViewModel
{
    public ItemType? Type { get; set; }
    public string? Category { get; set; }
    public string? CampusLocation { get; set; }
    public string? SearchQuery { get; set; }

    public IReadOnlyList<string> Categories { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> CampusLocations { get; set; } = Array.Empty<string>();
    public IReadOnlyList<Item> Items { get; set; } = Array.Empty<Item>();
}
