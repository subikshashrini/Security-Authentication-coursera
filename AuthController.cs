using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using SafeVault.Services;
using SafeVault.Data;

namespace SafeVault.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;
    private readonly IRefreshTokenStore _refreshTokens;

    public AuthController(UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IPasswordHasher hasher,
        IJwtTokenService jwt,
        IRefreshTokenStore refreshTokens)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _hasher = hasher;
        _jwt = jwt;
        _refreshTokens = refreshTokens;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Username & password required");

        var user = await _userManager.FindByNameAsync(req.Username);
        if (user != null) return Conflict("User exists");

        var role = string.IsNullOrWhiteSpace(req.Role) ? "user" : req.Role.Trim().ToLowerInvariant();
        if (!await _roleManager.RoleExistsAsync(role))
        {
            var roleResult = await _roleManager.CreateAsync(new IdentityRole(role));
            if (!roleResult.Succeeded) return StatusCode(500, "Failed to create role");
        }

        user = new ApplicationUser { UserName = req.Username };
        var create = await _userManager.CreateAsync(user, req.Password);
        if (!create.Succeeded) return BadRequest(create.Errors);
        var addRole = await _userManager.AddToRoleAsync(user, role);
        if (!addRole.Succeeded) return StatusCode(500, addRole.Errors);
        return Created("api/auth/register", new { user.Id, user.UserName, role });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var user = await _userManager.FindByNameAsync(req.Username);
        if (user == null) return Unauthorized();
        if (!await _userManager.CheckPasswordAsync(user, req.Password)) return Unauthorized();
        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault() ?? "user";
        var token = _jwt.CreateToken(int.Parse(user.Id.GetHashCode().ToString("X"), System.Globalization.NumberStyles.HexNumber), req.Username, primaryRole);
        var refresh = _refreshTokens.Create(user.GetHashCode(), TimeSpan.FromHours(12));
        return Ok(new { token, role = primaryRole, refreshToken = refresh.Token });
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public IActionResult Refresh([FromBody] RefreshRequest req)
    {
        var existing = _refreshTokens.Get(req.RefreshToken);
        if (existing is null || !existing.IsActive) return Unauthorized();
        var newToken = _jwt.CreateToken(existing.UserId, "user" + existing.UserId, "user");
        return Ok(new { token = newToken });
    }

    [Authorize(Roles = "admin")]
    [HttpGet("admin/panel")]
    public IActionResult AdminPanel() => Ok(new { message = "Admin access granted" });

    [Authorize(Policy = "UserOrAdmin")]
    [HttpGet("profile")]
    public IActionResult Profile() => Ok(new { user = User.Identity?.Name });
}

public record RegisterRequest(string Username, string Password, string? Role);
public record LoginRequest(string Username, string Password);
public record RefreshRequest(string RefreshToken);
