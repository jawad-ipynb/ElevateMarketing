using ElevateMarketing.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ElevateMarketing.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<MediaFile> MediaFiles => Set<MediaFile>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── SubscriptionPlan seed config ───────────────────
        modelBuilder.Entity<SubscriptionPlan>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasData(
                new SubscriptionPlan
                {
                    Id = "bronze",
                    Name = "Starter",
                    Description = "Perfect for small businesses getting started with digital marketing.",
                    MonthlyPrice = 29.00m,
                    YearlyPrice = 23.00m,
                    MaxCampaigns = 3,
                    MaxEmailSends = 5000,
                    StorageLimit = "500 MB",
                    HasAiOptimization = false,
                    HasCustomIntegrations = false,
                    HasDedicatedManager = false,
                    IsFeatured = false,
                    BadgeColor = "#cd7f32"
                },
                new SubscriptionPlan
                {
                    Id = "silver",
                    Name = "Growth",
                    Description = "For growing brands that need more power and advanced insights.",
                    MonthlyPrice = 79.00m,
                    YearlyPrice = 63.00m,
                    MaxCampaigns = 15,
                    MaxEmailSends = 50000,
                    StorageLimit = "5 GB",
                    HasAiOptimization = true,
                    HasCustomIntegrations = false,
                    HasDedicatedManager = false,
                    IsFeatured = true,
                    BadgeColor = "#b0b8c4"
                },
                new SubscriptionPlan
                {
                    Id = "gold",
                    Name = "Enterprise",
                    Description = "Full-suite marketing for established brands with complex needs.",
                    MonthlyPrice = 199.00m,
                    YearlyPrice = 159.00m,
                    MaxCampaigns = 999,
                    MaxEmailSends = 0, // 0 = unlimited
                    StorageLimit = "50 GB",
                    HasAiOptimization = true,
                    HasCustomIntegrations = true,
                    HasDedicatedManager = true,
                    IsFeatured = false,
                    BadgeColor = "#e8a838"
                }
            );
        });

        // ── User unique email ──────────────────────────────
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // ── User → Plan relationship ───────────────────────
        modelBuilder.Entity<User>()
            .HasOne(u => u.Plan)
            .WithMany(p => p.Users)
            .HasForeignKey(u => u.PlanId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}