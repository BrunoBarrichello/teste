namespace PortalSolicitacaoOrcamentos.Server.Models.Request
{
    public class LoginRequestModel
    {
        public string? Identificacao { get; set; }
        public string Senha { get; set; } = "";
    }
}
