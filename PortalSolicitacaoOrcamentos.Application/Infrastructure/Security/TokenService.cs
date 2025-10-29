using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PortalSolicitacaoOrcamentos.Application.Infrastructure.Security.Models;
using PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PortalSolicitacaoOrcamentos.Application.Infrastructure.Security
{
    public class TokenService : ITokenService
    {
        private readonly AppSettings _appSettings;

        public TokenService(IOptions<AppSettings> appSettings)
        {
            _appSettings = appSettings.Value;
        }

        public string GenerateToken(UsuariosPortalWeb usuariosPortalWeb, EmpresasListVirtual? empresa)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenKey = Encoding.ASCII.GetBytes(_appSettings.JWTSecret);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuariosPortalWeb.Codigo.ToString()),
                new Claim(ClaimTypes.Name, usuariosPortalWeb.Nome ?? ""),
                new Claim("CodigoUsuarioTIDSCI", usuariosPortalWeb.LongLivre3?.ToString() ?? ""),
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}