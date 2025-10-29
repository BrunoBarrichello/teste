using PortalSolicitacaoOrcamentos.Domain.Interfaces.Repositories;
using PortalSolicitacaoOrcamentos.Domain.Models.SolicitacaoOrcamentos;
using PortalSolicitacaoOrcamentos.Infrastructure.Contexts;
using TID_WEB.Domain.Models.Request;
using TID_WEB.Domain.Models.Response;

namespace PortalSolicitacaoOrcamentos.Infrastructure.Repositories;

public class OrcamentoRepository(SolicitacaoOrcamentosContext context) : Repository<Orcamentos, Tuple<int>, SolicitacaoOrcamentosContext>(context), IOrcamentoRepository
{
    public Task<PaginacaoResponse<Orcamentos>> GetSelectList(PaginacaoRequest request)
    {
        IQueryable<Orcamentos> queryableUsuario = context.Orcamentos.AsQueryable();
        return GetListPaginada(queryableUsuario, request);
    }

    public Task<IEnumerable<Orcamentos>> GetList()
    {
        IQueryable<Orcamentos> queryableUsuario = context.Orcamentos.AsQueryable();
        return Task.FromResult(queryableUsuario.AsEnumerable());
    }
}
