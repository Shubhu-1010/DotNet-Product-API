using Microsoft.AspNetCore.Mvc;
using CRNProductApi.Services;
using CRNProductApi.Data;
using CRNProductApi.Models;
using CRNProductApi.DTOs;
using System.Linq;

namespace CRNProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;
        private readonly AppDbContext _context;

        public AuthController(JwtService jwtService, AppDbContext context)
        {
            _jwtService = jwtService;
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login(string username, string password)
        {
            // Demo Login
            if (username == "admin" && password == "admin123")
            {
                var accessToken = _jwtService.GenerateToken(username);
                var refreshToken = _jwtService.GenerateRefreshToken();

                var token = new RefreshToken
                {
                    Username = username,
                    Token = refreshToken,
                    ExpiryDate = DateTime.UtcNow.AddDays(7),
                    IsRevoked = false
                };

                _context.RefreshTokens.Add(token);
                _context.SaveChanges();

                return Ok(new
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                });
            }

            return Unauthorized("Invalid username or password.");
        }

        [HttpPost("refresh")]
        public IActionResult RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var storedToken = _context.RefreshTokens
                .FirstOrDefault(x => x.Token == request.RefreshToken);

            if (storedToken == null)
                return Unauthorized("Invalid Refresh Token");

            if (storedToken.IsRevoked || storedToken.ExpiryDate < DateTime.UtcNow)
                return Unauthorized("Refresh Token Expired");

            var newAccessToken = _jwtService.GenerateToken(storedToken.Username);

            return Ok(new
            {
                AccessToken = newAccessToken
            });
        }
    }
}