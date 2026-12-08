
namespace AfterCredits.Api.DTOs.MediaLists;

public class MediaStatusResponseDto
{
    public int MediaId { get; set; }

    public string MediaType { get; set; } = string.Empty;

    public bool IsFavorite { get; set; }

    public bool IsInWatchlist { get; set; }
}
