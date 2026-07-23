using EduApoyos.Application.DTOs;
using EduApoyos.Application.Interfaces;
using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EduApoyos.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<IdentityService> _logger;

    public IdentityService(
        IUnitOfWork unitOfWork, 
        IPasswordHasher<Usuario> passwordHasher, 
        IConfiguration configuration,
        ILogger<IdentityService> logger)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<TokenDto?> AuthenticateAsync(string email, string password)
    {
        var normalizedEmail = email?.Trim().ToLowerInvariant() ?? string.Empty;
        _logger.LogInformation("Authenticating user with email: {Email}", normalizedEmail);

        var user = await _unitOfWork.Usuarios.GetByEmailAsync(normalizedEmail);
        if (user == null)
        {
            _logger.LogWarning("No user found for email: {Email}", normalizedEmail);
            var allUsers = await _unitOfWork.Usuarios.GetAllAsync();
            _logger.LogWarning("Usuarios registrados: {Users}", string.Join(", ", allUsers.Select(u => u.Email)));
            return null;
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        _logger.LogInformation("Password verification result for {Email}: {Result}", normalizedEmail, verificationResult);

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Invalid password for email: {Email}", normalizedEmail);
            return null;
        }

        // Si es estudiante, resolvemos su ID de estudiante para añadirlo al token
        Guid? estudianteId = null;
        if (user.Rol == RolUsuario.Estudiante)
        {
            var estudiante = await _unitOfWork.Estudiantes.GetByUsuarioIdAsync(user.Id);
            estudianteId = estudiante?.Id;
        }

        var (tokenString, expiration) = GenerateJwtToken(user, estudianteId);

        return new TokenDto
        {
            Token = tokenString,
            Expiration = expiration,
            UsuarioId = user.Id,
            NombreCompleto = user.NombreCompleto,
            Email = user.Email,
            Rol = user.Rol.ToString(),
            EstudianteId = estudianteId
        };
    }

    public async Task<(bool Success, Guid UserId, IEnumerable<string> Errors)> RegisterUserAsync(
        string email, 
        string password, 
        string nombreCompleto, 
        RolUsuario rol)
    {
        var normalizedEmail = email?.Trim().ToLowerInvariant() ?? string.Empty;
        var existingUser = await _unitOfWork.Usuarios.GetByEmailAsync(normalizedEmail);
        if (existingUser != null)
        {
            return (false, Guid.Empty, new[] { "El correo electrónico ya está registrado." });
        }

        var user = new Usuario
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            NombreCompleto = nombreCompleto,
            Rol = rol,
            FechaRegistro = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, password);

        await _unitOfWork.Usuarios.AddAsync(user);
        
        // Si no estamos en un flujo transaccional externo (ej. CreateEstudianteCommand donde se guarda al final),
        // guardamos cambios aquí. Pero para ser seguros, guardamos solo si no es estudiante (los estudiantes se guardan en UoW).
        // Sin embargo, para evitar problemas con SaveChanges duplicados en el handler de Estudiante,
        // podemos simplemente guardar aquí si el rol es Asesor. Para Estudiante, el CreateEstudianteCommandHandler
        // se encarga de guardar tanto el Usuario como el Estudiante en una sola transacción llamando a SaveChangesAsync().
        if (rol == RolUsuario.Asesor)
        {
            await _unitOfWork.SaveChangesAsync();
        }
        else
        {
            // Para estudiantes, agregamos el usuario al seguimiento del contexto para que se guarde junto con el estudiante
            // Nota: En EF Core al hacer await _unitOfWork.Usuarios.AddAsync(user), ya queda marcado para inserción.
        }

        return (true, user.Id, Enumerable.Empty<string>());
    }

    private (string Token, DateTime Expiration) GenerateJwtToken(Usuario user, Guid? estudianteId)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var secretKey = jwtSettings.GetValue<string>("Secret") ?? "EduApoyosSuperSecretSecurityKey1234567890!";
        var issuer = jwtSettings.GetValue<string>("Issuer") ?? "EduApoyosAPI";
        var audience = jwtSettings.GetValue<string>("Audience") ?? "EduApoyosClient";
        var expirationMinutes = jwtSettings.GetValue<int>("ExpirationInMinutes", 120);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiration = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.NombreCompleto),
            new Claim(ClaimTypes.Role, user.Rol.ToString())
        };

        if (estudianteId.HasValue)
        {
            claims.Add(new Claim("estudianteId", estudianteId.Value.ToString()));
        }

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiration,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expiration);
    }
}
