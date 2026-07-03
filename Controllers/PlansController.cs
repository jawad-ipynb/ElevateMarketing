using ElevateMarketing.API.DTOs;
using ElevateMarketing.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ElevateMarketing.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlansController : ControllerBase
{
    private readonly IPlanService _planService;
    private readonly ILogger<PlansController> _logger;

    public PlansController(IPlanService planService, ILogger<PlansController> logger)
    {
        _planService = planService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PlanDto>), 200)]
    public async Task<IActionResult> GetAllPlans()
    {
        var plans = await _planService.GetAllPlansAsync();
        return Ok(plans);
    }

    [HttpGet("{planId}")]
    [ProducesResponseType(typeof(PlanDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetPlan(string planId)
    {
        var plan = await _planService.GetPlanByIdAsync(planId);
        if (plan == null) return NotFound(new { error = "Plan not found." });
        return Ok(plan);
    }

    [Authorize]
    [HttpGet("my-plan")]
    [ProducesResponseType(typeof(PlanDto), 200)]
    public async Task<IActionResult> GetMyPlan()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();
        var plan = await _planService.GetUserPlanAsync(userId.Value);
        if (plan == null) return Ok(new { message = "No active plan." });
        return Ok(plan);
    }

    [Authorize]
    [HttpPost("purchase")]
    [ProducesResponseType(typeof(PurchaseResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> PurchasePlan([FromBody] PurchasePlanRequest request)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        _logger.LogInformation("Plan purchase attempt: User={UserId}, Plan={PlanId}", userId, request.PlanId);

        var result = await _planService.PurchasePlanAsync(userId.Value, request);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    /// <summary>
    /// Get purchase history for the current user
    /// </summary>
    [Authorize]
    [HttpGet("history")]
    [ProducesResponseType(typeof(List<PurchaseHistoryDto>), 200)]
    public async Task<IActionResult> GetPurchaseHistory()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var transactions = await _planService.GetPurchaseHistoryAsync(userId.Value);
        return Ok(transactions);
    }

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out int id) ? id : null;
    }
}