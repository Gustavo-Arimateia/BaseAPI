using Base.Application.Common.Responses;
using Base.Domain.DTOs.Auth;
using MediatR;

namespace Base.Application.Common.Auth.Login;

public sealed record LoginCommand(
    string Email,
    string Senha
) : IRequest<ServiceResponse<LoginResponseDto>>;