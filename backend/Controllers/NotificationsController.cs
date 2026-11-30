using System.Security.Claims;
using AfterCredits.Api.Data;
using AfterCredits.Api.DTOs.Notifications;
using AfterCredits.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AfterCredits.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TmdbService _tmdbService;

    public NotificationsController(
        AppDbContext context,
        TmdbService tmdbService
    )
    {
        _context = context;
        _tmdbService = tmdbService;
    }

    [HttpGet]
    public async Task<ActionResult<List<NotificationResponseDto>>> GetNotifications()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var notifications = await _context.Notifications
            .AsNoTracking()
            .Where(notification =>
                notification.RecipientUserId == userId
            )
            .OrderByDescending(notification => notification.CreatedAt)
            .ThenByDescending(notification => notification.Id)
            .Take(20)
            .Select(notification => new
            {
                notification.Id,
                notification.ActorUserId,
                ActorUserName = notification.ActorUser.Name,
                notification.ReviewId,
                notification.ReviewCommentId,
                notification.Review.MediaId,
                notification.Review.MediaType,
                notification.Type,
                notification.IsRead,
                notification.CreatedAt
            })
            .ToListAsync();

        var response = new List<NotificationResponseDto>();

        var mediaTitles = new Dictionary<
            (int MediaId, string MediaType),
            string
        >();

        foreach (var notification in notifications)
        {
            var mediaKey = (
                notification.MediaId,
                notification.MediaType
            );

            if (!mediaTitles.TryGetValue(mediaKey, out var mediaTitle))
            {
                mediaTitle = await GetMediaTitleAsync(
                    notification.MediaId,
                    notification.MediaType
                );

                mediaTitles[mediaKey] = mediaTitle;
            }

            response.Add(new NotificationResponseDto
            {
                Id = notification.Id,
                ActorUserId = notification.ActorUserId,
                ActorUserName = notification.ActorUserName,
                ReviewId = notification.ReviewId,
                ReviewCommentId = notification.ReviewCommentId,
                MediaId = notification.MediaId,
                MediaType = notification.MediaType,
                MediaTitle = mediaTitle,
                Type = notification.Type,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt
            });
        }

        return Ok(response);
    }

    [HttpGet("unread-count")]
    public async Task<ActionResult<NotificationUnreadCountDto>> GetUnreadCount()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var unreadCount = await _context.Notifications
            .CountAsync(notification =>
                notification.RecipientUserId == userId &&
                !notification.IsRead
            );

        return Ok(new NotificationUnreadCountDto
        {
            UnreadCount = unreadCount
        });
    }

    [HttpPatch("{notificationId:int}/read")]
    public async Task<IActionResult> MarkAsRead(
        int notificationId
    )
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var notification = await _context.Notifications
            .FirstOrDefaultAsync(notification =>
                notification.Id == notificationId &&
                notification.RecipientUserId == userId
            );

        if (notification is null)
        {
            return NotFound(new
            {
                message = "Notification not found."
            });
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;

            await _context.SaveChangesAsync();
        }

        return NoContent();
    }

    [HttpPatch("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        await _context.Notifications
            .Where(notification =>
                notification.RecipientUserId == userId &&
                !notification.IsRead
            )
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    notification => notification.IsRead,
                    true
                )
            );

        return NoContent();
    }

    private async Task<string> GetMediaTitleAsync(
        int mediaId,
        string mediaType
    )
    {
        try
        {
            if (mediaType == "movie")
            {
                var movie = await _tmdbService
                    .GetMovieDetailsAsync(mediaId);

                return movie.Title;
            }

            if (mediaType == "tv")
            {
                var tvShow = await _tmdbService
                    .GetTvShowDetailsAsync(mediaId);

                return tvShow.Name;
            }
        }
        catch (HttpRequestException)
        {
            return "Title unavailable";
        }
        catch (InvalidOperationException)
        {
            return "Title unavailable";
        }

        return "Title unavailable";
    }
}