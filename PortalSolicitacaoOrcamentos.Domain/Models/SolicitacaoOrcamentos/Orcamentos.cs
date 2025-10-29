using PortalSolicitacaoOrcamentos.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace PortalSolicitacaoOrcamentos.Domain.Models.SolicitacaoOrcamentos
{
    public sealed class Orcamentos
    {
        [Key]
        public int CodigoOrcamento { get; set; }
        public int? QuantidadeVezesRepetirProjeto { get; set; }
        public ICollection<TipoProjeto> TipoProjeto { get; set; } = [];
        public string Observacao { get; set; } = string.Empty;
    }
}
