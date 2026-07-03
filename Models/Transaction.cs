using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateMarketing.API.Models;

public class Transaction
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string PlanId { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    [MaxLength(10)]
    public string Currency { get; set; } = "USD";

    [MaxLength(10)]
    public string BillingCycle { get; set; } = "monthly"; // "monthly" or "yearly"

    [MaxLength(20)]
    public string Status { get; set; } = "Completed"; // "Completed", "Failed", "Refunded"

    // Simulated card info (last 4 digits only)
    [MaxLength(4)]
    public string? CardLastFour { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
}