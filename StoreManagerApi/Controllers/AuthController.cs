using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StoreManagerApi.Data;
using StoreManagerApi.Models;

namespace StoreManagerApi.Controllers;

public record LoginRequest(string Email, string Senha);
public record RegisterRequest(string Email, string Senha);

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public AuthController(
        AppDbContext context,
        IConfiguration configuration,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _configuration = configuration;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        [FromHeader(Name = "X-Bootstrap-Key")] string? bootstrapKey)
    {
        var configuredKey = _configuration["LUKE_REGISTRATION_KEY"];
        if (string.IsNullOrWhiteSpace(configuredKey) ||
            string.IsNullOrEmpty(bootstrapKey) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(configuredKey),
                Encoding.UTF8.GetBytes(bootstrapKey)))
            return NotFound();

        if (await _context.Usuarios.AnyAsync())
            return Conflict("O cadastro inicial já foi concluído.");

        var email = request.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') ||
            string.IsNullOrWhiteSpace(request.Senha) || request.Senha.Length < 12)
            return BadRequest("Informe um email válido e uma senha com pelo menos 12 caracteres.");

        var usuario = new Usuario { Email = email };
        usuario.Senha = _passwordHasher.HashPassword(usuario, request.Senha);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return Ok("Usuário inicial criado com segurança.");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest login)
    {
        var email = login.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(login.Senha))
            return Unauthorized("Email ou senha inválidos.");

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email);

        if (usuario == null)
            return Unauthorized("Email ou senha inválidos.");

        var storedPassword = usuario.Senha;
        var isLegacyPlainText = !storedPassword.StartsWith("AQAAAA", StringComparison.Ordinal);
        var verification = isLegacyPlainText
            ? (storedPassword == login.Senha
                ? PasswordVerificationResult.SuccessRehashNeeded
                : PasswordVerificationResult.Failed)
            : _passwordHasher.VerifyHashedPassword(usuario, storedPassword, login.Senha);

        if (verification == PasswordVerificationResult.Failed)
            return Unauthorized("Email ou senha inválidos.");

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.Senha = _passwordHasher.HashPassword(usuario, login.Senha);
            await _context.SaveChangesAsync();
        }

        var jwtKey = _configuration["Jwt:Key"];
        var issuer = _configuration["Jwt:Issuer"];
        var audience = _configuration["Jwt:Audience"];
        if (string.IsNullOrWhiteSpace(jwtKey) || string.IsNullOrWhiteSpace(issuer) ||
            string.IsNullOrWhiteSpace(audience))
            return StatusCode(500, "A configuração de autenticação está incompleta.");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Email)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials);

        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), email = usuario.Email });
    }
}
