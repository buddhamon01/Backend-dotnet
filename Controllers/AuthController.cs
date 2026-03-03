using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using System.Text;
using UserApi.Data;
using UserApi.Models;
using Microsoft.AspNetCore.Authorization;


[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly AppDbContext _context;

    public AuthController(IConfiguration config, AppDbContext context)
    {
        _config = config;
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.UserAccounts
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.username == request.username);

        if (user == null)
            return Unauthorized("Invalid username or password");

        bool isPasswordValid =
            BCrypt.Net.BCrypt.Verify(request.password, user.password);

        if (!isPasswordValid)
            return Unauthorized("Invalid username or password");

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.username),
            new Claim(ClaimTypes.Role, user.Role.name)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"])
        );

        var creds = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token),
            role = user.Role.name
        });
    }

    [Authorize(Roles = "ADMIN")]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var existingUser = await _context.UserAccounts
            .FirstOrDefaultAsync(u => u.username == request.Username);

        if (existingUser != null)
            return BadRequest("Username already exists");

        var hashedPassword =
            BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new UserAccount
        {
            username = request.Username,
            password = hashedPassword,
            role_id = request.RoleId,
            display_name = request.DisplayName,
            created_at = DateTime.UtcNow
        };

        _context.UserAccounts.Add(user);
        await _context.SaveChangesAsync();

        return Ok("User created");
    }
    
}