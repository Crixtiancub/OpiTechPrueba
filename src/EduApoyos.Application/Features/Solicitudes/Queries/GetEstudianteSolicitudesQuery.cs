using EduApoyos.Application.DTOs;
using EduApoyos.Application.Exceptions;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EduApoyos.Application.Features.Solicitudes.Queries;

public record GetEstudianteSolicitudesQuery(Guid StudentUsuarioId, Guid UserRequestingId) : IRequest<IEnumerable<SolicitudApoyoDto>>;

public class GetEstudianteSolicitudesQueryValidator : AbstractValidator<GetEstudianteSolicitudesQuery>
{
    public GetEstudianteSolicitudesQueryValidator()
    {
        RuleFor(x => x.StudentUsuarioId).NotEmpty().WithMessage("El ID del estudiante consultado es requerido.");
        RuleFor(x => x.UserRequestingId).NotEmpty().WithMessage("El ID del usuario solicitante es requerido.");
    }
}

public class GetEstudianteSolicitudesQueryHandler : IRequestHandler<GetEstudianteSolicitudesQuery, IEnumerable<SolicitudApoyoDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEstudianteSolicitudesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<SolicitudApoyoDto>> Handle(GetEstudianteSolicitudesQuery request, CancellationToken cancellationToken)
    {
        // 1. Obtener el usuario solicitante
        var userRequesting = await _unitOfWork.Usuarios.GetByIdAsync(request.UserRequestingId);
        if (userRequesting == null)
        {
            throw new NotFoundException("Usuario", request.UserRequestingId);
        }

        // 2. Validación por recurso para estudiantes
        if (userRequesting.Rol == RolUsuario.Estudiante)
        {
            if (request.StudentUsuarioId != request.UserRequestingId)
            {
                throw new ForbiddenException("No tiene permisos para ver las solicitudes de otro estudiante.");
            }
        }

        // 3. Obtener el perfil de estudiante objetivo
        var estudiante = await _unitOfWork.Estudiantes.GetByUsuarioIdAsync(request.StudentUsuarioId);
        if (estudiante == null)
        {
            // Si el usuario existe pero no tiene perfil de estudiante asignado, retornamos lista vacía o lanzamos excepción
            // Retornaremos una lista vacía ya que técnicamente no tiene solicitudes creadas
            return Enumerable.Empty<SolicitudApoyoDto>();
        }

        // 4. Obtener solicitudes
        var solicitudes = await _unitOfWork.Solicitudes.GetByEstudianteIdAsync(estudiante.Id);

        return solicitudes.Select(s => new SolicitudApoyoDto
        {
            Id = s.Id,
            EstudianteId = s.EstudianteId,
            EstudianteNombre = s.Estudiante?.Usuario?.NombreCompleto ?? string.Empty,
            EstudianteDocumento = s.Estudiante?.NumeroDocumento ?? string.Empty,
            TipoApoyo = s.TipoApoyo.ToString(),
            MontoSolicitado = s.MontoSolicitado,
            Descripcion = s.Descripcion,
            Estado = s.Estado.ToString(),
            FechaSolicitud = s.FechaSolicitud,
            FechaActualizacion = s.FechaActualizacion,
            AsesorId = s.AsesorId,
            AsesorNombre = s.Asesor?.NombreCompleto
        }).ToList();
    }
}
