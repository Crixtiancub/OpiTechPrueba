using EduApoyos.Application.DTOs;
using EduApoyos.Application.Exceptions;
using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EduApoyos.Application.Features.Solicitudes.Commands;

public record CreateSolicitudCommand(
    Guid CreatorUsuarioId,
    TipoApoyo TipoApoyo,
    decimal MontoSolicitado,
    string Descripcion,
    Guid? TargetEstudianteId = null) : IRequest<SolicitudApoyoDto>;

public class CreateSolicitudCommandValidator : AbstractValidator<CreateSolicitudCommand>
{
    public CreateSolicitudCommandValidator()
    {
        RuleFor(x => x.CreatorUsuarioId)
            .NotEmpty().WithMessage("El ID del creador es requerido.");

        RuleFor(x => x.TipoApoyo)
            .IsInEnum().WithMessage("El tipo de apoyo especificado es inválido.");

        RuleFor(x => x.MontoSolicitado)
            .GreaterThan(0).WithMessage("El monto solicitado debe ser mayor que cero.");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es requerida.")
            .MaximumLength(500).WithMessage("La descripción no puede superar los 500 caracteres.");
    }
}

public class CreateSolicitudCommandHandler : IRequestHandler<CreateSolicitudCommand, SolicitudApoyoDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateSolicitudCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SolicitudApoyoDto> Handle(CreateSolicitudCommand request, CancellationToken cancellationToken)
    {
        var creator = await _unitOfWork.Usuarios.GetByIdAsync(request.CreatorUsuarioId);
        if (creator == null)
        {
            throw new NotFoundException("Usuario creador", request.CreatorUsuarioId);
        }

        Guid estudianteId;

        if (creator.Rol == RolUsuario.Estudiante)
        {
            // Si es estudiante, resolvemos su ID de estudiante desde su ID de usuario
            var estudiante = await _unitOfWork.Estudiantes.GetByUsuarioIdAsync(creator.Id);
            if (estudiante == null)
            {
                throw new BadRequestException("El usuario autenticado es un estudiante pero no tiene un perfil de estudiante creado.");
            }
            estudianteId = estudiante.Id;
        }
        else // Asesor
        {
            // Si es asesor, el ID de estudiante objetivo es obligatorio
            if (!request.TargetEstudianteId.HasValue)
            {
                throw new BadRequestException("Como asesor, debe especificar el estudiante para el cual crea la solicitud.");
            }

            var estudiante = await _unitOfWork.Estudiantes.GetByIdAsync(request.TargetEstudianteId.Value);
            if (estudiante == null)
            {
                throw new NotFoundException("Estudiante", request.TargetEstudianteId.Value);
            }
            estudianteId = estudiante.Id;
        }

        var solicitud = new SolicitudApoyo
        {
            Id = Guid.NewGuid(),
            EstudianteId = estudianteId,
            TipoApoyo = request.TipoApoyo,
            MontoSolicitado = request.MontoSolicitado,
            Descripcion = request.Descripcion,
            Estado = EstadoSolicitud.Pendiente,
            FechaSolicitud = DateTime.UtcNow,
            FechaActualizacion = DateTime.UtcNow,
            AsesorId = creator.Rol == RolUsuario.Asesor ? creator.Id : null
        };

        // Creamos el historial de estado inicial
        var historial = new HistorialEstado
        {
            Id = Guid.NewGuid(),
            SolicitudId = solicitud.Id,
            EstadoAnterior = EstadoSolicitud.Pendiente,
            EstadoNuevo = EstadoSolicitud.Pendiente,
            FechaCambio = DateTime.UtcNow,
            UsuarioId = creator.Id,
            Observacion = "Solicitud creada inicialmente como Pendiente."
        };

        await _unitOfWork.Solicitudes.AddAsync(solicitud);
        await _unitOfWork.HistorialEstados.AddAsync(historial);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Volvemos a obtener los datos cargando relaciones para armar el DTO completo
        var savedSolicitud = await _unitOfWork.Solicitudes.GetDetailWithHistorialAsync(solicitud.Id);
        if (savedSolicitud == null)
        {
            throw new BadRequestException("Error al recuperar la solicitud creada.");
        }

        return new SolicitudApoyoDto
        {
            Id = savedSolicitud.Id,
            EstudianteId = savedSolicitud.EstudianteId,
            EstudianteNombre = savedSolicitud.Estudiante?.Usuario?.NombreCompleto ?? string.Empty,
            EstudianteDocumento = savedSolicitud.Estudiante?.NumeroDocumento ?? string.Empty,
            TipoApoyo = savedSolicitud.TipoApoyo.ToString(),
            MontoSolicitado = savedSolicitud.MontoSolicitado,
            Descripcion = savedSolicitud.Descripcion,
            Estado = savedSolicitud.Estado.ToString(),
            FechaSolicitud = savedSolicitud.FechaSolicitud,
            FechaActualizacion = savedSolicitud.FechaActualizacion,
            AsesorId = savedSolicitud.AsesorId,
            AsesorNombre = savedSolicitud.Asesor?.NombreCompleto
        };
    }
}
