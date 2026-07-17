using EduApoyos.Application.DTOs;
using EduApoyos.Domain.Enums;

namespace EduApoyos.Application.Interfaces;

public interface IIdentityService
{
    Task<TokenDto?> AuthenticateAsync(string email, string password);
    Task<(bool Success, Guid UserId, IEnumerable<string> Errors)> RegisterUserAsync(
        string email, 
        string password, 
        string nombreCompleto, 
        RolUsuario rol);
}
