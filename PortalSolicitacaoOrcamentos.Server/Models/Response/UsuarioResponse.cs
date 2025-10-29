namespace PortalSolicitacaoOrcamentos.Server.Models.Response
{
    public class UsuarioResponse
    {
        public int ID { get; set; }
        public string? Nome { get; set; }
        public string? Token { get; set; }
        public int? IDEmpresa { get; set; }
        public string? NomeEmpresa { get; set; }
    }
}
