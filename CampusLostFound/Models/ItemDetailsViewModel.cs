namespace CampusLostFound.Models;

public class ItemDetailsViewModel
{
    public Item Item { get; set; } = new();
    public ClaimRequestViewModel ClaimForm { get; set; } = new();
    public bool IsClaimSubmitted { get; set; }
    public string? StatusMessage { get; set; }
}
