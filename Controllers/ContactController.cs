using ElevateMarketing.API.DTOs;
using ElevateMarketing.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ElevateMarketing.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IContactService _contactService;

    public ContactController(IContactService contactService)
    {
        _contactService = contactService;
    }

    /// <summary>
    /// Submit a contact form message
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ContactResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Submit([FromBody] ContactRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    k => k.Key,
                    v => v.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );
            return BadRequest(new { error = "Validation failed.", details = errors });
        }

        var result = await _contactService.SubmitMessageAsync(request);
        return Ok(result);
    }
}