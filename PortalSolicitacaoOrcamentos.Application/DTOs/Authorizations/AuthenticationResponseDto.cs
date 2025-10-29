namespace PortalSolicitacaoOrcamentos.Application.DTOs.Authorizations
{
    public sealed class AuthenticationResponseDto
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Token { get; set; }
        public int? IdEmpresa { get; set; }
        public string? NomeEmpresa { get; set; }

        public AuthenticationResponseDto(int id, string nome, string token, int idEmpresa, string nomeEmpresa)
        {
            Id = id;
            Nome = nome;
            Token = token;
            IdEmpresa = idEmpresa;
            NomeEmpresa = nomeEmpresa;
        }
    }
}
