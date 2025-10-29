namespace PortalSolicitacaoOrcamentos.Application.DTOs.Authorizations
{
    public sealed class AuthenticateRequestDto
    {
        public string? Identificacao { get; set; }
        public string Senha { get; set; } = "";
    }
}
