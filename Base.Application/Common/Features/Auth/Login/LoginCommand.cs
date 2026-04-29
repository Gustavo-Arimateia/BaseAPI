using Base.Application.Common.Responses;
using Base.Domain.DTOs.Auth;
using MediatR;

namespace Base.Application.Common.Features.Auth.Login;

public sealed record LoginCommand(
    string Email,
    string Senha
) : IRequest<ServiceResponse<LoginResponseDto>>;