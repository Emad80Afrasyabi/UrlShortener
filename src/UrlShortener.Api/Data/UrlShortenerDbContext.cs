using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Urls;

namespace UrlShortener.Api.Data;

public class UrlShortenerDbContext(DbContextOptions<UrlShortenerDbContext> options) : DbContext(options)
{
    public DbSet<ShortenedUrl> ShortenedUrls { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ShortenedUrl>(entity =>
        {
            // Table configuration
            entity.ToTable("ShortenedUrls");

            // Primary key configuration
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

            // Property configurations
            entity.Property(e => e.LongUrl)
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            entity.Property(e => e.ShortUrl)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)");

            entity.Property(e => e.CreatedBy)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            entity.Property(e => e.CreatedOn)
                .IsRequired()
                .HasColumnType("datetimeoffset");

            // Index configurations
            entity.HasIndex(e => e.ShortUrl)
                .IsUnique()
                .HasDatabaseName("IX_ShortenedUrls_ShortUrl");
        });
    }
}

