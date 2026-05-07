using Base.Application.Common.Responses;
using Base.Domain.DTOs.Users;
using MediatR;

namespace Base.Application.Common.User.Create;

public sealed class CreateUserCommand : IRequest<ServiceResponse<CreateUserResponseDto>>
{
    public string Nome { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Senha { get; init; } = string.Empty;
}