using ElevateMarketing.API.Data;
using ElevateMarketing.API.DTOs;
using ElevateMarketing.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ElevateMarketing.API.Services;

public class PlanService : IPlanService
{
    private readonly AppDbContext _db;

    public PlanService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<PlanDto>> GetAllPlansAsync()
    {
        return await _db.SubscriptionPlans
            .OrderBy(p => p.MonthlyPrice)
            .Select(p => new PlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                MonthlyPrice = p.MonthlyPrice,
                YearlyPrice = p.YearlyPrice,
                MaxCampaigns = p.MaxCampaigns,
                MaxEmailSends = p.MaxEmailSends,
                StorageLimit = p.StorageLimit,
                HasAiOptimization = p.HasAiOptimization,
                HasCustomIntegrations = p.HasCustomIntegrations,
                HasDedicatedManager = p.HasDedicatedManager,
                IsFeatured = p.IsFeatured,
                BadgeColor = p.BadgeColor
            })
            .ToListAsync();
    }

    public async Task<PlanDto?> GetPlanByIdAsync(string planId)
    {
        var plan = await _db.SubscriptionPlans.FindAsync(planId);
        if (plan == null) return null;

        return new PlanDto
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            MonthlyPrice = plan.MonthlyPrice,
            YearlyPrice = plan.YearlyPrice,
            MaxCampaigns = plan.MaxCampaigns,
            MaxEmailSends = plan.MaxEmailSends,
            StorageLimit = plan.StorageLimit,
            HasAiOptimization = plan.HasAiOptimization,
            HasCustomIntegrations = plan.HasCustomIntegrations,
            HasDedicatedManager = plan.HasDedicatedManager,
            IsFeatured = plan.IsFeatured,
            BadgeColor = plan.BadgeColor
        };
    }

    public async Task<PurchaseResponse> PurchasePlanAsync(int userId, PurchasePlanRequest request)
    {
        var plan = await _db.SubscriptionPlans.FindAsync(request.PlanId);
        if (plan == null)
            return new PurchaseResponse { Success = false, Message = "Invalid plan selected." };

        if (request.BillingCycle != "monthly" && request.BillingCycle != "yearly")
            return new PurchaseResponse { Success = false, Message = "Billing cycle must be monthly or yearly." };

        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return new PurchaseResponse { Success = false, Message = "User not found." };

        var price = request.BillingCycle == "monthly" ? plan.MonthlyPrice : plan.YearlyPrice;
        string? lastFour = null;
        if (!string.IsNullOrEmpty(request.CardNumber) && request.CardNumber.Length >= 4)
            lastFour = request.CardNumber[^4..];

        user.PlanId = plan.Id;

        var transaction = new Transaction
        {
            PlanId = plan.Id,
            Amount = price,
            Currency = "USD",
            BillingCycle = request.BillingCycle,
            Status = "Completed",
            CardLastFour = lastFour,
            TransactionDate = DateTime.UtcNow,
            UserId = user.Id
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        return new PurchaseResponse
        {
            Success = true,
            Message = $"Successfully subscribed to {plan.Name} plan!",
            PlanName = plan.Name,
            Amount = price,
            BillingCycle = request.BillingCycle
        };
    }

    public async Task<PlanDto?> GetUserPlanAsync(int userId)
    {
        var user = await _db.Users
            .Include(u => u.Plan)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.Plan == null) return null;

        var p = user.Plan;
        return new PlanDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            MonthlyPrice = p.MonthlyPrice,
            YearlyPrice = p.YearlyPrice,
            MaxCampaigns = p.MaxCampaigns,
            MaxEmailSends = p.MaxEmailSends,
            StorageLimit = p.StorageLimit,
            HasAiOptimization = p.HasAiOptimization,
            HasCustomIntegrations = p.HasCustomIntegrations,
            HasDedicatedManager = p.HasDedicatedManager,
            IsFeatured = p.IsFeatured,
            BadgeColor = p.BadgeColor
        };
    }

    public async Task<List<PurchaseHistoryDto>> GetPurchaseHistoryAsync(int userId)
    {
        var transactions = await _db.Transactions
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();

        // Get plan names in a separate query to avoid subquery issues
        var planIds = transactions.Select(t => t.PlanId).Distinct().ToList();
        var planNames = await _db.SubscriptionPlans
            .Where(p => planIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.Name);

        return transactions.Select(t => new PurchaseHistoryDto
        {
            Id = t.Id,
            PlanId = t.PlanId,
            PlanName = planNames.ContainsKey(t.PlanId) ? planNames[t.PlanId] : t.PlanId,
            Amount = t.Amount,
            Currency = t.Currency,
            BillingCycle = t.BillingCycle,
            Status = t.Status,
            CardLastFour = t.CardLastFour,
            TransactionDate = t.TransactionDate
        }).ToList();
    }
}