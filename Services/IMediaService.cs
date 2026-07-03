using ElevateMarketing.API.DTOs;

namespace ElevateMarketing.API.Services;

public interface IMediaService
{
    Task<MediaUploadResponse> UploadFilesAsync(int userId, IFormFileCollection files);
    Task<List<MediaFileDto>> GetUserFilesAsync(int userId, string? fileType = null);
    Task<bool> DeleteFileAsync(int userId, int fileId);
    Task<bool> AttachToCampaignAsync(int userId, AttachToCampaignRequest request);
}