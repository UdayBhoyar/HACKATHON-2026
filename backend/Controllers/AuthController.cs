using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using backend.Data;
using backend.Models;
using backend.DTOs;

namespace backend.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly BankingDbContext _context;
    private const string SecretKey = "SuperSecretKey12345!SuperSecretKey12345!";

    public AuthController(BankingDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.CustomerId) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Customer ID and Password are required." });
        }

        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.CustomerId == request.CustomerId);

        if (customer == null)
        {
            return Unauthorized(new { message = "Invalid Customer ID or Password." });
        }

        // Validate password
        var hashedInput = HashPassword(request.Password);

        if (customer.Password != hashedInput)
        {
            return Unauthorized(new { message = "Invalid Customer ID or Password." });
        }

        var token = GenerateJwtToken(customer);

        return Ok(new LoginResponse
        {
            Token = token,
            CustomerName = customer.CustomerName,
            AccountNumber = customer.AccountNumber,
            Balance = customer.Balance
        });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // Token invalidation is handled client-side (deleting from localStorage).
        // Return 200 OK as requested.
        return Ok(new { message = "Logged out successfully" });
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLower();
    }

    private string GenerateJwtToken(Customer customer)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(SecretKey);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, customer.Id.ToString()),
                new Claim(ClaimTypes.Name, customer.CustomerName),
                new Claim("CustomerId", customer.CustomerId)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            Issuer = "ApexTrustBank",
            Audience = "ApexTrustBankClients",
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
