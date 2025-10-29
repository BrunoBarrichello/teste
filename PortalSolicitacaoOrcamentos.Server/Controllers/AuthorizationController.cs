using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalSolicitacaoOrcamentos.Application.DTOs.Authorizations;
using PortalSolicitacaoOrcamentos.Application.Infrastructure.Security;
using PortalSolicitacaoOrcamentos.Application.Interfaces;
using PortalSolicitacaoOrcamentos.Domain.Interfaces.Services;
using PortalSolicitacaoOrcamentos.Server.Models.Response;
using TID_WEB.Domain.Models.Response;

namespace PortalSolicitacaoOrcamentos.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LoginController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAuthorizationApplicationService _authorizationApplicationService;

        public LoginController(
            ITokenService tokenService,
            IHttpContextAccessor httpContextAccessor,
            IAuthorizationApplicationService authorizationApplicationService
        )
        {
            _tokenService = tokenService;
            _httpContextAccessor = httpContextAccessor;
            _authorizationApplicationService = authorizationApplicationService;
        }

        [HttpPost]
        [Route("Authenticate")]
        [AllowAnonymous]
        public async Task<IActionResult> Authenticate([FromBody] AuthenticateRequestDto request)
        {
            try
            {
                return Ok(GeraResponsePadrao(
                    await _authorizationApplicationService.Authenticate(request)
                ));
            }
            catch (Exception ex)
            {
                return Unauthorized(new APIResponse<UsuarioResponse>(null, sucesso: false, mensagem: ex.ToString()));
            }
        }

        private static APIResponse<T> GeraResponsePadrao<T>(T response) =>
            new APIResponse<T>(response);


        //[HttpPost("SelectEmpresa")]
        //public async Task<ActionResult<APIResponse<UsuarioResponse>>> LoginEmpresa(LoginEmpresaRequest loginEmpresaRequest)
        //{
        //    try
        //    {
        //        var claimCodigoUsuarioTIDSCI = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
        //        if (claimCodigoUsuarioTIDSCI is null)
        //            return Unauthorized(new APIResponse(false, "Usuário não encontrado!"));

        //        UsuariosPortalWeb? usuariosPortalWeb = await _usuarioPortalWebService.PegaUsuario(Convert.ToInt32(claimCodigoUsuarioTIDSCI.Value));
        //        if (usuariosPortalWeb is null)
        //            return BadRequest(new APIResponse(false, "Usuário não encontrado!"));

        //        ServiceResult<EmpresasListVirtual> verificaEmpresaResult = await _empresaService.VerificaEmpresaSelecao(loginEmpresaRequest.CodigoEmpresa);
        //        if (!verificaEmpresaResult.Sucesso || verificaEmpresaResult.Resultado is null)
        //            return BadRequest(new APIResponse(false, verificaEmpresaResult.Mensagem));

        //        UsuarioResponse retorno = new UsuarioResponse()
        //        {
        //            ID = usuariosPortalWeb.Codigo,
        //            Nome = usuariosPortalWeb.Nome,
        //            IDEmpresa = verificaEmpresaResult?.Resultado?.CodigoEmpresa,
        //            NomeEmpresa = verificaEmpresaResult?.Resultado?.NomeEmpresa,
        //            Token = _tokenService.GenerateToken(usuariosPortalWeb, verificaEmpresaResult?.Resultado)
        //        };

        //        return Ok(new APIResponse<UsuarioResponse>(retorno, mensagem: "Empresa selecionada com sucesso!"));
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new APIResponse(false, ex.ToString()));
        //    }

        //}

        [Authorize]
        [HttpGet("ValidateToken")]
        public IActionResult ValidateToken()
        {
            return Ok(new APIResponse(true));
        }
    }
}
