using EduApoyos.Application.Exceptions;
using EduApoyos.Application.Features.Solicitudes.Commands;
using EduApoyos.Application.Interfaces;
using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using Moq;
using Xunit;

namespace EduApoyos.Tests.Unit.Application.Solicitudes;

public class CreateSolicitudCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateSolicitudCommandHandler _handler;

    public CreateSolicitudCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new CreateSolicitudCommandHandler(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_EstudianteRole_CreatesSolicitudSuccessfully()
    {
        // Arrange
        var estudianteUserId = Guid.NewGuid();
        var estudianteId = Guid.NewGuid();
        var usuario = new Usuario { Id = estudianteUserId, Rol = RolUsuario.Estudiante, NombreCompleto = "Test Estudiante", Email = "est@test.com" };
        var estudiante = new Estudiante { Id = estudianteId, UsuarioId = estudianteUserId, NumeroDocumento = "1234567", ProgramaAcademico = "Sistemas", Semestre = 3 };
        var solicitudCreada = new SolicitudApoyo
        {
            Id = Guid.NewGuid(), EstudianteId = estudianteId, TipoApoyo = TipoApoyo.Beca,
            MontoSolicitado = 1000000, Descripcion = "Test", Estado = EstadoSolicitud.Pendiente,
            FechaSolicitud = DateTime.UtcNow, FechaActualizacion = DateTime.UtcNow,
            Estudiante = new Estudiante { Usuario = usuario }
        };

        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(estudianteUserId)).ReturnsAsync(usuario);
        _unitOfWorkMock.Setup(u => u.Estudiantes.GetByUsuarioIdAsync(estudianteUserId)).ReturnsAsync(estudiante);
        _unitOfWorkMock.Setup(u => u.Solicitudes.AddAsync(It.IsAny<SolicitudApoyo>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.HistorialEstados.AddAsync(It.IsAny<HistorialEstado>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);
        _unitOfWorkMock.Setup(u => u.Solicitudes.GetDetailWithHistorialAsync(It.IsAny<Guid>())).ReturnsAsync(solicitudCreada);

        var command = new CreateSolicitudCommand(estudianteUserId, TipoApoyo.Beca, 1000000, "Test");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Beca", result.TipoApoyo);
        Assert.Equal("Pendiente", result.Estado);
        _unitOfWorkMock.Verify(u => u.Solicitudes.AddAsync(It.IsAny<SolicitudApoyo>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.HistorialEstados.AddAsync(It.IsAny<HistorialEstado>()), Times.Once);
    }

    [Fact]
    public async Task Handle_EstudianteWithNoProfile_ThrowsBadRequestException()
    {
        // Arrange
        var estudianteUserId = Guid.NewGuid();
        var usuario = new Usuario { Id = estudianteUserId, Rol = RolUsuario.Estudiante, NombreCompleto = "Test", Email = "est@test.com" };

        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(estudianteUserId)).ReturnsAsync(usuario);
        _unitOfWorkMock.Setup(u => u.Estudiantes.GetByUsuarioIdAsync(estudianteUserId)).ReturnsAsync((Estudiante?)null);

        var command = new CreateSolicitudCommand(estudianteUserId, TipoApoyo.Credito, 5000000, "Solicitud sin perfil de estudiante");

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_AsesorWithoutTargetEstudiante_ThrowsBadRequestException()
    {
        // Arrange
        var asesorId = Guid.NewGuid();
        var asesor = new Usuario { Id = asesorId, Rol = RolUsuario.Asesor, NombreCompleto = "Asesor", Email = "asesor@test.com" };

        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(asesorId)).ReturnsAsync(asesor);

        // TargetEstudianteId is null when rol is Asesor → error
        var command = new CreateSolicitudCommand(asesorId, TipoApoyo.Subsidio, 500000, "Sin target estudiante");

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_CreatorNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var unknownUserId = Guid.NewGuid();
        _unitOfWorkMock.Setup(u => u.Usuarios.GetByIdAsync(unknownUserId)).ReturnsAsync((Usuario?)null);

        var command = new CreateSolicitudCommand(unknownUserId, TipoApoyo.Beca, 1000000, "Test");

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }
}
