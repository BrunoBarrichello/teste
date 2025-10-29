using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS
{
    [Table("CadastroTecnicosCampanhas")]
    public class CadastroTecnicosCampanhas
    {
        /// <summary>
        ///Código do Técnico
        ///</summary>
        [Key]
        public int CodigoTecnico { get; set; }
        /// <summary>
        ///Nome do Técnico; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string NomeTecnico { get; set; }
        /// <summary>
        ///Tipo do Técnico; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string TipoTecnico { get; set; }
        /// <summary>
        ///Código do Usuário
        ///</summary>
        public int? CodigoUsuario { get; set; }
        /// <summary>
        ///Situação do Técnico; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string Situacao { get; set; }
    }
}
