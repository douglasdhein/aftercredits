namespace AfterCredits.Api.DTOs.Notifications;

public class NotificationResponseDto
{
    public int Id { get; set; }

    public int ActorUserId { get; set; }

    public string ActorUserName { get; set; } = string.Empty;

    public int ReviewId { get; set; }

    public int? ReviewCommentId { get; set; }

    public int MediaId { get; set; }

    public string MediaType { get; set; } = string.Empty;

    public string MediaTitle { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }
}