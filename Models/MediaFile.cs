using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateMarketing.API.Models;

public class MediaFile
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string FileName { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string FileType { get; set; } = string.Empty; // "image" or "video"

    [MaxLength(20)]
    public string? FileExtension { get; set; }

    public long FileSizeBytes { get; set; }

    [MaxLength(500)]
    public string? CampaignId { get; set; } // optional link to campaign

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
}