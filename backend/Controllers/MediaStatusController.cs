
using System.Security.Claims;
using AfterCredits.Api.Data;
using AfterCredits.Api.DTOs.MediaLists;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AfterCredits.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/media-status")]
public class MediaStatusController : ControllerBase
{
    private readonly AppDbContext _context;

    public MediaStatusController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{mediaType}/{mediaId:int}")]
    public async Task<ActionResult<MediaStatusResponseDto>> GetMediaStatus(
        string mediaType,
        int mediaId
    )
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out var userId) || userId <= 0)
        {
            return Unauthorized();
        }

        mediaType = mediaType.Trim().ToLowerInvariant();

        if (mediaType != "movie" && mediaType != "tv")
        {
            return BadRequest(new
            {
                message = "Invalid media type."
            });
        }

        if (mediaId <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid media ID."
            });
        }

        var isFavorite = await _context.Favorites
            .AnyAsync(favorite =>
                favorite.UserId == userId &&
                favorite.MediaId == mediaId &&
                favorite.MediaType == mediaType
            );

        var isInWatchlist = await _context.WatchlistItems
            .AnyAsync(watchlistItem =>
                watchlistItem.UserId == userId &&
                watchlistItem.MediaId == mediaId &&
                watchlistItem.MediaType == mediaType
            );

        var response = new MediaStatusResponseDto
        {
            MediaId = mediaId,
            MediaType = mediaType,
            IsFavorite = isFavorite,
            IsInWatchlist = isInWatchlist
        };

        return Ok(response);
    }
}
