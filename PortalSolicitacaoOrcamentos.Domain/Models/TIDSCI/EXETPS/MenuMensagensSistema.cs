using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS
{
    [Table("MenuMensagensSistema")]
    public class MenuMensagensSistema
    {
        [Key]
        public int CodigoUsuario { get; set; }
        [Key]
        public int Sequencia { get; set; }
        /// <summary>
        ///CSTRING(30)
        ///</summary>
        [MaxLength(30)]
        public string Tipo { get; set; }
        /// <summary>
        ///CSTRING(200)
        ///</summary>
        [MaxLength(200)]
        public string Titulo { get; set; }
        /// <summary>
        ///CSTRING(8000)
        ///</summary>
        [MaxLength(8000)]
        public string Descricao { get; set; }
        public int? DataLancto { get; set; }
        public int? HoraLancto { get; set; }
        public int? UsuarioLancto { get; set; }
        public byte? Lido { get; set; }
        public int? DataLido { get; set; }
        public int? HoraLido { get; set; }
        /// <summary>
        ///CSTRING(20)
        ///</summary>
        [MaxLength(20)]
        public string StringLivre1_20 { get; set; }
        /// <summary>
        ///Chave da Interna; CSTRING(50)
        ///</summary>
        [MaxLength(50)]
        public string StringLivre2_50 { get; set; }
        /// <summary>
        ///CSTRING(100)
        ///</summary>
        [MaxLength(100)]
        public string StringLivre3_100 { get; set; }
        /// <summary>
        ///NRLANCTO Externa
        ///</summary>
        public int? LongLivre1 { get; set; }
        /// <summary>
        ///NRLANCTO Interna
        ///</summary>
        public int? LongLivre2 { get; set; }
        /// <summary>
        ///Data adiado até
        ///</summary>
        public int? LongLivre3 { get; set; }
        /// <summary>
        ///DECIMAL(12,2)
        ///</summary>
        [Column(TypeName = "Decimal(12,2)")]
        public decimal? DecimalLivre1 { get; set; }
        /// <summary>
        ///DECIMAL(12,2)
        ///</summary>
        [Column(TypeName = "Decimal(12,2)")]
        public decimal? DecimalLivre2 { get; set; }
        /// <summary>
        ///DECIMAL(12,3)
        ///</summary>
        [Column(TypeName = "Decimal(12,3)")]
        public decimal? DecimalLivre3 { get; set; }
        /// <summary>
        ///Adiado
        ///</summary>
        public byte? ByteLivre1 { get; set; }
        /// <summary>
        ///Conteúdo HTML
        ///</summary>
        public byte? ByteLivre2 { get; set; }
        /// <summary>
        ///Por Empresa
        ///</summary>
        public byte? ByteLivre3 { get; set; }
        public byte? ByteLivre4 { get; set; }
        public byte? ByteLivre5 { get; set; }
        public byte? ByteLivre6 { get; set; }
        /// <summary>
        ///Código da Empresa
        ///</summary>
        public int? LongLivre4 { get; set; }
        /// <summary>
        ///NRLANCTO Interna Alerta
        ///</summary>
        public int? LongLivre5 { get; set; }
        public int? LongLivre6 { get; set; }
        public int? LongLivre7 { get; set; }
        public int? LongLivre8 { get; set; }
    }

}
