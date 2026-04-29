using Base.Domain.Entities;

namespace Base.Application.Interfaces.Auth;

public interface IJwtTokenGenerator
{
    string Generate(User user, out DateTime expiresAt);
}