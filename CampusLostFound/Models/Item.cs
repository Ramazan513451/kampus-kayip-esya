namespace CampusLostFound.Models;

public class Item
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public ItemType Type { get; set; }
    public string Category { get; set; } = string.Empty;
    public string CampusLocation { get; set; } = string.Empty;
    public DateTime ItemDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string VerificationQuestion { get; set; } = string.Empty;
}
