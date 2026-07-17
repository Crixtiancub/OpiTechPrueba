using EduApoyos.Application.Exceptions;
using EduApoyos.Application.Features.Solicitudes.Queries;
using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using Moq;
using Xunit;

namespace EduApoyos.Tests.Unit.Application.Solicitudes;

public class GetSolicitudByIdQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly GetSolicitudByIdQueryHandler _handler;

    public GetSolicitudByIdQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new GetSolicitudByIdQueryHandler(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_AsesorRequest_ReturnsDetailDto()
    {
        // Arrange
        var asesorId = Guid.NewGuid();
        var estudianteId = Guid.NewGuid();
        var solicitudId = Guid.NewGuid();
        var asesor = new Usuario { Id = asesorId, Rol = RolUsuario.Asesor };
        var solicitud = new SolicitudApoyo
        {
            Id = solicitudId, EstudianteId = estudianteId,
            Estado = EstadoSolicitud.Pendiente, TipoApoyo = TipoApoyo.Beca,
            MontoSolicitado = 1000, Descripcion = "Test", FechaSolicitud = DateTime.UtcNow, FechaActualizacion = DateTime.UtcNow,
            Estudiante = new Estudiante { Id = estudianteId, NumeroDocumento = "123", Usuario = new Usuario { NombreCompleto = "Est" } },
            HistorialEstados = new List<HistorialEstado>()
        };

        _unitOfWorkMock.Setup(u => u.Solicitudes.GetDetailWithHistorialAsync(solicitudId)).ReturnsAsync(solicitud);
        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(asesorId)).ReturnsAsync(asesor);

        var query = new GetSolicitudByIdQuery(solicitudId, asesorId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(solicitudId, result.Solicitud.Id);
    }

    [Fact]
    public async Task Handle_EstudianteAccessingOwnSolicitud_ReturnsDetailDto()
    {
        // Arrange
        var estudianteUserId = Guid.NewGuid();
        var estudianteId = Guid.NewGuid();
        var solicitudId = Guid.NewGuid();
        var estudianteUser = new Usuario { Id = estudianteUserId, Rol = RolUsuario.Estudiante };
        var estudiante = new Estudiante { Id = estudianteId, UsuarioId = estudianteUserId };
        var solicitud = new SolicitudApoyo
        {
            Id = solicitudId, EstudianteId = estudianteId,
            Estado = EstadoSolicitud.Pendiente, TipoApoyo = TipoApoyo.Beca,
            MontoSolicitado = 1000, Descripcion = "Test", FechaSolicitud = DateTime.UtcNow, FechaActualizacion = DateTime.UtcNow,
            Estudiante = new Estudiante { Id = estudianteId, NumeroDocumento = "123", Usuario = new Usuario { NombreCompleto = "Est" } },
            HistorialEstados = new List<HistorialEstado>()
        };

        _unitOfWorkMock.Setup(u => u.Solicitudes.GetDetailWithHistorialAsync(solicitudId)).ReturnsAsync(solicitud);
        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(estudianteUserId)).ReturnsAsync(estudianteUser);
        _unitOfWorkMock.Setup(u => u.Estudiantes.GetByUsuarioIdAsync(estudianteUserId)).ReturnsAsync(estudiante);

        var query = new GetSolicitudByIdQuery(solicitudId, estudianteUserId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(solicitudId, result.Solicitud.Id);
    }

    [Fact]
    public async Task Handle_EstudianteAccessingOthersSolicitud_ThrowsForbiddenException()
    {
        // Arrange
        var estudianteUserId = Guid.NewGuid();
        var otraEstudianteId = Guid.NewGuid(); // distinto al de la solicitud
        var solicitudId = Guid.NewGuid();
        var estudianteUser = new Usuario { Id = estudianteUserId, Rol = RolUsuario.Estudiante };
        var miEstudiante = new Estudiante { Id = Guid.NewGuid(), UsuarioId = estudianteUserId }; // ID diferente al de la solicitud
        var solicitud = new SolicitudApoyo
        {
            Id = solicitudId, EstudianteId = otraEstudianteId, // pertenece a otro estudiante
            Estado = EstadoSolicitud.Pendiente, TipoApoyo = TipoApoyo.Beca,
            MontoSolicitado = 1000, Descripcion = "Otro", FechaSolicitud = DateTime.UtcNow, FechaActualizacion = DateTime.UtcNow,
            Estudiante = new Estudiante { Id = otraEstudianteId, NumeroDocumento = "999", Usuario = new Usuario { NombreCompleto = "Otro" } },
            HistorialEstados = new List<HistorialEstado>()
        };

        _unitOfWorkMock.Setup(u => u.Solicitudes.GetDetailWithHistorialAsync(solicitudId)).ReturnsAsync(solicitud);
        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(estudianteUserId)).ReturnsAsync(estudianteUser);
        _unitOfWorkMock.Setup(u => u.Estudiantes.GetByUsuarioIdAsync(estudianteUserId)).ReturnsAsync(miEstudiante);

        var query = new GetSolicitudByIdQuery(solicitudId, estudianteUserId);

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenException>(() => _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_SolicitudNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var solicitudId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        _unitOfWorkMock.Setup(u => u.Solicitudes.GetDetailWithHistorialAsync(solicitudId)).ReturnsAsync((SolicitudApoyo?)null);

        var query = new GetSolicitudByIdQuery(solicitudId, userId);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(query, CancellationToken.None));
    }
}
