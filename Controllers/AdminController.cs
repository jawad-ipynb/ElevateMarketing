using ElevateMarketing.API.Data;
using ElevateMarketing.API.DTOs;
using ElevateMarketing.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ElevateMarketing.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<AdminController> _logger;

    public AdminController(AppDbContext db, ILogger<AdminController> logger)
    {
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// Get all registered users (Admin only)
    /// </summary>
    [HttpGet("users")]
    [ProducesResponseType(typeof(List<UserDto>), 200)]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _db.Users
            .Include(u => u.Plan)
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Company = u.Company,
                Role = u.Role,
                PlanId = u.PlanId,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }

    /// <summary>
    /// Get all transactions (Admin only)
    /// </summary>
    [HttpGet("transactions")]
    public async Task<IActionResult> GetAllTransactions()
    {
        var transactions = await _db.Transactions
            .Include(t => t.User)
            .OrderByDescending(t => t.TransactionDate)
            .Select(t => new
            {
                t.Id,
                t.PlanId,
                t.Amount,
                t.Currency,
                t.BillingCycle,
                t.Status,
                t.CardLastFour,
                t.TransactionDate,
                UserName = t.User.FirstName + " " + t.User.LastName,
                UserEmail = t.User.Email
            })
            .ToListAsync();

        return Ok(transactions);
    }

    /// <summary>
    /// Get all contact messages (Admin only)
    /// </summary>
    [HttpGet("messages")]
    public async Task<IActionResult> GetAllMessages()
    {
        var messages = await _db.ContactMessages
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();

        return Ok(messages);
    }

    /// <summary>
    /// Mark a contact message as read (Admin only)
    /// </summary>
    [HttpPut("messages/{messageId}/read")]
    public async Task<IActionResult> MarkMessageRead(int messageId)
    {
        var message = await _db.ContactMessages.FindAsync(messageId);
        if (message == null) return NotFound(new { error = "Message not found." });

        message.IsRead = true;
        await _db.SaveChangesAsync();

        return Ok(new { message = "Message marked as read." });
    }

    /// <summary>
    /// Delete a user (Admin only)
    /// </summary>
    [HttpDelete("users/{userId}")]
    public async Task<IActionResult> DeleteUser(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { error = "User not found." });

        // Prevent deleting self
        var adminEmail = User.FindFirstValue(System.Security.Claims.ClaimTypes.Email);
        if (user.Email == adminEmail)
        {
            return BadRequest(new { error = "Cannot delete your own admin account." });
        }

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"User {user.Email} deleted successfully." });
    }

    /// <summary>
    /// Get dashboard statistics (Admin only)
    /// </summary>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var totalUsers = await _db.Users.CountAsync();
        var usersWithPlans = await _db.Users.CountAsync(u => u.PlanId != null);
        var totalTransactions = await _db.Transactions.CountAsync();
        var totalRevenue = await _db.Transactions
            .Where(t => t.Status == "Completed")
            .SumAsync(t => t.Amount);
        var unreadMessages = await _db.ContactMessages.CountAsync(m => !m.IsRead);
        var totalMediaFiles = await _db.MediaFiles.CountAsync();

        // Plan distribution
        var planDistribution = await _db.Users
            .Where(u => u.PlanId != null)
            .GroupBy(u => u.PlanId)
            .Select(g => new { PlanId = g.Key, Count = g.Count() })
            .ToListAsync();

        return Ok(new
        {
            TotalUsers = totalUsers,
            UsersWithPlans = usersWithPlans,
            TotalTransactions = totalTransactions,
            TotalRevenue = totalRevenue,
            UnreadMessages = unreadMessages,
            TotalMediaFiles = totalMediaFiles,
            PlanDistribution = planDistribution
        });
    }
}