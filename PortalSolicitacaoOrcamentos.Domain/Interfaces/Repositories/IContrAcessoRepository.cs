using PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS;

namespace PortalSolicitacaoOrcamentos.Domain.Interfaces.Repositories
{
    public interface IContrAcessoRepository : IRepository<ContrAcesso, Tuple<int, string>>
    {
    }
}
