
using Microsoft.EntityFrameworkCore;
using SubscriberAPI.Models;

namespace SubscriberAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Subscriber> Subscribers { get; set; }
    }
}
