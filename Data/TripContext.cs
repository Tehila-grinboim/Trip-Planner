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
                new Trip { Id = 1, Name = "פריז למשפחות", Destination = "פריז", Date = new DateTime(2027, 3, 10), Price = 3890, MaxPeople = 40, Description = "5 ימים בפריז, כולל טיסות, מלון וארוחות בוקר. מגדל אייפל, שיט על נהר הסיין ויום בגנים, בקצב רגוע ובמסלולים נגישים.", ImageUrl = "images/trip1.jpg" },
                new Trip { Id = 2, Name = "לונדון ברגל", Destination = "לונדון", Date = new DateTime(2027, 3, 20), Price = 4290, MaxPeople = 30, Description = "5 ימים בלונדון, כולל טיסות ומלון במרכז העיר. ביג בן, גשר המצודה והשווקים, במסלולים ארוכים ברגל שמתאימים למי שאוהב ללכת הרבה.", ImageUrl = "images/trip2.jpg" },
                new Trip { Id = 3, Name = "בודפסט על הדנובה", Destination = "בודפסט", Date = new DateTime(2027, 4, 5), Price = 2490, MaxPeople = 50, Description = "4 ימים בבודפסט, כולל טיסות ומלון. בניין הפרלמנט, שיט ערב על הדנובה ויום בפארק העירוני, מתאים גם לילדים.", ImageUrl = "images/trip3.jpg" },
                new Trip { Id = 4, Name = "וינה בשלושה ימים", Destination = "וינה", Date = new DateTime(2027, 4, 18), Price = 1500, MaxPeople = 20, Description = "3 ימים בווינה, כולל טיסה ומלון. ארמון שנברון והגנים שלו, העיר העתיקה ובתי הקפה, בקבוצה קטנה.", ImageUrl = "images/trip4.jpg" },
                new Trip { Id = 5, Name = "רומא העתיקה", Destination = "רומא", Date = new DateTime(2027, 5, 2), Price = 3290, MaxPeople = 45, Description = "5 ימים ברומא, כולל טיסות, מלון ומדריך. הקולוסיאום, הפורום הרומי ומזרקת טרווי, עם ערב חופשי בטרסטוורה.", ImageUrl = "images/trip5.jpg" },
                new Trip { Id = 6, Name = "טביליסי והקווקז", Destination = "טביליסי", Date = new DateTime(2027, 5, 15), Price = 3690, MaxPeople = 25, Description = "7 ימים בגאורגיה, כולל טיסות, מלונות והסעות. העיר העתיקה של טביליסי, מבצר נריקלה ויומיים בהרי הקווקז.", ImageUrl = "images/trip6.jpg" },
                new Trip { Id = 7, Name = "ניו יורק הגדולה", Destination = "ניו יורק", Date = new DateTime(2027, 6, 1), Price = 9900, MaxPeople = 60, Description = "8 ימים בניו יורק, כולל טיסות ומלון במנהטן. אמפייר סטייט, סנטרל פארק, פסל החירות וגשר ברוקלין.", ImageUrl = "images/trip7.jpg" },
                new Trip { Id = 8, Name = "הודו הקלאסית", Destination = "הודו", Date = new DateTime(2026, 11, 1), Price = 11900, MaxPeople = 35, Description = "14 ימים בצפון הודו, כולל טיסות, מלונות ומדריך. דלהי, הטאג' מהאל באגרה והארמונות של ג'איפור.", ImageUrl = "images/trip8.jpg" }
            );

            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, UserId = 2, TripId = 1, People = 2, CreatedAt = new DateTime(2026, 12, 1), Status = BookingStatus.Active },
                new Booking { Id = 2, UserId = 2, TripId = 3, People = 4, CreatedAt = new DateTime(2026, 12, 2), Status = BookingStatus.Active },
                new Booking { Id = 3, UserId = 1, TripId = 5, People = 1, CreatedAt = new DateTime(2026, 12, 3), Status = BookingStatus.Active }
            );

        }
    }
}