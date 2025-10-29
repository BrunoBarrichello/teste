using PortalSolicitacaoOrcamentos.Domain.Interfaces.Repositories;
using PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS;
using PortalSolicitacaoOrcamentos.Infrastructure.Contexts;

namespace PortalSolicitacaoOrcamentos.Infrastructure.Repositories
{
    public class ContrAcessoRepository(EXETPSContext context) : Repository<ContrAcesso, Tuple<int, string>, EXETPSContext>(context), IContrAcessoRepository
    {
    }
}
