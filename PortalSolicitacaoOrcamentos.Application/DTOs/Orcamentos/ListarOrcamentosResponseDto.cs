namespace PortalSolicitacaoOrcamentos.Application.DTOs.Orcamentos;

public sealed class ListarOrcamentosResponseDto
{
    public int CodigoOrcamento { get; set; }
    public int? QuantidadeVezesRepetirProjeto { get; set; }
    public string Observacao { get; set; } = string.Empty;
    public IEnumerable<string> TipoProjeto { get; set; } = [];
}