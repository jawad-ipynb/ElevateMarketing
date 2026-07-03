using ElevateMarketing.API.DTOs;

namespace ElevateMarketing.API.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<UserDto?> GetCurrentUserAsync(int userId);
}