using ElevateMarketing.API.Data;
using ElevateMarketing.API.DTOs;
using ElevateMarketing.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ElevateMarketing.API.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(AppDbContext db, JwtService jwtService, ILogger<AuthService> logger)
    {
        _db = db;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // ── Duplicate email check ────────────────────────
        if (await _db.Users.AnyAsync(u => u.Email == request.Email.ToLower()))
        {
            _logger.LogWarning("Registration attempt with duplicate email: {Email}", request.Email);
            throw new InvalidOperationException("An account with this email already exists.");
        }

        // ── Duplicate name check (same first+last combo) ─
        var nameExists = await _db.Users.AnyAsync(u =>
            u.FirstName.ToLower() == request.FirstName.Trim().ToLower() &&
            u.LastName.ToLower() == request.LastName.Trim().ToLower());
        if (nameExists)
        {
            _logger.LogWarning("Registration attempt with duplicate name: {Name}", request.FirstName + " " + request.LastName);
            throw new InvalidOperationException("An account with this name already exists. Please use a different name.");
        }

        // ── Create user ────────────────────────────────
        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.ToLower().Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Company = request.Company?.Trim(),
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        _logger.LogInformation("New user registered: {Email}", user.Email);

        var token = _jwtService.GenerateToken(user);
        return new AuthResponse
        {
            Token = token,
            TokenType = "Bearer",
            ExpiresIn = 1440,
            User = MapToDto(user)
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users
            .Include(u => u.Plan)
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLower());

        if (user == null)
        {
            _logger.LogWarning("Login failed: email not found ({Email})", request.Email);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Login failed: wrong password for {Email}", request.Email);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("User logged in: {Email}", user.Email);

        var token = _jwtService.GenerateToken(user);
        return new AuthResponse
        {
            Token = token,
            TokenType = "Bearer",
            ExpiresIn = 1440,
            User = MapToDto(user)
        };
    }

    public async Task<UserDto?> GetCurrentUserAsync(int userId)
    {
        var user = await _db.Users
            .Include(u => u.Plan)
            .FirstOrDefaultAsync(u => u.Id == userId);
        return user == null ? null : MapToDto(user);
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Company = user.Company,
            Role = user.Role,
            PlanId = user.PlanId,
            ProfilePictureUrl = user.ProfilePictureUrl,
            CreatedAt = user.CreatedAt
        };
    }
}