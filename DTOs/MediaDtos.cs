namespace ElevateMarketing.API.DTOs;

public class MediaFileDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public string? FileExtension { get; set; }
    public long FileSizeBytes { get; set; }
    public string? CampaignId { get; set; }
    public DateTime UploadedAt { get; set; }
}

public class MediaUploadResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<MediaFileDto> UploadedFiles { get; set; } = new();
}

public class AttachToCampaignRequest
{
    public List<int> MediaFileIds { get; set; } = new();
    public string CampaignId { get; set; } = string.Empty;
}