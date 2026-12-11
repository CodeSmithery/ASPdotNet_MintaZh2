using Microsoft.EntityFrameworkCore;
using MintaZh2.Domain;
using System.Xml.Linq;

namespace MintaZh2.Data
{
    public class LabDbContext : DbContext
    {
        public DbSet<Equipment> Equipment { get; set; }
        public LabDbContext(DbContextOptions<LabDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Equipment>().HasData(
                new Equipment
                {
                    Id = 1,
                    Name = "Projektor",
                    Room = "Room 10",
                    IsAvailable = true
                },
                new Equipment
                {
                    Id = 2,
                    Name = "Laptop",
                    Room = "Room 10",
                    IsAvailable = false
                },
                new Equipment
                {
                    Id = 3,
                    Name = "Monitor",
                    Room = "Room 11",
                    IsAvailable = true
                }
                );
        }
    }
}
