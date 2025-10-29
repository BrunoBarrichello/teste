namespace PortalSolicitacaoOrcamentos.Server.Models.Request
{
    public class LoginTokenRequest
    {
        public required string Usuario { get; set; }
        public required string Senha { get; set; }
    }
}
