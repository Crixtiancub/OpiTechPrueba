using EduApoyos.Application.DTOs;
using EduApoyos.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EduApoyos.Application.Features.Estudiantes.Queries;

public record GetEstudiantesQuery(int PageNumber = 1, int PageSize = 10) : IRequest<PagedList<EstudianteDto>>;

public class GetEstudiantesQueryValidator : AbstractValidator<GetEstudiantesQuery>
{
    public GetEstudiantesQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("El número de página debe ser mayor o igual a 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}

public class GetEstudiantesQueryHandler : IRequestHandler<GetEstudiantesQuery, PagedList<EstudianteDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEstudiantesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedList<EstudianteDto>> Handle(GetEstudiantesQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Estudiantes.GetPagedAsync(request.PageNumber, request.PageSize);

        var dtos = items.Select(e => new EstudianteDto
        {
            Id = e.Id,
            UsuarioId = e.UsuarioId,
            NombreCompleto = e.Usuario?.NombreCompleto ?? string.Empty,
            Email = e.Usuario?.Email ?? string.Empty,
            NumeroDocumento = e.NumeroDocumento,
            TipoDocumento = e.TipoDocumento.ToString(),
            ProgramaAcademico = e.ProgramaAcademico,
            Semestre = e.Semestre
        }).ToList();

        return new PagedList<EstudianteDto>(dtos, totalCount, request.PageNumber, request.PageSize);
    }
}
