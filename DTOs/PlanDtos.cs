using System.ComponentModel.DataAnnotations;

namespace ElevateMarketing.API.DTOs;

public class PlanDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal MonthlyPrice { get; set; }
    public decimal YearlyPrice { get; set; }
    public int MaxCampaigns { get; set; }
    public int MaxEmailSends { get; set; }
    public string StorageLimit { get; set; } = string.Empty;
    public bool HasAiOptimization { get; set; }
    public bool HasCustomIntegrations { get; set; }
    public bool HasDedicatedManager { get; set; }
    public bool IsFeatured { get; set; }
    public string BadgeColor { get; set; } = string.Empty;
}

public class PurchasePlanRequest
{
    [Required(ErrorMessage = "Please select a plan.")]
    public string PlanId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a billing cycle.")]
    [RegularExpression("^(monthly|yearly)$", ErrorMessage = "Billing cycle must be 'monthly' or 'yearly'.")]
    public string BillingCycle { get; set; } = "monthly";

    public string? CardNumber { get; set; }
}

public class PurchaseResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? PlanName { get; set; }
    public decimal Amount { get; set; }
    public string BillingCycle { get; set; } = string.Empty;
}

public class PurchaseHistoryDto
{
    public int Id { get; set; }
    public string PlanId { get; set; } = string.Empty;
    public string? PlanName { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string BillingCycle { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? CardLastFour { get; set; }
    public DateTime TransactionDate { get; set; }
}