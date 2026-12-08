using Microsoft.EntityFrameworkCore;
using TripPlannerApi.Models;

namespace TripPlannerApi.Data
{
    public class TripContext(DbContextOptions<TripContext> options) : DbContext(options)
    {

        public DbSet<User> Users { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Tag> Tags { get; set; }
    }
}