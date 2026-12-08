
namespace AfterCredits.Api.Entities;

public class WatchlistItem
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int MediaId { get; set; }

    public string MediaType { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
