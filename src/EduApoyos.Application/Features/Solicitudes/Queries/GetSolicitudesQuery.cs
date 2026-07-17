using EduApoyos.Application.DTOs;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EduApoyos.Application.Features.Solicitudes.Queries;

public record GetSolicitudesQuery(
    int PageNumber = 1,
    int PageSize = 10,
    EstadoSolicitud? Estado = null,
    TipoApoyo? TipoApoyo = null) : IRequest<PagedList<SolicitudApoyoDto>>;

public class GetSolicitudesQueryValidator : AbstractValidator<GetSolicitudesQuery>
{
    public GetSolicitudesQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("El número de página debe ser mayor o igual a 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}

public class GetSolicitudesQueryHandler : IRequestHandler<GetSolicitudesQuery, PagedList<SolicitudApoyoDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetSolicitudesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedList<SolicitudApoyoDto>> Handle(GetSolicitudesQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Solicitudes.GetPagedAsync(
            request.PageNumber, 
            request.PageSize, 
            request.Estado, 
            request.TipoApoyo);

        var dtos = items.Select(s => new SolicitudApoyoDto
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

        return new PagedList<SolicitudApoyoDto>(dtos, totalCount, request.PageNumber, request.PageSize);
    }
}
