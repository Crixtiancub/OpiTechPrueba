using EduApoyos.Application.Exceptions;
using EduApoyos.Application.Interfaces;
using EduApoyos.Domain.Enums;
using FluentValidation;
using MediatR;

namespace EduApoyos.Application.Features.Auth.Commands;

public record RegisterCommand(
    string NombreCompleto, 
    string Email, 
    string Password, 
    RolUsuario Rol) : IRequest<Guid>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.NombreCompleto)
            .NotEmpty().WithMessage("El nombre completo es requerido.")
            .MaximumLength(150).WithMessage("El nombre completo no puede superar los 150 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es requerido.")
            .EmailAddress().WithMessage("El formato del correo electrónico es inválido.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida.")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");

        RuleFor(x => x.Rol)
            .IsInEnum().WithMessage("El rol especificado es inválido.");
    }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Guid>
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var (success, userId, errors) = await _identityService.RegisterUserAsync(
            request.Email,
            request.Password,
            request.NombreCompleto,
            request.Rol
        );

        if (!success)
        {
            var errorMessage = string.Join(" ", errors);
            throw new BadRequestException(errorMessage);
        }

        return userId;
    }
}
