using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        [Column("CODIGO")]
        public int Codigo { get; set; }

        [Column("NOME")]
        [StringLength(50)]
        public string? Nome { get; set; }

        [Column("SITUACAO")]
        [StringLength(10)]
        public string? Situacao { get; set; }

        [Column("TELEFONE")]
        [StringLength(20)]
        public string? Telefone { get; set; }

        [Column("EMAIL")]
        [StringLength(50)]
        public string? Email { get; set; }

        [Column("LIMITECREDITOCLIENTE", TypeName = "Decimal(11,2)")]
        public decimal? LimiteCreditoCliente { get; set; }

        [Column("DATAVENCIMENTO")]
        public int? DataVencimento { get; set; }

        [Column("STRINGLIVRE01_20")]
        [StringLength(20)]
        public string? StringLivre01_20 { get; set; }

        [Column("STRINGLIVRE02_20")]
        [StringLength(20)]
        public string? StringLivre02_20 { get; set; }

        [Column("STRINGLIVRE03_50")]
        [StringLength(50)]
        public string? StringLivre03_50 { get; set; }

        [Column("STRINGLIVRE04_50")]
        [StringLength(50)]
        public string? StringLivre04_50 { get; set; }

        [Column("LONGLIVRE01")]
        public int? LongLivre01 { get; set; }

        [Column("LONGLIVRE02")]
        public int? LongLivre02 { get; set; }

        [Column("LONGLIVRE03")]
        public int? LongLivre03 { get; set; }

        [Column("LONGLIVRE04")]
        public int? LongLivre04 { get; set; }

        [Column("DECIMALLIVRE01_02", TypeName = "Decimal(11,2)")]
        public decimal? DecimalLivre01_02 { get; set; }

        [Column("DECIMALLIVRE02_02", TypeName = "Decimal(11,2)")]
        public decimal? DecimalLivre02_02 { get; set; }

        [Column("DECIMALLIVRE03_03", TypeName = "Decimal(11,3)")]
        public decimal? DecimalLivre03_03 { get; set; }

        [Column("DECIMALLIVRE04_03", TypeName = "Decimal(11,3)")]
        public decimal? DecimalLivre04_03 { get; set; }

        [Column("BYTELIVRE01")]
        public byte? ByteLivre01 { get; set; }

        [Column("BYTELIVRE02")]
        public byte? ByteLivre02 { get; set; }

        [Column("BYTELIVRE03")]
        public byte? ByteLivre03 { get; set; }

        [Column("BYTELIVRE04")]
        public byte? ByteLivre04 { get; set; }

        [Column("HabilitaEnvioEmail")]
        public byte? HabilitaEnvioEmail { get; set; }

        [Column("NomeExibicao")]
        [StringLength(60)]
        public string? NomeExibicao { get; set; }

        [Column("ServidorSMTP")]
        [StringLength(70)]
        public string? ServidorSMTP { get; set; }

        [Column("UsuarioEmail")]
        [StringLength(50)]
        public string? UsuarioEmail { get; set; }

        [Column("SenhaEmail")]
        [StringLength(100)]
        public string? SenhaEmail { get; set; }

        [Column("Assinatura")]
        [StringLength(3000)]
        public string? Assinatura { get; set; }

        [Column("Porta")]
        public int? Porta { get; set; }

        [Column("SegurancaSSL")]
        public byte? SegurancaSSL { get; set; }

        [Column("ConfirmacaoLeitura")]
        public byte? ConfirmacaoLeitura { get; set; }

        [Column("CaminhoImagemAssinatura")]
        [StringLength(255)]
        public string? CaminhoImagemAssinatura { get; set; }
    }
}
