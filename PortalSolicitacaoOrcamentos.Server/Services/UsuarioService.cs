using PortalSolicitacaoOrcamentos.Domain.Interfaces.Services;
using System.Security.Claims;

namespace PortalSolicitacaoOrcamentos.Server.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsuarioService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            if (_httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false)
            {
                Claim? claimCodigoUsuarioTIDSCI = _httpContextAccessor.HttpContext.User.FindFirst("CodigoUsuarioTIDSCI");
                if (claimCodigoUsuarioTIDSCI is null)
                    return;

                _codigoUsuarioTIDSCI = Convert.ToInt32(claimCodigoUsuarioTIDSCI.Value);

                Claim? claimCodigoUsuarioPortalWEB = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
                if (claimCodigoUsuarioPortalWEB is null)
                    return;

                _codigoUsuario = Convert.ToInt32(claimCodigoUsuarioPortalWEB.Value);
  
                Claim? claimCodigoEmpresa = _httpContextAccessor.HttpContext.User.FindFirst("CodigoEmpresa");
                if (claimCodigoEmpresa is null)
                    return;

                _codigoEmpresa = Convert.ToInt32(claimCodigoEmpresa.Value);
            }
        }

        private readonly int _codigoUsuario;
        public int CodigoUsuario { get => _codigoUsuario; }

        private readonly int _codigoUsuarioTIDSCI;
        public int CodigoUsuarioTIDSCI { get => _codigoUsuarioTIDSCI; }

        private readonly int _codigoEmpresa = 0;
        public int CodigoEmpresa => _codigoEmpresa;
    }
}