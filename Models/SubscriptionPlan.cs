using System.ComponentModel.DataAnnotations;

namespace ElevateMarketing.API.Models;

public class SubscriptionPlan
{
    [Key, MaxLength(20)]
    public string Id { get; set; } = string.Empty; // "bronze", "silver", "gold"

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public decimal MonthlyPrice { get; set; }

    public decimal YearlyPrice { get; set; }

    public int MaxCampaigns { get; set; }

    public int MaxEmailSends { get; set; }

    [MaxLength(20)]
    public string StorageLimit { get; set; } = "500 MB";

    public bool HasAiOptimization { get; set; }

    public bool HasCustomIntegrations { get; set; }

    public bool HasDedicatedManager { get; set; }

    public bool IsFeatured { get; set; }

    [MaxLength(20)]
    public string BadgeColor { get; set; } = "#cd7f32";

    public ICollection<User> Users { get; set; } = new List<User>();
}