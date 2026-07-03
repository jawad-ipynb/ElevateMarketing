using System.ComponentModel.DataAnnotations;

namespace ElevateMarketing.API.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(150), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Company { get; set; }
    [MaxLength(500)]
    public string? ProfilePictureUrl { get; set; }

    public string Role { get; set; } = "User"; // "User" or "Admin"

    public string? PlanId { get; set; } // "bronze", "silver", "gold", or null

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set; }

    // Navigation properties
    public SubscriptionPlan? Plan { get; set; }
    public ICollection<MediaFile> MediaFiles { get; set; } = new List<MediaFile>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}