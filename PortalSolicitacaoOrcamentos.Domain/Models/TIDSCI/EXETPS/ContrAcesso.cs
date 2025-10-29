using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS
{
    [Table("ContrAcesso")]
    public class ContrAcesso
    {
        /// <summary>
        ///Matricula do Funcionário
        ///</summary>
        [Key]
        public int Matricula { get; set; }
        /// <summary>
        ///Codigo do Sistema; STRING(4)
        ///</summary>
        [Key]
        [MaxLength(4)]
        public string CodigoSistema { get; set; } = string.Empty;
    }
}
