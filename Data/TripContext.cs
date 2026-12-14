using Microsoft.EntityFrameworkCore;
using TripPlannerApi.Helpers;
using TripPlannerApi.Models;
using static TripPlannerApi.Models.Enums;
namespace TripPlannerApi.Data
{
    public class TripContext(DbContextOptions<TripContext> options) : DbContext(options)
    {

        public DbSet<User> Users { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Tag> Tags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---------- User ----------
            modelBuilder.Entity<User>().HasIndex(u => u.Name).IsUnique();
            modelBuilder.Entity<User>().Property(u => u.Name).HasMaxLength(50);
            modelBuilder.Entity<User>().Property(u => u.FullName).HasMaxLength(100);
            modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();

            // ---------- Trip ----------
            modelBuilder.Entity<Trip>().Property(t => t.Name).HasMaxLength(100);
            modelBuilder.Entity<Trip>().Property(t => t.Destination).HasMaxLength(100);
            modelBuilder.Entity<Trip>().Property(t => t.Description).HasMaxLength(1000);
            modelBuilder.Entity<Trip>().Property(t => t.ImageUrl).HasMaxLength(300);
            modelBuilder.Entity<Trip>().Property(t => t.Price).HasPrecision(10, 2);
            modelBuilder.Entity<Trip>().Ignore(t => t.IsPast);
            modelBuilder.Entity<Trip>().Ignore(t => t.AvailableSeats);

            modelBuilder.Entity<Trip>().HasMany(t => t.Tags).WithMany(g => g.Trips).UsingEntity(j => j.HasData(
              new { TripsId = 1, TagsId = 1 },
                new { TripsId = 1, TagsId = 3 },
                 new { TripsId = 2, TagsId = 2 },
                new { TripsId = 3, TagsId = 1 }
            ));
            // ---------- Booking ----------
            modelBuilder.Entity<Booking>().Property(b => b.Status).HasConversion<string>();

            // ---------- Tag ----------
            modelBuilder.Entity<Tag>().Property(g => g.Name).HasMaxLength(50);
            // ---------- Seed ----------
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "admin", FullName = "מנהלת המערכת", PasswordHash = PasswordHelper.Hash("admin123"), Role = UserRole.Admin },
                new User { Id = 2, Name = "user1", FullName = "משתמשת רגילה", PasswordHash = PasswordHelper.Hash("user123"), Role = UserRole.User }
            );

            modelBuilder.Entity<Tag>().HasData(
                new Tag { Id = 1, Name = "משפחתי" },
                new Tag { Id = 2, Name = "קשה" },
                new Tag { Id = 3, Name = "נגיש" }
            );

            modelBuilder.Entity<Trip>().HasData(
                new Trip { Id = 1, Name = "טיול 1", Destination = "פריז", Date = new DateTime(2027, 3, 10), Price = 150, MaxPeople = 40, Description = "תיאור טיול 1", ImageUrl = "images/trip1.jpg" },
                new Trip { Id = 2, Name = "טיול 2", Destination = "לונדון", Date = new DateTime(2027, 3, 20), Price = 220, MaxPeople = 30, Description = "תיאור טיול 2", ImageUrl = "images/trip2.jpg" },
                new Trip { Id = 3, Name = "טיול 3", Destination = "בודפסט", Date = new DateTime(2027, 4, 5), Price = 90, MaxPeople = 50, Description = "תיאור טיול 3", ImageUrl = "images/trip3.jpg" },
                new Trip { Id = 4, Name = "טיול 4", Destination = "וינה", Date = new DateTime(2027, 4, 18), Price = 300, MaxPeople = 20, Description = "תיאור טיול 4", ImageUrl = "images/trip4.jpg" },
                new Trip { Id = 5, Name = "טיול 5", Destination = "רומא", Date = new DateTime(2027, 5, 2), Price = 120, MaxPeople = 45, Description = "תיאור טיול 5", ImageUrl = "images/trip5.jpg" },
                new Trip { Id = 6, Name = "טיול 6", Destination = "טביליסי", Date = new DateTime(2027, 5, 15), Price = 250, MaxPeople = 25, Description = "תיאור טיול 6", ImageUrl = "images/trip6.jpg" },
                new Trip { Id = 7, Name = "טיול 7", Destination = "ניו יורק", Date = new DateTime(2027, 6, 1), Price = 80, MaxPeople = 60, Description = "תיאור טיול 7", ImageUrl = "images/trip7.jpg" },
                new Trip { Id = 8, Name = "טיול 8", Destination = "הודו", Date = new DateTime(2026, 11, 1), Price = 180, MaxPeople = 35, Description = "טיול שכבר עבר", ImageUrl = "images/trip8.jpg" }
            );

            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, UserId = 2, TripId = 1, People = 2, CreatedAt = new DateTime(2026, 12, 1), Status = BookingStatus.Active },
                new Booking { Id = 2, UserId = 2, TripId = 3, People = 4, CreatedAt = new DateTime(2026, 12, 2), Status = BookingStatus.Active },
                new Booking { Id = 3, UserId = 1, TripId = 5, People = 1, CreatedAt = new DateTime(2026, 12, 3), Status = BookingStatus.Active }
            );

        }
    }
}