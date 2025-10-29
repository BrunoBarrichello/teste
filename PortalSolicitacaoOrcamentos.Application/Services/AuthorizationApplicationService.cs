using PortalSolicitacaoOrcamentos.Application.DTOs.Authorizations;
using PortalSolicitacaoOrcamentos.Application.Infrastructure.Security;
using PortalSolicitacaoOrcamentos.Application.Interfaces;
using PortalSolicitacaoOrcamentos.Domain.Interfaces.Repositories;
using PortalSolicitacaoOrcamentos.Domain.Interfaces.Services;
using PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS;

namespace PortalSolicitacaoOrcamentos.Application.Services;

public sealed class AuthorizationApplicationService : IAuthorizationApplicationService
{
    private readonly ITokenService _tokenService;
    private readonly IUsuarioPortalWebRepository _usuarioPortalWebRepository;

    public AuthorizationApplicationService(
        ITokenService tokenService,
        IUsuarioPortalWebRepository usuarioPortalWebRepository
    )
    {
        _tokenService = tokenService;
        _usuarioPortalWebRepository = usuarioPortalWebRepository;
    }

    public async Task<AuthenticationResponseDto> Authenticate(AuthenticateRequestDto request)
    {
        ValidaRequest(request);

        UsuariosPortalWeb? usuarioPortalWeb = await _usuarioPortalWebRepository.Get(
            x => x.Identificacao == request.Identificacao
        );

        ValidaUsuario(usuarioPortalWeb, request);

        return new AuthenticationResponseDto(
            usuarioPortalWeb?.Codigo ?? 0,
            usuarioPortalWeb?.Nome ?? string.Empty,
            _tokenService.GenerateToken(usuarioPortalWeb ?? new UsuariosPortalWeb()),
            usuarioPortalWeb?.CodigoCliente ?? 0,
            usuarioPortalWeb?.StringLivre3 ?? string.Empty
        );
    }

    private static void ValidaRequest(AuthenticateRequestDto request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Identificacao) || string.IsNullOrWhiteSpace(request.Senha))
            throw new ArgumentException("Identificação e senha são obrigatórios.");
    }

    private static void ValidaUsuario(
        UsuariosPortalWeb? usuarioPortalWeb,
        AuthenticateRequestDto request
    )
    {
        if (usuarioPortalWeb is null)
            throw new Exception("Usuário não encontrado.");

        if (!usuarioPortalWeb.ValidaSenha(request.Senha))
            throw new UnauthorizedAccessException("E-mail ou senha incorretos!");

        if (!usuarioPortalWeb.ValidaUsuarioAtivo())
            throw new UnauthorizedAccessException("Usuário inativo!");

        if (!usuarioPortalWeb.ValidaUsuarioVinculado())
            throw new UnauthorizedAccessException("Usuário não vinculado!");
    }
}