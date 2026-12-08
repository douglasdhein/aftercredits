
namespace AfterCredits.Api.DTOs.MediaLists;

public class MediaListItemResponseDto
{
    public int Id { get; set; }

    public int MediaId { get; set; }

    public string MediaType { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
