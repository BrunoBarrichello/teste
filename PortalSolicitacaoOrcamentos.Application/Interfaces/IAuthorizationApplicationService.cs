using PortalSolicitacaoOrcamentos.Application.DTOs.Authorizations;

namespace PortalSolicitacaoOrcamentos.Application.Interfaces
{
    public interface IAuthorizationApplicationService
    {
        Task<AuthenticationResponseDto> Authenticate(AuthenticateRequestDto request);
    }
}
