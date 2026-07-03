using ElevateMarketing.API.DTOs;
using ElevateMarketing.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ElevateMarketing.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MediaController : ControllerBase
{
    private readonly IMediaService _mediaService;
    private readonly ILogger<MediaController> _logger;

    public MediaController(IMediaService mediaService, ILogger<MediaController> logger)
    {
        _mediaService = mediaService;
        _logger = logger;
    }

    /// <summary>
    /// Upload one or more media files (images/videos)
    /// </summary>
    [HttpPost("upload")]
    [ProducesResponseType(typeof(MediaUploadResponse), 200)]
    [ProducesResponseType(400)]
    [RequestSizeLimit(104857600)] // 100MB total request limit
    public async Task<IActionResult> UploadFiles(IFormFileCollection files)
    {
        if (files == null || files.Count == 0)
        {
            return BadRequest(new { error = "No files provided." });
        }

        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var result = await _mediaService.UploadFilesAsync(userId.Value, files);
        return Ok(result);
    }

    /// <summary>
    /// Get all media files for the current user, optionally filtered by type
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<MediaFileDto>), 200)]
    public async Task<IActionResult> GetMyFiles([FromQuery] string? fileType = null)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var files = await _mediaService.GetUserFilesAsync(userId.Value, fileType);
        return Ok(files);
    }

    /// <summary>
    /// Delete a specific media file
    /// </summary>
    [HttpDelete("{fileId}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteFile(int fileId)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var deleted = await _mediaService.DeleteFileAsync(userId.Value, fileId);
        if (!deleted) return NotFound(new { error = "File not found." });

        return Ok(new { message = "File deleted successfully." });
    }

    /// <summary>
    /// Attach one or more media files to a campaign
    /// </summary>
    [HttpPost("attach")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> AttachToCampaign([FromBody] AttachToCampaignRequest request)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        if (request.MediaFileIds == null || !request.MediaFileIds.Any())
        {
            return BadRequest(new { error = "No file IDs provided." });
        }

        var result = await _mediaService.AttachToCampaignAsync(userId.Value, request);
        if (!result) return BadRequest(new { error = "Failed to attach files." });

        return Ok(new { message = $"{request.MediaFileIds.Count} file(s) attached to campaign." });
    }

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out int id) ? id : null;
    }
}