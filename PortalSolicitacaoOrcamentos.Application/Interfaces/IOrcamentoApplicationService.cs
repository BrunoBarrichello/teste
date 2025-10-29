using PortalSolicitacaoOrcamentos.Domain.Models.SolicitacaoOrcamentos;
using TID_WEB.Domain.Models.Request;
using TID_WEB.Domain.Models.Response;

namespace PortalSolicitacaoOrcamentos.Domain.Interfaces.Services;

public interface IOrcamentoApplicationService
{
    Task<PaginacaoResponse<Orcamentos>> GetListOrcamentosAsync(PaginacaoRequest request);
}