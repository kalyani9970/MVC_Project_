using Blood_Donation_System.Data;
using Blood_Donation_System.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ─── Register Services ───────────────────────────────────────────────────────

builder.Services.AddControllersWithViews();

// Use In-Memory Database (no SQL Server needed!)
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DbCon")));

// ─── Build App ───────────────────────────────────────────────────────────────

var app = builder.Build();

// ─── Seed Data (InMemory requires manual seeding) ────────────────────────────

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    SeedData(context);
}

// ─── Middleware Pipeline ─────────────────────────────────────────────────────

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// ─── Seed Method ─────────────────────────────────────────────────────────────

static void SeedData(AppDbContext context)
{
    if (!context.BloodInventories.Any())
    {
        context.BloodInventories.AddRange(
            new BloodInventory { BloodType = "A+", AvailableUnits = 45 },
            new BloodInventory { BloodType = "A-", AvailableUnits = 12 },
            new BloodInventory { BloodType = "B+", AvailableUnits = 38 },
            new BloodInventory { BloodType = "B-", AvailableUnits = 8 },
            new BloodInventory { BloodType = "AB+", AvailableUnits = 25 },
            new BloodInventory { BloodType = "AB-", AvailableUnits = 5 },
            new BloodInventory { BloodType = "O+", AvailableUnits = 60 },
            new BloodInventory { BloodType = "O-", AvailableUnits = 3 }
        );
    }

    if (!context.Donors.Any())
    {
        context.Donors.AddRange(
            new Donor
            {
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

    if (!context.BloodRequests.Any())
    {
        context.BloodRequests.Add(new BloodRequest
        {
            PatientName = "Amit Verma",
            BloodType = "B+",
            UnitsRequired = 2,
            HospitalName = "City Hospital Pune",
            ContactNumber = "9123456789",
            Status = RequestStatus.Pending,
            RequestDate = DateTime.Now.AddDays(-1)
        });
    }
    context.SaveChanges();
}