namespace AfterCredits.Api.Entities;

public class Notification
{
    public int Id { get; set; }

    public int RecipientUserId { get; set; }

    public User RecipientUser { get; set; } = null!;

    public int ActorUserId { get; set; }

    public User ActorUser { get; set; } = null!;

    public int ReviewId { get; set; }

    public Review Review { get; set; } = null!;

    public int? ReviewCommentId { get; set; }

    public ReviewComment? ReviewComment { get; set; }

    public string Type { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}