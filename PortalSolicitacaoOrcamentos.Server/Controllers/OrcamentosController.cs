using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalSolicitacaoOrcamentos.Application.DTOs.Orcamentos;
using PortalSolicitacaoOrcamentos.Domain.Interfaces.Services;
using PortalSolicitacaoOrcamentos.Domain.Models.SolicitacaoOrcamentos;
using TID_WEB.Domain.Models.Request;
using TID_WEB.Domain.Models.Response;

namespace PortalSolicitacaoOrcamentos.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public sealed class OrcamentosController : ControllerBase
{
    private readonly IOrcamentoApplicationService _orcamentoService;

    public OrcamentosController(IOrcamentoApplicationService orcamentoService)
    {
        _orcamentoService = orcamentoService;
    }

    [HttpPost("GetListOrcamentos")]
    public async Task<ActionResult<APIResponse<PaginacaoResponse<ListarOrcamentosResponseDto>>>> GetListOrcamentos([FromForm] PaginacaoRequest request)
    {
        try
        {
            return Ok(GeraResponsePadrao(
                await _orcamentoService.GetListOrcamentosAsync(request)
            ));
        }
        catch (Exception ex)
        {
            return BadRequest(new APIResponse<PaginacaoResponse<string>>(null, false, ex.ToString()));
        }
    }

    private static APIResponse<T> GeraResponsePadrao<T>(T response) =>
            new APIResponse<T>(response);
}