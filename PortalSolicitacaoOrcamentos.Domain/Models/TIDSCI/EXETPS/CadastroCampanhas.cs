using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS
{
    [Table("CadastroCampanhas")]
    public class CadastroCampanhas
    {
        /// <summary>
        ///Número da Campanha
        ///</summary>
        [Key]
        public int NumeroCampanha { get; set; }
        /// <summary>
        ///Data de Inclusão da Campanha
        ///</summary>
        public int? DataInclusaoCampanha { get; set; }
        /// <summary>
        ///Hora de Inclusão da Campanha
        ///</summary>
        public int? HoraInclusaoCampanha { get; set; }
        /// <summary>
        ///Usuário de Inclusão da Campanha
        ///</summary>
        public int? UsuarioInclusaoCampanha { get; set; }
        /// <summary>
        ///Data de Início da Campanha
        ///</summary>
        public int? DataInicioCampanha { get; set; }
        /// <summary>
        ///Data do Fim da Campanha
        ///</summary>
        public int? DataFimCampanha { get; set; }
        /// <summary>
        ///Centro de Custo da Campanha
        ///</summary>
        public int? CentroCustoCampanha { get; set; }
        /// <summary>
        ///Centro de Despesa da Campanha
        ///</summary>
        public int CentroDespesaCampanha { get; set; }
        /// <summary>
        ///Usuário Coordenador da Campanha
        ///</summary>
        public int? UsuarioCoordenadorCampanha { get; set; }
        /// <summary>
        ///Cidade Destino da Campanha; STRING(80)
        ///</summary>
        [MaxLength(80)]
        public string CidadeDestinoCampanha { get; set; }
        /// <summary>
        ///UF Destino da Campanha; STRING(2)
        ///</summary>
        [MaxLength(2)]
        public string UFDestinoCampanha { get; set; }
        /// <summary>
        ///Situação da Campanha; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string Situacao { get; set; }
        /// <summary>
        ///Usuário Coordenador dos Técnicos
        ///</summary>
        public int? UsuarioCoordenadorTecnico { get; set; }
    }
}
