using PortalSolicitacaoOrcamentos.Domain.Models.SolicitacaoOrcamentos;
using TID_WEB.Domain.Models.Request;
using TID_WEB.Domain.Models.Response;

namespace PortalSolicitacaoOrcamentos.Domain.Interfaces.Repositories;

public interface IOrcamentoRepository : IRepository<Orcamentos, Tuple<int>> 
{
    Task<PaginacaoResponse<Orcamentos>> GetSelectList(PaginacaoRequest request);
    Task<IEnumerable<Orcamentos>> GetList();
}