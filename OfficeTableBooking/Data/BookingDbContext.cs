using Microsoft.EntityFrameworkCore;
using OfficeTableBooking.Models;

namespace OfficeTableBooking.Data;

/// <summary>
/// Entity Framework DbContext for the Office Table Booking system
/// </summary>
public class BookingDbContext : DbContext
{
    public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options)
    {
    }

    public DbSet<Location> Locations { get; set; }
    public DbSet<Table> Tables { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Location entity
        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).IsRequired();
            
            // Index for performance
            entity.HasIndex(e => e.Name);
        });

        // Configure Table entity
        modelBuilder.Entity<Table>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.Capacity).IsRequired();
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();

            // Foreign key relationship
            entity.HasOne(e => e.Location)
                  .WithMany(l => l.Tables)
                  .HasForeignKey(e => e.LocationId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Indexes for performance
            entity.HasIndex(e => e.LocationId);
            entity.HasIndex(e => new { e.LocationId, e.IsActive });
        });

        // Configure Booking entity
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UserName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UserEmail).IsRequired().HasMaxLength(200);
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();

            // Foreign key relationship
            entity.HasOne(e => e.Table)
                  .WithMany(t => t.Bookings)
                  .HasForeignKey(e => e.TableId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Indexes for performance
            entity.HasIndex(e => e.TableId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => new { e.StartTime, e.EndTime });
            entity.HasIndex(e => new { e.TableId, e.Status });
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Locations
        modelBuilder.Entity<Location>().HasData(
            new Location { Id = 1, Name = "Downtown Office", Address = "123 Main St, Downtown", Description = "Modern office space in the heart of downtown", CreatedAt = DateTime.UtcNow },
            new Location { Id = 2, Name = "Tech Hub", Address = "456 Innovation Blvd, Tech District", Description = "State-of-the-art technology center", CreatedAt = DateTime.UtcNow },
            new Location { Id = 3, Name = "Business Center", Address = "789 Commerce Ave, Business District", Description = "Professional business environment", CreatedAt = DateTime.UtcNow }
        );

        // Seed Tables
        modelBuilder.Entity<Table>().HasData(
            // Downtown Office tables
            new Table { Id = 1, Name = "Conference Room A", LocationId = 1, Capacity = 8, Description = "Large conference room with projector", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Table { Id = 2, Name = "Meeting Room B", LocationId = 1, Capacity = 4, Description = "Small meeting room for team discussions", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Table { Id = 3, Name = "Boardroom", LocationId = 1, Capacity = 12, Description = "Executive boardroom with video conferencing", IsActive = true, CreatedAt = DateTime.UtcNow },
            
            // Tech Hub tables
            new Table { Id = 4, Name = "Innovation Lab", LocationId = 2, Capacity = 6, Description = "Creative space with whiteboards", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Table { Id = 5, Name = "Dev Room 1", LocationId = 2, Capacity = 4, Description = "Development team meeting room", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Table { Id = 6, Name = "Collaboration Space", LocationId = 2, Capacity = 10, Description = "Open collaboration area", IsActive = true, CreatedAt = DateTime.UtcNow },
            
            // Business Center tables
            new Table { Id = 7, Name = "Executive Suite", LocationId = 3, Capacity = 6, Description = "Premium meeting space", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Table { Id = 8, Name = "Training Room", LocationId = 3, Capacity = 15, Description = "Large training and presentation room", IsActive = true, CreatedAt = DateTime.UtcNow }
        );
    }
}