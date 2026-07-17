using EduApoyos.Application.Features.Solicitudes.Commands;
using EduApoyos.Domain.Enums;
using Xunit;

namespace EduApoyos.Tests.Unit.Application.Solicitudes;

public class CreateSolicitudCommandValidatorTests
{
    private readonly CreateSolicitudCommandValidator _validator;

    public CreateSolicitudCommandValidatorTests()
    {
        _validator = new CreateSolicitudCommandValidator();
    }

    [Fact]
    public async Task Should_PassValidation_WhenCommandIsValid()
    {
        var command = new CreateSolicitudCommand(Guid.NewGuid(), TipoApoyo.Beca, 1500000, "Solicitud de beca para alimentación");
        var result = await _validator.ValidateAsync(command);
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Should_FailValidation_WhenMontoIsZero()
    {
        var command = new CreateSolicitudCommand(Guid.NewGuid(), TipoApoyo.Beca, 0, "Descripcion valida");
        var result = await _validator.ValidateAsync(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(command.MontoSolicitado));
    }

    [Fact]
    public async Task Should_FailValidation_WhenMontoIsNegative()
    {
        var command = new CreateSolicitudCommand(Guid.NewGuid(), TipoApoyo.Subsidio, -100, "Descripcion valida");
        var result = await _validator.ValidateAsync(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(command.MontoSolicitado));
    }

    [Fact]
    public async Task Should_FailValidation_WhenDescripcionIsEmpty()
    {
        var command = new CreateSolicitudCommand(Guid.NewGuid(), TipoApoyo.Credito, 1000000, "");
        var result = await _validator.ValidateAsync(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(command.Descripcion));
    }

    [Fact]
    public async Task Should_FailValidation_WhenDescripcionExceedsMaxLength()
    {
        var longDesc = new string('X', 501);
        var command = new CreateSolicitudCommand(Guid.NewGuid(), TipoApoyo.Subsidio, 500000, longDesc);
        var result = await _validator.ValidateAsync(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(command.Descripcion));
    }

    [Fact]
    public async Task Should_FailValidation_WhenCreatorIdIsEmpty()
    {
        var command = new CreateSolicitudCommand(Guid.Empty, TipoApoyo.Beca, 1000000, "Test");
        var result = await _validator.ValidateAsync(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(command.CreatorUsuarioId));
    }
}
