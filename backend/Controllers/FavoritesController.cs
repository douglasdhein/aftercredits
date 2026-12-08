
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using AfterCredits.Api.Data;
using AfterCredits.Api.DTOs.MediaLists;
using AfterCredits.Api.Entities;
using AfterCredits.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AfterCredits.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/favorites")]
public class FavoritesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TmdbService _tmdbService;

    public FavoritesController(
        AppDbContext context,
        TmdbService tmdbService
    )
    {
        _context = context;
        _tmdbService = tmdbService;
    }

    [HttpGet]
    public async Task<ActionResult<List<MediaListItemResponseDto>>> GetFavorites()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out var userId) || userId <= 0)
        {
            return Unauthorized();
        }

        var favorites = await _context.Favorites
            .AsNoTracking()
            .Where(favorite => favorite.UserId == userId)
            .OrderByDescending(favorite => favorite.CreatedAt)
            .ThenByDescending(favorite => favorite.Id)
            .Select(favorite => new MediaListItemResponseDto
            {
                Id = favorite.Id,
                MediaId = favorite.MediaId,
                MediaType = favorite.MediaType,
                CreatedAt = favorite.CreatedAt
            })
            .ToListAsync();

        return Ok(favorites);
    }

    [HttpPut("{mediaType}/{mediaId:int}")]
    public async Task<IActionResult> AddFavorite(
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

        var userExists = await _context.Users
            .AnyAsync(user => user.Id == userId);

        if (!userExists)
        {
            return Unauthorized();
        }

        var favoriteExists = await _context.Favorites
            .AnyAsync(favorite =>
                favorite.UserId == userId &&
                favorite.MediaId == mediaId &&
                favorite.MediaType == mediaType
            );

        if (favoriteExists)
        {
            return NoContent();
        }

        try
        {
            if (mediaType == "movie")
            {
                await _tmdbService.GetMovieDetailsAsync(mediaId);
            }
            else
            {
                await _tmdbService.GetTvShowDetailsAsync(mediaId);
            }
        }
        catch (HttpRequestException exception)
            when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return NotFound(new
            {
                message = "Media not found."
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new
                {
                    message = "Failed to validate media with TMDB."
                }
            );
        }
        catch (InvalidOperationException)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new
                {
                    message = "Failed to validate media with TMDB."
                }
            );
        }
        catch (JsonException)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new
                {
                    message = "Invalid response received from TMDB."
                }
            );
        }
        catch (OperationCanceledException)
            when (!HttpContext.RequestAborted.IsCancellationRequested)
        {
            return StatusCode(
                StatusCodes.Status504GatewayTimeout,
                new
                {
                    message = "TMDB request timed out."
                }
            );
        }

        var favorite = new Favorite
        {
            UserId = userId,
            MediaId = mediaId,
            MediaType = mediaType
        };

        _context.Favorites.Add(favorite);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "IX_Favorites_UserId_MediaId_MediaType"
            })
        {
            return NoContent();
        }

        return NoContent();
    }

    [HttpDelete("{mediaType}/{mediaId:int}")]
    public async Task<IActionResult> RemoveFavorite(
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

        await _context.Favorites
            .Where(favorite =>
                favorite.UserId == userId &&
                favorite.MediaId == mediaId &&
                favorite.MediaType == mediaType
            )
            .ExecuteDeleteAsync();

        return NoContent();
    }
}
