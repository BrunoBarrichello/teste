using PortalSolicitacaoOrcamentos.Domain.Interfaces.Repositories;
using PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS;
using PortalSolicitacaoOrcamentos.Infrastructure.Contexts;

namespace PortalSolicitacaoOrcamentos.Infrastructure.Repositories;

public class UsuarioPortalWebRepository(EXETPSContext context) : Repository<UsuariosPortalWeb, Tuple<int>, EXETPSContext>(context), IUsuarioPortalWebRepository
{
}
