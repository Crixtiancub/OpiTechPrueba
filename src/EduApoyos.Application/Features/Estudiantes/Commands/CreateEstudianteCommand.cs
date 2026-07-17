using EduApoyos.Application.DTOs;
using EduApoyos.Application.Exceptions;
using EduApoyos.Application.Interfaces;
using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EduApoyos.Application.Features.Estudiantes.Commands;

public record CreateEstudianteCommand(
    string NombreCompleto,
    string Email,
    string Password,
    string NumeroDocumento,
    TipoDocumento TipoDocumento,
    string ProgramaAcademico,
    int Semestre) : IRequest<EstudianteDto>;

public class CreateEstudianteCommandValidator : AbstractValidator<CreateEstudianteCommand>
{
    public CreateEstudianteCommandValidator()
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

        RuleFor(x => x.NumeroDocumento)
            .NotEmpty().WithMessage("El número de documento es requerido.")
            .MaximumLength(20).WithMessage("El número de documento no puede superar los 20 caracteres.");

        RuleFor(x => x.TipoDocumento)
            .IsInEnum().WithMessage("El tipo de documento es inválido.");

        RuleFor(x => x.ProgramaAcademico)
            .NotEmpty().WithMessage("El programa académico es requerido.")
            .MaximumLength(100).WithMessage("El programa académico no puede superar los 100 caracteres.");

        RuleFor(x => x.Semestre)
            .InclusiveBetween(1, 16).WithMessage("El semestre debe estar entre 1 y 16.");
    }
}

public class CreateEstudianteCommandHandler : IRequestHandler<CreateEstudianteCommand, EstudianteDto>
{
    private readonly IIdentityService _identityService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEstudianteCommandHandler(IIdentityService identityService, IUnitOfWork unitOfWork)
    {
        _identityService = identityService;
        _unitOfWork = unitOfWork;
    }

    public async Task<EstudianteDto> Handle(CreateEstudianteCommand request, CancellationToken cancellationToken)
    {
        // 1. Validar duplicidad de documento en base de datos
        var existingStudent = await _unitOfWork.Estudiantes.FindAsync(e => e.NumeroDocumento == request.NumeroDocumento);
        if (existingStudent.Any())
        {
            throw new BadRequestException($"Ya existe un estudiante registrado con el documento {request.NumeroDocumento}.");
        }

        // 2. Registrar el usuario bajo el rol de Estudiante
        var (success, userId, errors) = await _identityService.RegisterUserAsync(
            request.Email,
            request.Password,
            request.NombreCompleto,
            RolUsuario.Estudiante
        );

        if (!success)
        {
            var errorMessage = string.Join(" ", errors);
            throw new BadRequestException(errorMessage);
        }

        // 3. Crear el perfil de Estudiante
        var estudiante = new Estudiante
        {
            Id = Guid.NewGuid(),
            UsuarioId = userId,
            NumeroDocumento = request.NumeroDocumento,
            TipoDocumento = request.TipoDocumento,
            ProgramaAcademico = request.ProgramaAcademico,
            Semestre = request.Semestre
        };

        await _unitOfWork.Estudiantes.AddAsync(estudiante);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new EstudianteDto
        {
            Id = estudiante.Id,
            UsuarioId = estudiante.UsuarioId,
            NombreCompleto = request.NombreCompleto,
            Email = request.Email,
            NumeroDocumento = estudiante.NumeroDocumento,
            TipoDocumento = estudiante.TipoDocumento.ToString(),
            ProgramaAcademico = estudiante.ProgramaAcademico,
            Semestre = estudiante.Semestre
        };
    }
}
