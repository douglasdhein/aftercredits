
using AfterCredits.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace AfterCredits.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Review> Reviews { get; set; }

    public DbSet<ReviewLike> ReviewLikes { get; set; }

    public DbSet<ReviewComment> ReviewComments { get; set; }

    public DbSet<Notification> Notifications { get; set; }

    public DbSet<Favorite> Favorites { get; set; }

    public DbSet<WatchlistItem> WatchlistItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(user => user.Name)
                .HasMaxLength(100);

            entity.Property(user => user.Email)
                .HasMaxLength(255);

            entity.Property(user => user.PasswordHash)
                .HasMaxLength(255);

            entity.HasIndex(user => user.Email)
                .IsUnique();
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.Property(review => review.MediaType)
                .HasMaxLength(20);

            entity.Property(review => review.Rating)
                .HasPrecision(2, 1);

            entity.Property(review => review.Content)
                .HasMaxLength(2000);

            entity.HasOne(review => review.User)
                .WithMany(user => user.Reviews)
                .HasForeignKey(review => review.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(review => new
            {
                review.UserId,
                review.MediaId,
                review.MediaType
            })
                .IsUnique();
        });

        modelBuilder.Entity<ReviewLike>(entity =>
        {
            entity.HasOne(reviewLike => reviewLike.Review)
                .WithMany()
                .HasForeignKey(reviewLike => reviewLike.ReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(reviewLike => reviewLike.User)
                .WithMany()
                .HasForeignKey(reviewLike => reviewLike.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(reviewLike => new
            {
                reviewLike.ReviewId,
                reviewLike.UserId
            })
                .IsUnique();
        });

        modelBuilder.Entity<ReviewComment>(entity =>
        {
            entity.Property(reviewComment => reviewComment.Content)
                .HasMaxLength(500)
                .IsRequired();

            entity.HasOne(reviewComment => reviewComment.Review)
                .WithMany()
                .HasForeignKey(reviewComment => reviewComment.ReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(reviewComment => reviewComment.User)
                .WithMany()
                .HasForeignKey(reviewComment => reviewComment.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.Property(notification => notification.Type)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(notification => notification.RecipientUser)
                .WithMany()
                .HasForeignKey(notification => notification.RecipientUserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(notification => notification.ActorUser)
                .WithMany()
                .HasForeignKey(notification => notification.ActorUserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(notification => notification.Review)
                .WithMany()
                .HasForeignKey(notification => notification.ReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(notification => notification.ReviewComment)
                .WithMany()
                .HasForeignKey(notification => notification.ReviewCommentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(notification => new
            {
                notification.RecipientUserId,
                notification.IsRead
            });

            entity.HasIndex(notification => new
            {
                notification.RecipientUserId,
                notification.CreatedAt
            });

            entity.HasIndex(notification => new
            {
                notification.ReviewId,
                notification.ActorUserId
            })
                .IsUnique()
                .HasFilter("\"Type\" = 'like'");

            entity.HasIndex(notification => notification.ReviewCommentId)
                .IsUnique()
                .HasFilter("\"ReviewCommentId\" IS NOT NULL");
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.Property(favorite => favorite.MediaType)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(favorite => favorite.User)
                .WithMany()
                .HasForeignKey(favorite => favorite.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(favorite => new
            {
                favorite.UserId,
                favorite.MediaId,
                favorite.MediaType
            })
                .IsUnique();
        });

        modelBuilder.Entity<WatchlistItem>(entity =>
        {
            entity.Property(watchlistItem => watchlistItem.MediaType)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(watchlistItem => watchlistItem.User)
                .WithMany()
                .HasForeignKey(watchlistItem => watchlistItem.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(watchlistItem => new
            {
                watchlistItem.UserId,
                watchlistItem.MediaId,
                watchlistItem.MediaType
            })
                .IsUnique();
        });
    }
}
