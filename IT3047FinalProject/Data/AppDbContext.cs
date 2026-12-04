using IT3047FinalProject.Models;
using Microsoft.EntityFrameworkCore;

namespace IT3047FinalProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TaikoGroup> TaikoGroups => Set<TaikoGroup>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for TaikoGroups
            modelBuilder.Entity<TaikoGroup>().HasData(
                new TaikoGroup
                {
                    Id = 1,
                    Name = "Cincinnati Dayton Taiko",
                    City = "Cincinnati",
                    State = "OH",
                    Description = "A community of taiko enthusiasts in the Cincinnati Dayton area.",
                    ContactEmail = "info@cincinnatidaytontaiko.org"
                },
                new TaikoGroup
                {
                    Id = 2,
                    Name = "Seattle Kokon Taiko",
                    City = "Seattle",
                    State = "WA",
                    Description = "A community group dedicated to the art of taiko drumming in Seattle.",
                    ContactEmail = "info@seattlekokontaiko.org"
                },
                new TaikoGroup
                {
                    Id = 3,
                    Name = "San Jose Taiko",
                    City = "San Jose",
                    State = "CA",
                    Description = "A long-running professional ensemble in San Jose.",
                    Website = "https://taiko.org/",
                    ContactEmail = "info@sanjosetaiko.org"
                }
            );
        }
    }
}
