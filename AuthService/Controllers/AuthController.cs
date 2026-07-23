using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AuthService.Data;
using AuthService.DTOs;
using AuthService.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AuthService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthDbContext _context;
        private readonly IConfiguration _configuration; 

        public AuthController(AuthDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.userName) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.Role))
            {
                return BadRequest(new
                {
                    Message = "Username, password, and role are required."
                });
            }

            if (request.Role != "User" && request.Role != "Admin")
            {
                return BadRequest(new
                {
                    Message = "Invalid role. Please specify 'User' or 'Admin'."
                });
            }

            var usernameExists = await _context.Users.AnyAsync(user => user.UserName == request.userName);

            if (usernameExists)
            {
                return BadRequest(new
                {
                    Message = "Username already exists."
                });
            }


            var user = new User
            {
                UserName = request.userName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = request.Role
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Message = "User registered successfully.",
                UserId = user.Id,
                UserName = user.UserName,
                Role = user.Role
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.UserName) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    Message = "Username and password are required."
                });
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.UserName == request.UserName);

            if (user is null)
            {
                return Unauthorized(new
                {
                    Message = "Username or password is incorrect."
                });
            }

            var passwordIsCorrect = BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash);

            if (!passwordIsCorrect)
            {
                return Unauthorized(new
                {
                    Message = "Username or password is incorrect."
                });
            }

            var token = CreateToken(user);

            return Ok(new
            {
                Message = "Login successful.",
                Token = token,
                UserId = user.Id,
                UserName = user.UserName,
                Role = user.Role
            });
        }

        private string CreateToken(User user)
            {
            var claims = new List<Claim>
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        user.Id.ToString()),

                    new Claim(
                        ClaimTypes.Name,
                        user.UserName),

                    new Claim(
                        ClaimTypes.Role,
                        user.Role)
                };

            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "JWT Key bulunamadı.");

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    _configuration.GetValue<int>(
                        "Jwt:ExpireMinutes")),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}

