using Base.Domain.DTOs.Auth;

namespace Base.Application.Interfaces.Auth;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(string email, string senha, CancellationToken ct = default);
}