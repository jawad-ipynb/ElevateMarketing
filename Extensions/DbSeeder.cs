using ElevateMarketing.API.Data;
using ElevateMarketing.API.Models;
using BCrypt.Net;

namespace ElevateMarketing.API.Extensions;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Only seed if no users exist
        if (db.Users.Any()) return;

        // Create demo user
        var demoUser = new User
        {
            FirstName = "Alex",
            LastName = "Morgan",
            Email = "alex@demo.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("demo123"),
            Company = "Demo Corp",
            Role = "User",
            PlanId = "silver",
            CreatedAt = DateTime.UtcNow,
            LastLoginAt = DateTime.UtcNow
        };
        db.Users.Add(demoUser);

        // Create admin user
        var adminUser = new User
        {
            FirstName = "Admin",
            LastName = "Elevate",
            Email = "admin@elevate.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Company = "Elevate Marketing",
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };
        db.Users.Add(adminUser);

        // Create a sample transaction for the demo user
        db.Transactions.Add(new Transaction
        {
            PlanId = "silver",
            Amount = 79.00m,
            Currency = "USD",
            BillingCycle = "monthly",
            Status = "Completed",
            CardLastFour = "4242",
            TransactionDate = DateTime.UtcNow,
            UserId = 1
        });

        db.SaveChanges();
    }
}