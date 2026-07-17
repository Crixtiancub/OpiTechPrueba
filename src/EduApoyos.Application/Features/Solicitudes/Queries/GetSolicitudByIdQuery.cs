using EduApoyos.Application.DTOs;
using EduApoyos.Application.Exceptions;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EduApoyos.Application.Features.Solicitudes.Queries;

public record GetSolicitudByIdQuery(Guid Id, Guid UserRequestingId) : IRequest<SolicitudDetailDto>;

public class GetSolicitudByIdQueryValidator : AbstractValidator<GetSolicitudByIdQuery>
{
    public GetSolicitudByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("El ID de la solicitud es requerido.");
        RuleFor(x => x.UserRequestingId).NotEmpty().WithMessage("El ID del usuario solicitante es requerido.");
    }
}

public class GetSolicitudByIdQueryHandler : IRequestHandler<GetSolicitudByIdQuery, SolicitudDetailDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetSolicitudByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SolicitudDetailDto> Handle(GetSolicitudByIdQuery request, CancellationToken cancellationToken)
    {
        // 1. Obtener la solicitud con detalles y relaciones
        var solicitud = await _unitOfWork.Solicitudes.GetDetailWithHistorialAsync(request.Id);
        if (solicitud == null)
        {
            throw new NotFoundException("SolicitudApoyo", request.Id);
        }

        // 2. Obtener el usuario solicitante para validar permisos
        var user = await _unitOfWork.Usuarios.GetByIdAsync(request.UserRequestingId);
        if (user == null)
        {
            throw new NotFoundException("Usuario", request.UserRequestingId);
        }

        // 3. Validación por recurso para estudiantes
        if (user.Rol == RolUsuario.Estudiante)
        {
            var estudiante = await _unitOfWork.Estudiantes.GetByUsuarioIdAsync(user.Id);
            if (estudiante == null || solicitud.EstudianteId != estudiante.Id)
            {
                throw new ForbiddenException("No tiene permisos para ver esta solicitud porque pertenece a otro estudiante.");
            }
        }

        // 4. Mapear a DTO
        var solicitudDto = new SolicitudApoyoDto
        {
            Id = solicitud.Id,
            EstudianteId = solicitud.EstudianteId,
            EstudianteNombre = solicitud.Estudiante?.Usuario?.NombreCompleto ?? string.Empty,
            EstudianteDocumento = solicitud.Estudiante?.NumeroDocumento ?? string.Empty,
            TipoApoyo = solicitud.TipoApoyo.ToString(),
            MontoSolicitado = solicitud.MontoSolicitado,
            Descripcion = solicitud.Descripcion,
            Estado = solicitud.Estado.ToString(),
            FechaSolicitud = solicitud.FechaSolicitud,
            FechaActualizacion = solicitud.FechaActualizacion,
            AsesorId = solicitud.AsesorId,
            AsesorNombre = solicitud.Asesor?.NombreCompleto
        };

        var historialDtos = solicitud.HistorialEstados
            .OrderByDescending(h => h.FechaCambio)
            .Select(h => new HistorialEstadoDto
            {
                Id = h.Id,
                SolicitudId = h.SolicitudId,
                EstadoAnterior = h.EstadoAnterior.ToString(),
                EstadoNuevo = h.EstadoNuevo.ToString(),
                FechaCambio = h.FechaCambio,
                UsuarioId = h.UsuarioId,
                UsuarioNombre = h.Usuario?.NombreCompleto ?? string.Empty,
                Observacion = h.Observacion
            }).ToList();

        return new SolicitudDetailDto
        {
            Solicitud = solicitudDto,
            Historial = historialDtos
        };
    }
}
