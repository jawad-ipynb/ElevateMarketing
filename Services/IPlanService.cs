using ElevateMarketing.API.DTOs;

namespace ElevateMarketing.API.Services;

public interface IPlanService
{
    Task<List<PlanDto>> GetAllPlansAsync();
    Task<PlanDto?> GetPlanByIdAsync(string planId);
    Task<List<PurchaseHistoryDto>> GetPurchaseHistoryAsync(int userId);
    Task<PurchaseResponse> PurchasePlanAsync(int userId, PurchasePlanRequest request);
    Task<PlanDto?> GetUserPlanAsync(int userId);
}