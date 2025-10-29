using PortalSolicitacaoOrcamentos.Domain.Interfaces.Repositories;
using PortalSolicitacaoOrcamentos.Domain.Interfaces.Services;
using PortalSolicitacaoOrcamentos.Domain.Models.SolicitacaoOrcamentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TID_WEB.Domain.Models.Request;
using TID_WEB.Domain.Models.Response;

namespace PortalSolicitacaoOrcamentos.Domain.Services;

public sealed class OrcamentoApplicationService : IOrcamentoApplicationService
{
    IOrcamentoRepository _orcamentoRepository;
    public OrcamentoApplicationService(IOrcamentoRepository orcamentoRepository)
    { 
        _orcamentoRepository = orcamentoRepository;
    }

    public async Task<PaginacaoResponse<Orcamentos>> GetListOrcamentosAsync(PaginacaoRequest request)
    {
        var x = await _orcamentoRepository.GetList();



        return await _orcamentoRepository.GetSelectList(request);
    }
}