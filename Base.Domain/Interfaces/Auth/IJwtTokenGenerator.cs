using Base.Domain.Entities;

namespace Base.Domain.Interfaces.Auth;

public interface IJwtTokenGenerator
{
    string Generate(Usuario user, out DateTime expiresAt);
}