using EduApoyos.Application.Exceptions;
using EduApoyos.Application.Interfaces;
using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EduApoyos.Application.Features.Auth.Commands;

public record RegisterCommand(
    string NombreCompleto,
    string Email,
    string Password,
    RolUsuario Rol,
    string? NumeroDocumento = null,
    TipoDocumento? TipoDocumento = null,
    string? ProgramaAcademico = null,
    int? Semestre = null) : IRequest<Guid>;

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

        When(x => x.Rol == RolUsuario.Estudiante, () =>
        {
            RuleFor(x => x.NumeroDocumento)
                .NotEmpty().WithMessage("El número de documento es requerido para estudiantes.")
                .MaximumLength(20).WithMessage("El número de documento no puede superar los 20 caracteres.");

            RuleFor(x => x.TipoDocumento)
                .NotNull().WithMessage("El tipo de documento es requerido para estudiantes.")
                .IsInEnum().WithMessage("El tipo de documento especificado es inválido.");

            RuleFor(x => x.ProgramaAcademico)
                .NotEmpty().WithMessage("El programa académico es requerido para estudiantes.")
                .MaximumLength(100).WithMessage("El programa académico no puede superar los 100 caracteres.");

            RuleFor(x => x.Semestre)
                .NotNull().WithMessage("El semestre es requerido para estudiantes.")
                .InclusiveBetween(1, 16).WithMessage("El semestre debe estar entre 1 y 16.");
        });
    }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Guid>
{
    private readonly IIdentityService _identityService;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCommandHandler(IIdentityService identityService, IUnitOfWork unitOfWork)
    {
        _identityService = identityService;
        _unitOfWork = unitOfWork;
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

        if (request.Rol == RolUsuario.Estudiante)
        {
            var estudiante = new Estudiante
            {
                Id = Guid.NewGuid(),
                UsuarioId = userId,
                NumeroDocumento = request.NumeroDocumento!,
                TipoDocumento = request.TipoDocumento!.Value,
                ProgramaAcademico = request.ProgramaAcademico!,
                Semestre = request.Semestre!.Value
            };

            await _unitOfWork.Estudiantes.AddAsync(estudiante);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return userId;
    }
}
