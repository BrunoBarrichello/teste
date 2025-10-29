using PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS;

namespace PortalSolicitacaoOrcamentos.Application.Infrastructure.Security;

public interface ITokenService
{
    public string GenerateToken(UsuariosPortalWeb usuariosPortalWeb, EmpresasListVirtual? empresa = null);
}
