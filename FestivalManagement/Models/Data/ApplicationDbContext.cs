using Microsoft.EntityFrameworkCore;
using FestivalManagement.Models;

namespace FestivalManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Festival> Festivals { get; set; }
    }
}