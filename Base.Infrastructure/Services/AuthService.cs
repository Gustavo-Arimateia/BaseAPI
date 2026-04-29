using Base.Application.Interfaces.Auth;
using Base.Application.Interfaces.Repositories;
using Base.Domain.DTOs.Auth;

namespace Base.Infrastructure.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<LoginResponseDto?> LoginAsync(string email, string senha, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, ct);

        if (user is null)
            return null;

        if (!user.Ativo)
            return null;

        /*
            Aqui você pode validar a senha de 2 formas:

            1. Se usar Supabase Auth:
               - chama o endpoint de login do Supabase
               - se retornar sucesso, gera seu JWT próprio

            2. Se usar tabela própria no Supabase:
               - busca o usuário
               - compara hash da senha
        */

        bool senhaValida = senha == "123456";

        if (!senhaValida)
            return null;

        string token = _jwtTokenGenerator.Generate(user, out DateTime expiresAt);

        return new LoginResponseDto
        {
            AccessToken = token,
            ExpiresAt = expiresAt,
            TokenType = "Bearer"
        };
    }
}