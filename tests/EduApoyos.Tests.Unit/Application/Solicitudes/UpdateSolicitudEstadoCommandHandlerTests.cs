using EduApoyos.Application.Exceptions;
using EduApoyos.Application.Features.Solicitudes.Commands;
using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using Moq;
using Xunit;

namespace EduApoyos.Tests.Unit.Application.Solicitudes;

public class UpdateSolicitudEstadoCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly UpdateSolicitudEstadoCommandHandler _handler;

    public UpdateSolicitudEstadoCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new UpdateSolicitudEstadoCommandHandler(_unitOfWorkMock.Object);
    }

    private static SolicitudApoyo BuildSolicitud(EstadoSolicitud estado, Guid? estudianteId = null)
    {
        var id = estudianteId ?? Guid.NewGuid();
        return new SolicitudApoyo
        {
            Id = Guid.NewGuid(),
            EstudianteId = id,
            TipoApoyo = TipoApoyo.Beca,
            MontoSolicitado = 1500000,
            Descripcion = "Solicitud de prueba",
            Estado = estado,
            FechaSolicitud = DateTime.UtcNow.AddDays(-5),
            FechaActualizacion = DateTime.UtcNow.AddDays(-5)
        };
    }

    private static Usuario BuildAsesor(Guid id) =>
        new() { Id = id, NombreCompleto = "Asesor Test", Email = "asesor@test.com", Rol = RolUsuario.Asesor };

    private static Usuario BuildEstudiante(Guid id) =>
        new() { Id = id, NombreCompleto = "Estudiante Test", Email = "est@test.com", Rol = RolUsuario.Estudiante };

    [Fact]
    public async Task Handle_PendienteToEnRevision_ReturnsUpdatedDto()
    {
        // Arrange
        var solicitud = BuildSolicitud(EstadoSolicitud.Pendiente);
        var asesorId = Guid.NewGuid();
        var asesor = BuildAsesor(asesorId);

        _unitOfWorkMock.Setup(u => u.Solicitudes.GetByIdAsync(solicitud.Id)).ReturnsAsync(solicitud);
        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(asesorId)).ReturnsAsync(asesor);
        _unitOfWorkMock.Setup(u => u.HistorialEstados.AddAsync(It.IsAny<HistorialEstado>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.Solicitudes.Update(It.IsAny<SolicitudApoyo>()));
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);
        _unitOfWorkMock.Setup(u => u.Solicitudes.GetDetailWithHistorialAsync(solicitud.Id))
            .ReturnsAsync(solicitud);

        var command = new UpdateSolicitudEstadoCommand(solicitud.Id, EstadoSolicitud.EnRevision, asesorId, "En revisión de documentos");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
        _unitOfWorkMock.Verify(u => u.HistorialEstados.AddAsync(It.IsAny<HistorialEstado>()), Times.Once);
    }

    [Fact]
    public async Task Handle_SolicitudNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var solicitudId = Guid.NewGuid();
        var asesorId = Guid.NewGuid();
        _unitOfWorkMock.Setup(u => u.Solicitudes.GetByIdAsync(solicitudId)).ReturnsAsync((SolicitudApoyo?)null);

        var command = new UpdateSolicitudEstadoCommand(solicitudId, EstadoSolicitud.EnRevision, asesorId, "Obs");

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_NonAsesorUser_ThrowsBadRequestException()
    {
        // Arrange
        var solicitud = BuildSolicitud(EstadoSolicitud.Pendiente);
        var estudianteUserId = Guid.NewGuid();
        var estudiante = BuildEstudiante(estudianteUserId);

        _unitOfWorkMock.Setup(u => u.Solicitudes.GetByIdAsync(solicitud.Id)).ReturnsAsync(solicitud);
        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(estudianteUserId)).ReturnsAsync(estudiante);

        var command = new UpdateSolicitudEstadoCommand(solicitud.Id, EstadoSolicitud.EnRevision, estudianteUserId, "Obs");

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_TerminalStateModification_ThrowsBadRequestException()
    {
        // Arrange
        var solicitud = BuildSolicitud(EstadoSolicitud.Aprobada);
        var asesorId = Guid.NewGuid();
        var asesor = BuildAsesor(asesorId);

        _unitOfWorkMock.Setup(u => u.Solicitudes.GetByIdAsync(solicitud.Id)).ReturnsAsync(solicitud);
        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(asesorId)).ReturnsAsync(asesor);

        var command = new UpdateSolicitudEstadoCommand(solicitud.Id, EstadoSolicitud.Rechazada, asesorId, "Intento de cambio ilegal");

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_PendienteDirectToAprobada_ThrowsBadRequestException()
    {
        // Arrange
        var solicitud = BuildSolicitud(EstadoSolicitud.Pendiente);
        var asesorId = Guid.NewGuid();
        var asesor = BuildAsesor(asesorId);

        _unitOfWorkMock.Setup(u => u.Solicitudes.GetByIdAsync(solicitud.Id)).ReturnsAsync(solicitud);
        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(asesorId)).ReturnsAsync(asesor);

        var command = new UpdateSolicitudEstadoCommand(solicitud.Id, EstadoSolicitud.Aprobada, asesorId, "Salto de estado");

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_SameState_ThrowsBadRequestException()
    {
        // Arrange
        var solicitud = BuildSolicitud(EstadoSolicitud.EnRevision);
        var asesorId = Guid.NewGuid();
        var asesor = BuildAsesor(asesorId);

        _unitOfWorkMock.Setup(u => u.Solicitudes.GetByIdAsync(solicitud.Id)).ReturnsAsync(solicitud);
        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(asesorId)).ReturnsAsync(asesor);

        var command = new UpdateSolicitudEstadoCommand(solicitud.Id, EstadoSolicitud.EnRevision, asesorId, "Mismo estado");

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _handler.Handle(command, CancellationToken.None));
    }
}
