using ElevateMarketing.API.Data;
using ElevateMarketing.API.DTOs;
using ElevateMarketing.API.Models;
using System.Text.RegularExpressions;

namespace ElevateMarketing.API.Services;

public class ContactService : IContactService
{
    private readonly AppDbContext _db;
    private readonly ILogger<ContactService> _logger;

    public ContactService(AppDbContext db, ILogger<ContactService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<ContactResponse> SubmitMessageAsync(ContactRequest request)
    {
        // XSS Protection: strip HTML tags
        var safeMessage = StripHtml(request.Message);
        var safeName = StripHtml(request.FullName);

        var message = new ContactMessage
        {
            FullName = safeName,
            Email = request.Email.ToLower().Trim(),
            Subject = request.Subject.Trim(),
            Message = safeMessage,
            SentAt = DateTime.UtcNow
        };

        _db.ContactMessages.Add(message);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Contact message from {Email}: {Subject}", message.Email, message.Subject);

        return new ContactResponse
        {
            Success = true,
            Message = "Message sent successfully! We'll get back to you within 24 hours."
        };
    }

    private static string StripHtml(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return Regex.Replace(input, "<.*?>", string.Empty, RegexOptions.Compiled);
    }
}