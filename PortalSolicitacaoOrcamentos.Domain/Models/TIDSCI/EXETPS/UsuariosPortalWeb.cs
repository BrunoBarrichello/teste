using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS
{
    [Table("UsuariosPortalWeb")]
    public class UsuariosPortalWeb
    {
        [Key]
        [Column("CODIGO")]
        public int Codigo { get; set; }

        [Column("NOME")]
        [StringLength(100)]
        public string? Nome { get; set; }

        [Column("SITUACAO")]
        [StringLength(10)]
        public string? Situacao { get; set; }

        [Column("IDENTIFICACAO")]
        [StringLength(200)]
        public string? Identificacao { get; set; }

        [Column("SENHA")]
        [StringLength(1000)]
        public string? Senha { get; set; }

        [Column("CODIGOCLIENTE")]
        public int? CodigoCliente { get; set; }

        [Column("CLIENTENAOCADASTRADO")]
        public byte? ClienteNaoCadastrado { get; set; }

        [Column("USUARIOADMINISTRADOR")]
        public byte? UsuarioAdministrador { get; set; }

        [Column("LONGLIVRE1")]
        public int? LongLivre1 { get; set; }

        [Column("LONGLIVRE2")]
        public int? LongLivre2 { get; set; }

        [Column("LONGLIVRE3")]
        public int? LongLivre3 { get; set; }

        [Column("STRINGLIVRE1")]
        [StringLength(100)]
        public string? StringLivre1 { get; set; }

        [Column("STRINGLIVRE2")]
        [StringLength(100)]
        public string? StringLivre2 { get; set; }

        [Column("STRINGLIVRE3")]
        [StringLength(100)]
        public string? StringLivre3 { get; set; }

        [Column("DECIMALLIVRE1", TypeName = "Decimal(11,4)")]
        public decimal? DecimalLivre1 { get; set; }

        [Column("DECIMALLIVRE2", TypeName = "Decimal(11,4)")]
        public decimal? DecimalLivre2 { get; set; }

        [Column("DECIMALLIVRE3", TypeName = "Decimal(11,4)")]
        public decimal? DecimalLivre3 { get; set; }

        [Column("BYTELIVRE1")]
        public byte? ByteLivre1 { get; set; }

        [Column("BYTELIVRE2")]
        public byte? ByteLivre2 { get; set; }

        [Column("BYTELIVRE3")]
        public byte? ByteLivre3 { get; set; }

        [Column("StringLivre4")]
        [StringLength(100)]
        public string? StringLivre4 { get; set; }

        [Column("StringLivre5")]
        [StringLength(100)]
        public string? StringLivre5 { get; set; }

        [Column("StringLivre6")]
        [StringLength(100)]
        public string? StringLivre6 { get; set; }

        [Column("StringLivre7")]
        [StringLength(100)]
        public string? StringLivre7 { get; set; }

        [Column("StringLivre8")]
        [StringLength(100)]
        public string? StringLivre8 { get; set; }

        [Column("LongLivre4")]
        public int? LongLivre4 { get; set; }

        [Column("LongLivre5")]
        public int? LongLivre5 { get; set; }

        [Column("LongLivre6")]
        public int? LongLivre6 { get; set; }

        [Column("LongLivre7")]
        public int? LongLivre7 { get; set; }

        [Column("LongLivre8")]
        public int? LongLivre8 { get; set; }

        [Column("ByteLivre4")]
        public byte? ByteLivre4 { get; set; }

        [Column("ByteLivre5")]
        public byte? ByteLivre5 { get; set; }

        [Column("ByteLivre6")]
        public byte? ByteLivre6 { get; set; }

        [Column("ByteLivre7")]
        public byte? ByteLivre7 { get; set; }

        [Column("ByteLivre8")]
        public byte? ByteLivre8 { get; set; }

        [Column("DecimalLivre4", TypeName = "Decimal(10,4)")]
        public decimal? DecimalLivre4 { get; set; }

        [Column("DecimalLivre5", TypeName = "Decimal(10,4)")]
        public decimal? DecimalLivre5 { get; set; }

        [Column("DecimalLivre6", TypeName = "Decimal(10,4)")]
        public decimal? DecimalLivre6 { get; set; }

        [Column("DecimalLivre7", TypeName = "Decimal(10,4)")]
        public decimal? DecimalLivre7 { get; set; }

        [Column("DecimalLivre8", TypeName = "Decimal(10,4)")]
        public decimal? DecimalLivre8 { get; set; }

        public bool ValidaSenha(string senha) =>
            senha == Senha?.Trim();

        public bool ValidaUsuarioAtivo() =>
            (Situacao ?? "").Trim() == "Ativo";

        public bool ValidaUsuarioVinculado() =>
            (LongLivre3 ?? 0) != 0;
    }
}