using Blood_Donation_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Blood_Donation_System.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // DbSets = tables in database
        public DbSet<Donor> Donors { get; set; }
        public DbSet<BloodInventory> BloodInventories { get; set; }
        public DbSet<BloodRequest> BloodRequests { get; set; }

        // Seed initial data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed blood types into inventory
            modelBuilder.Entity<BloodInventory>().HasData(
                new BloodInventory { Id = 1, BloodType = "A+", AvailableUnits = 45 },
                new BloodInventory { Id = 2, BloodType = "A-", AvailableUnits = 12 },
                new BloodInventory { Id = 3, BloodType = "B+", AvailableUnits = 38 },
                new BloodInventory { Id = 4, BloodType = "B-", AvailableUnits = 8 },
                new BloodInventory { Id = 5, BloodType = "AB+", AvailableUnits = 25 },
                new BloodInventory { Id = 6, BloodType = "AB-", AvailableUnits = 5 },
                new BloodInventory { Id = 7, BloodType = "O+", AvailableUnits = 60 },
                new BloodInventory { Id = 8, BloodType = "O-", AvailableUnits = 3 }
            );

            // Seed sample donors
            modelBuilder.Entity<Donor>().HasData(
                new Donor
                {
                    Id = 1,
                    FullName = "Rahul Sharma",
                    Age = 28,
                    BloodType = "A+",
                    ContactNumber = "9876543210",
                    Email = "rahul@example.com",
                    City = "Pune",
                    IsAvailable = true,
                    RegistrationDate = DateTime.Now.AddDays(-30)
                },
                new Donor
                {
                    Id = 2,
                    FullName = "Priya Patel",
                    Age = 24,
                    BloodType = "O-",
                    ContactNumber = "9876543211",
                    Email = "priya@example.com",
                    City = "Mumbai",
                    IsAvailable = true,
                    RegistrationDate = DateTime.Now.AddDays(-15)
                }
            );
        }
    }
}
