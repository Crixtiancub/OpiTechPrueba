using EduApoyos.Application.Features.Solicitudes.Commands;
using EduApoyos.Application.Features.Solicitudes.Queries;
using EduApoyos.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduApoyos.Api.Controllers;

[ApiController]
[Route("api/solicitudes")]
[Authorize]
public class SolicitudesController : ControllerBase
{
    private readonly ISender _mediator;

    public SolicitudesController(ISender mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId =>
        Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : Guid.Empty;

    [HttpGet]
    [Authorize(Roles = "Asesor")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] EstadoSolicitud? estado = null,
        [FromQuery] TipoApoyo? tipoApoyo = null)
    {
        var query = new GetSolicitudesQuery(pageNumber, pageSize, estado, tipoApoyo);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Asesor,Estudiante")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateSolicitudRequest request)
    {
        var command = new CreateSolicitudCommand(
            CurrentUserId,
            request.TipoApoyo,
            request.MontoSolicitado,
            request.Descripcion,
            request.TargetEstudianteId
        );
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Asesor,Estudiante")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetSolicitudByIdQuery(id, CurrentUserId);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPatch("{id}/estado")]
    [Authorize(Roles = "Asesor")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEstado(Guid id, [FromBody] UpdateSolicitudEstadoRequest request)
    {
        var command = new UpdateSolicitudEstadoCommand(
            id,
            request.NuevoEstado,
            CurrentUserId,
            request.Observacion
        );
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}

// Modelos de solicitud (Requests) específicos para la API
public record CreateSolicitudRequest(
    TipoApoyo TipoApoyo,
    decimal MontoSolicitado,
    string Descripcion,
    Guid? TargetEstudianteId = null
);

public record UpdateSolicitudEstadoRequest(
    EstadoSolicitud NuevoEstado,
    string Observacion
);
