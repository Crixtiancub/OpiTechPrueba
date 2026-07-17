using EduApoyos.Application.DTOs;
using EduApoyos.Application.Exceptions;
using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EduApoyos.Application.Features.Solicitudes.Commands;

public record UpdateSolicitudEstadoCommand(
    Guid Id,
    EstadoSolicitud NuevoEstado,
    Guid AsesorUsuarioId,
    string Observacion) : IRequest<SolicitudApoyoDto>;

public class UpdateSolicitudEstadoCommandValidator : AbstractValidator<UpdateSolicitudEstadoCommand>
{
    public UpdateSolicitudEstadoCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("El ID de la solicitud es requerido.");
        RuleFor(x => x.NuevoEstado).IsInEnum().WithMessage("El nuevo estado especificado es inválido.");
        RuleFor(x => x.AsesorUsuarioId).NotEmpty().WithMessage("El ID del asesor es requerido.");
        RuleFor(x => x.Observacion)
            .NotEmpty().WithMessage("La observación de cambio de estado es requerida.")
            .MaximumLength(300).WithMessage("La observación no puede superar los 300 caracteres.");
    }
}

public class UpdateSolicitudEstadoCommandHandler : IRequestHandler<UpdateSolicitudEstadoCommand, SolicitudApoyoDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSolicitudEstadoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SolicitudApoyoDto> Handle(UpdateSolicitudEstadoCommand request, CancellationToken cancellationToken)
    {
        // 1. Obtener la solicitud
        var solicitud = await _unitOfWork.Solicitudes.GetByIdAsync(request.Id);
        if (solicitud == null)
        {
            throw new NotFoundException("SolicitudApoyo", request.Id);
        }

        // 2. Validar que el usuario que realiza el cambio sea un Asesor
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(request.AsesorUsuarioId);
        if (usuario == null || usuario.Rol != RolUsuario.Asesor)
        {
            throw new BadRequestException("Solo los usuarios con el rol de Asesor pueden cambiar el estado de una solicitud.");
        }

        // 3. Validar transiciones de estado del flujo de negocio
        // Flujo: Pendiente -> En revisión -> Aprobada / Rechazada
        var estadoAnterior = solicitud.Estado;

        if (estadoAnterior == request.NuevoEstado)
        {
            throw new BadRequestException($"La solicitud ya se encuentra en el estado {request.NuevoEstado}.");
        }

        if (estadoAnterior == EstadoSolicitud.Aprobada || estadoAnterior == EstadoSolicitud.Rechazada)
        {
            throw new BadRequestException("La solicitud ya se encuentra en un estado terminal (Aprobada o Rechazada) y no puede ser modificada.");
        }

        if (estadoAnterior == EstadoSolicitud.Pendiente && request.NuevoEstado != EstadoSolicitud.EnRevision)
        {
            throw new BadRequestException("Las solicitudes en estado 'Pendiente' primero deben pasar a 'En revisión' antes de ser Aprobadas o Rechazadas.");
        }

        if (estadoAnterior == EstadoSolicitud.EnRevision && 
            request.NuevoEstado != EstadoSolicitud.Aprobada && 
            request.NuevoEstado != EstadoSolicitud.Rechazada)
        {
            throw new BadRequestException("Las solicitudes 'En revisión' solo pueden ser cambiadas a 'Aprobada' o 'Rechazada'.");
        }

        // 4. Actualizar estado y asignar/actualizar Asesor
        solicitud.Estado = request.NuevoEstado;
        solicitud.FechaActualizacion = DateTime.UtcNow;
        solicitud.AsesorId = request.AsesorUsuarioId;

        // 5. Registrar Historial de Estado
        var historial = new HistorialEstado
        {
            Id = Guid.NewGuid(),
            SolicitudId = solicitud.Id,
            EstadoAnterior = estadoAnterior,
            EstadoNuevo = request.NuevoEstado,
            FechaCambio = DateTime.UtcNow,
            UsuarioId = request.AsesorUsuarioId,
            Observacion = request.Observacion
        };

        _unitOfWork.Solicitudes.Update(solicitud);
        await _unitOfWork.HistorialEstados.AddAsync(historial);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Volver a obtener la solicitud para retornar el DTO completo con datos relacionales
        var updatedSolicitud = await _unitOfWork.Solicitudes.GetDetailWithHistorialAsync(solicitud.Id);
        if (updatedSolicitud == null)
        {
            throw new BadRequestException("Error al recuperar la solicitud actualizada.");
        }

        return new SolicitudApoyoDto
        {
            Id = updatedSolicitud.Id,
            EstudianteId = updatedSolicitud.EstudianteId,
            EstudianteNombre = updatedSolicitud.Estudiante?.Usuario?.NombreCompleto ?? string.Empty,
            EstudianteDocumento = updatedSolicitud.Estudiante?.NumeroDocumento ?? string.Empty,
            TipoApoyo = updatedSolicitud.TipoApoyo.ToString(),
            MontoSolicitado = updatedSolicitud.MontoSolicitado,
            Descripcion = updatedSolicitud.Descripcion,
            Estado = updatedSolicitud.Estado.ToString(),
            FechaSolicitud = updatedSolicitud.FechaSolicitud,
            FechaActualizacion = updatedSolicitud.FechaActualizacion,
            AsesorId = updatedSolicitud.AsesorId,
            AsesorNombre = updatedSolicitud.Asesor?.NombreCompleto
        };
    }
}
