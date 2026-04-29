using Base.Application.Interfaces.Repositories;
using Base.Domain.Entities;

namespace Base.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        await Task.Delay(100, ct);

        if (email != "admin@teste.com")
            return null;

        return new User
        {
            Id = Guid.NewGuid(),
            Nome = "Administrador",
            Email = email,
            Ativo = true
        };
    }
}