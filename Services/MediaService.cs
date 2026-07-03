using ElevateMarketing.API.Data;
using ElevateMarketing.API.DTOs;
using ElevateMarketing.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ElevateMarketing.API.Services;

public class MediaService : IMediaService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly ILogger<MediaService> _logger;
    private readonly string[] _allowedImageTypes;
    private readonly string[] _allowedVideoTypes;
    private readonly long _maxFileSizeBytes;
    private readonly string _uploadFolder;

    public MediaService(AppDbContext db, IConfiguration config, ILogger<MediaService> logger)
    {
        _db = db;
        _config = config;
        _logger = logger;

        _allowedImageTypes = (_config["FileUpload:AllowedImageTypes"] ?? ".jpg,.jpeg,.png,.gif,.webp")
            .Split(',', StringSplitOptions.RemoveEmptyEntries);
        _allowedVideoTypes = (_config["FileUpload:AllowedVideoTypes"] ?? ".mp4,.webm")
            .Split(',', StringSplitOptions.RemoveEmptyEntries);
        _maxFileSizeBytes = long.Parse(_config["FileUpload:MaxFileSizeMB"] ?? "50") * 1024 * 1024;
        _uploadFolder = _config["FileUpload:UploadFolder"] ?? "uploads";
    }

    public async Task<MediaUploadResponse> UploadFilesAsync(int userId, IFormFileCollection files)
    {
        var response = new MediaUploadResponse();
        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", _uploadFolder);

        // Ensure directory exists
        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        foreach (var file in files)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var isImage = _allowedImageTypes.Contains(extension);
            var isVideo = _allowedVideoTypes.Contains(extension);

            if (!isImage && !isVideo)
            {
                _logger.LogWarning("Rejected file {FileName}: unsupported type {Extension}", file.FileName, extension);
                continue;
            }

            if (file.Length > _maxFileSizeBytes)
            {
                _logger.LogWarning("Rejected file {FileName}: exceeds size limit", file.FileName);
                continue;
            }

            // Create unique filename to avoid conflicts
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadPath, uniqueFileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var mediaFile = new MediaFile
                {
                    FileName = file.FileName,
                    FilePath = $"/{_uploadFolder}/{uniqueFileName}",
                    FileType = isImage ? "image" : "video",
                    FileExtension = extension.TrimStart('.'),
                    FileSizeBytes = file.Length,
                    UserId = userId
                };

                _db.MediaFiles.Add(mediaFile);
                response.UploadedFiles.Add(new MediaFileDto
                {
                    Id = mediaFile.Id,
                    FileName = mediaFile.FileName,
                    FileUrl = mediaFile.FilePath,
                    FileType = mediaFile.FileType,
                    FileExtension = mediaFile.FileExtension,
                    FileSizeBytes = mediaFile.FileSizeBytes,
                    UploadedAt = mediaFile.UploadedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file {FileName}", file.FileName);
            }
        }

        await _db.SaveChangesAsync();

        response.Success = response.UploadedFiles.Count > 0;
        response.Message = response.Success
            ? $"{response.UploadedFiles.Count} file(s) uploaded successfully."
            : "No files were uploaded. Check file types and sizes.";

        return response;
    }

    public async Task<List<MediaFileDto>> GetUserFilesAsync(int userId, string? fileType = null)
    {
        var query = _db.MediaFiles
            .Where(m => m.UserId == userId);

        if (!string.IsNullOrEmpty(fileType) && (fileType == "image" || fileType == "video"))
        {
            query = query.Where(m => m.FileType == fileType);
        }

        return await query
            .OrderByDescending(m => m.UploadedAt)
            .Select(m => new MediaFileDto
            {
                Id = m.Id,
                FileName = m.FileName,
                FileUrl = m.FilePath,
                FileType = m.FileType,
                FileExtension = m.FileExtension,
                FileSizeBytes = m.FileSizeBytes,
                CampaignId = m.CampaignId,
                UploadedAt = m.UploadedAt
            })
            .ToListAsync();
    }

    public async Task<bool> DeleteFileAsync(int userId, int fileId)
    {
        var mediaFile = await _db.MediaFiles
            .FirstOrDefaultAsync(m => m.Id == fileId && m.UserId == userId);

        if (mediaFile == null) return false;

        // Delete physical file
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", mediaFile.FilePath.TrimStart('/'));
        if (File.Exists(fullPath))
        {
            try { File.Delete(fullPath); }
            catch (Exception ex) { _logger.LogWarning(ex, "Could not delete physical file"); }
        }

        _db.MediaFiles.Remove(mediaFile);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AttachToCampaignAsync(int userId, AttachToCampaignRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CampaignId))
            return false;

        var files = await _db.MediaFiles
            .Where(m => m.UserId == userId && request.MediaFileIds.Contains(m.Id))
            .ToListAsync();

        foreach (var file in files)
        {
            file.CampaignId = request.CampaignId;
        }

        await _db.SaveChangesAsync();
        return true;
    }
}