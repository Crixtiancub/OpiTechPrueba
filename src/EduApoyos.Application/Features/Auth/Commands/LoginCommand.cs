using EduApoyos.Application.DTOs;
using EduApoyos.Application.Exceptions;
using EduApoyos.Application.Interfaces;
using FluentValidation;
using MediatR;

namespace EduApoyos.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<TokenDto>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es requerido.")
            .EmailAddress().WithMessage("El formato del correo electrónico es inválido.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida.");
    }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, TokenDto>
{
    private readonly IIdentityService _identityService;

    public LoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<TokenDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var tokenDto = await _identityService.AuthenticateAsync(request.Email, request.Password);
        
        if (tokenDto == null)
        {
            throw new UnauthorizedException("Credenciales incorrectas. Verifique su correo y contraseña.");
        }

        return tokenDto;
    }
}
