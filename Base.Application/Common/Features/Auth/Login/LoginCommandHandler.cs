using Base.Application.Common.Responses;
using Base.Application.Interfaces.Auth;
using Base.Domain.DTOs.Auth;
using MediatR;

namespace Base.Application.Common.Features.Auth.Login;

public sealed class LoginCommandHandler(IAuthService authService) : IRequestHandler<LoginCommand, ServiceResponse<LoginResponseDto>>
{
    private readonly IAuthService _authService = authService;

    public async Task<ServiceResponse<LoginResponseDto>> Handle(LoginCommand request, CancellationToken ct)
    {
        LoginResponseDto? login = await _authService.LoginAsync(request.Email, request.Senha, ct);

        if (login is null)
            return ServiceResponse<LoginResponseDto>.Fail("E-mail ou senha inválidos.");

        return ServiceResponse<LoginResponseDto>.Ok(login, "Login realizado com sucesso.");
    }
}