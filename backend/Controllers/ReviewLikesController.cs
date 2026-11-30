using System.Security.Claims;
using AfterCredits.Api.Data;
using AfterCredits.Api.DTOs.Reviews;
using AfterCredits.Api.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AfterCredits.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/reviews/{reviewId:int}/likes")]
public class ReviewLikesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReviewLikesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ReviewLikeResponseDto>> LikeReview(
        int reviewId
    )
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var userExists = await _context.Users
            .AnyAsync(user => user.Id == userId);

        if (!userExists)
        {
            return Unauthorized();
        }

        var review = await _context.Reviews
            .AsNoTracking()
            .FirstOrDefaultAsync(review => review.Id == reviewId);

        if (review is null)
        {
            return NotFound(new
            {
                message = "Review not found."
            });
        }

        var existingLike = await _context.ReviewLikes
            .FirstOrDefaultAsync(reviewLike =>
                reviewLike.ReviewId == reviewId &&
                reviewLike.UserId == userId
            );

        if (existingLike is null)
        {
            var reviewLike = new ReviewLike
            {
                ReviewId = reviewId,
                UserId = userId
            };

            _context.ReviewLikes.Add(reviewLike);

            if (review.UserId != userId)
            {
                var notification = new Notification
                {
                    RecipientUserId = review.UserId,
                    ActorUserId = userId,
                    ReviewId = reviewId,
                    ReviewCommentId = null,
                    Type = "like",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Notifications.Add(notification);
            }

            await _context.SaveChangesAsync();
        }

        var likesCount = await _context.ReviewLikes
            .CountAsync(reviewLike =>
                reviewLike.ReviewId == reviewId
            );

        return Ok(new ReviewLikeResponseDto
        {
            ReviewId = reviewId,
            LikesCount = likesCount,
            IsLikedByCurrentUser = true
        });
    }

    [HttpDelete]
    public async Task<ActionResult<ReviewLikeResponseDto>> UnlikeReview(
        int reviewId
    )
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var userExists = await _context.Users
            .AnyAsync(user => user.Id == userId);

        if (!userExists)
        {
            return Unauthorized();
        }

        var reviewExists = await _context.Reviews
            .AnyAsync(review => review.Id == reviewId);

        if (!reviewExists)
        {
            return NotFound(new
            {
                message = "Review not found."
            });
        }

        var existingLike = await _context.ReviewLikes
            .FirstOrDefaultAsync(reviewLike =>
                reviewLike.ReviewId == reviewId &&
                reviewLike.UserId == userId
            );

        if (existingLike is not null)
        {
            _context.ReviewLikes.Remove(existingLike);

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(notification =>
                    notification.ReviewId == reviewId &&
                    notification.ActorUserId == userId &&
                    notification.Type == "like"
                );

            if (notification is not null)
            {
                _context.Notifications.Remove(notification);
            }

            await _context.SaveChangesAsync();
        }

        var likesCount = await _context.ReviewLikes
            .CountAsync(reviewLike =>
                reviewLike.ReviewId == reviewId
            );

        return Ok(new ReviewLikeResponseDto
        {
            ReviewId = reviewId,
            LikesCount = likesCount,
            IsLikedByCurrentUser = false
        });
    }
}