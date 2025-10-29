using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS
{
    [Table("Empresas")]
    public class Empresas
    {
        /// <summary>
        ///Codigo da Empresa
        ///</summary>
        [Key]
        public int CodigoEmpresa { get; set; }
        /// <summary>
        ///Nome Fantasia; STRING(25)
        ///</summary>
        [MaxLength(25)]
        public string? NomeFantasia { get; set; }
        /// <summary>
        ///Razão Social do Cliente; STRING(60)
        ///</summary>
        [MaxLength(60)]
        public string? RazaoSocial { get; set; }
        /// <summary>
        ///Endereço; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? Endereco { get; set; }
        /// <summary>
        ///Número
        ///</summary>
        public int? Numero { get; set; }
        /// <summary>
        ///Cidade; STRING(25)
        ///</summary>
        [MaxLength(25)]
        public string? Cidade { get; set; }
        /// <summary>
        ///Bairro; STRING(60)
        ///</summary>
        [MaxLength(60)]
        public string? Bairro { get; set; }
        /// <summary>
        ///Unidade de Federação; STRING(2)
        ///</summary>
        [MaxLength(2)]
        public string? CodigoUF { get; set; }
        /// <summary>
        ///Cep; STRING(10)
        ///</summary>
        [MaxLength(10)]
        public string? Cep { get; set; }
        /// <summary>
        ///CGC; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? CGC { get; set; }
        /// <summary>
        ///Incrição Estadual; STRING(18)
        ///</summary>
        [MaxLength(18)]
        public string? InscEstadual { get; set; }
        /// <summary>
        ///Inscrição Municipal; STRING(10)
        ///</summary>
        [MaxLength(10)]
        public string? InscMunicipal { get; set; }
        /// <summary>
        ///Situação da Empresa; STRING(7)
        ///</summary>
        [MaxLength(7)]
        public string? Situacao { get; set; }
        /// <summary>
        ///Codigo TIDSoft
        ///</summary>
        public int? CodigoTIDSoft { get; set; }
        /// <summary>
        ///Controle de Liberação
        ///</summary>
        public int? ControleLiberacao { get; set; }
        /// <summary>
        ///Aliquota do ISS; DECIMAL(12,4)
        ///</summary>
        [Column(TypeName = "Decimal(12,4)")]
        public decimal? AliquotaISS { get; set; }
        /// <summary>
        ///DivideEstoque
        ///</summary>
        public byte? DivideEstoque_Velho { get; set; }
        /// <summary>
        ///Incidência de Serviços
        ///</summary>
        public byte? IncidenciaServicos { get; set; }
        /// <summary>
        ///Não Usa Impressora Matricial ECF
        ///</summary>
        public byte? NaoUsaImpressoraMatricialECF { get; set; }
        /// <summary>
        ///Empresa Caminho ECF; STRING(30)
        ///</summary>
        [MaxLength(30)]
        public string? EmpresaCaminhoECF { get; set; }
        /// <summary>
        ///Tipo da Empresa; STRING(30)
        ///</summary>
        [MaxLength(30)]
        public string? TipoEmpresa { get; set; }
        /// <summary>
        ///Setor de Atividade Padrão; STRING(30)
        ///</summary>
        [MaxLength(30)]
        public string? SetorAtividadePadrao { get; set; }
        /// <summary>
        ///Status da Emissão de NF-e; STRING(30)
        ///</summary>
        [MaxLength(30)]
        public string? StatusEmissaoNFe { get; set; }
        /// <summary>
        ///Limite de Prazo Médio p/ Trava do Faturamento
        ///</summary>
        public int? LimitePrazoMedio { get; set; }
        /// <summary>
        ///Sequência do Formulário de Contingência
        ///</summary>
        public int? SeqFormularioContge { get; set; }
        public int? AmbienteNFE { get; set; }
        /// <summary>
        ///Empresa que contém os parâmetros de Tributação da NF
        ///</summary>
        public int? EmpresaParametrosTributacao { get; set; }
        /// <summary>
        ///Limite de Valor de Venda p/ Trava do Faturamento; DECIMAL(10,2)
        ///</summary>
        [Column(TypeName = "Decimal(10,2)")]
        public decimal? LimiteValorVenda { get; set; }
        /// <summary>
        ///Aliquota do Simples ICMS; DECIMAL(15,4)
        ///</summary>
        [Column(TypeName = "Decimal(15,4)")]
        public decimal? AliquotaSimplesIcms { get; set; }
        /// <summary>
        ///Aliquota PIS; DECIMAL(10,2)
        ///</summary>
        [Column(TypeName = "Decimal(10,2)")]
        public decimal? AliqPIS { get; set; }
        /// <summary>
        ///Aliquota COFINS; DECIMAL(10,2)
        ///</summary>
        [Column(TypeName = "Decimal(10,2)")]
        public decimal? AliqCOFINS { get; set; }
        /// <summary>
        ///Classifica Dados no Histórico (Financeiro e Comercial)
        ///</summary>
        public byte? ClassificaHistoricoFinanceiroComercial { get; set; }
        /// <summary>
        ///Fica Caminho ECF
        ///</summary>
        public byte? FixaCaminhoECF { get; set; }
        /// <summary>
        ///Liberacao da Solicitação de Compra automatica
        ///</summary>
        public byte? LiberacaoAutomaticaSolicitacao { get; set; }
        /// <summary>
        ///Habilita Integração com Contabilidade
        ///</summary>
        public byte? HabilitaIntegracaoContabilidade { get; set; }
        /// <summary>
        ///Trava Liberação Comercial
        ///</summary>
        public byte? TravaLiberacaoComercial { get; set; }
        public byte? TravaClienteRepetido { get; set; }
        /// <summary>
        ///Seleciona Bairro do Cadastro
        ///</summary>
        public byte? SelecionaBairroCadastro { get; set; }
        /// <summary>
        ///Movimenta Estoque; STRING(3)
        ///</summary>
        [MaxLength(3)]
        public string? MovimentaEstoque { get; set; }
        public byte? LiberaLanctoBancarioDataAnterior { get; set; }
        public byte? LiberaLanctoCaixaDataAnterior { get; set; }
        /// <summary>
        ///Optante pelo Simples
        ///</summary>
        public byte? OptanteSimples { get; set; }
        /// <summary>
        ///Classifica Histórica Finaceiro Fornecedores
        ///</summary>
        public byte? ClassificaHistoricoFinanceiroFornecedores { get; set; }
        /// <summary>
        ///Usa Tabela de Compra e Venda
        ///</summary>
        public byte? UsaTabelaCV { get; set; }
        /// <summary>
        ///Tipo da Empresa de Acesso; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? TipoEmpresaAcesso { get; set; }
        /// <summary>
        ///Série da Nf eletronica; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? SerieNFEletronica { get; set; }
        /// <summary>
        ///STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? NomeDestinatarioNFE { get; set; }
        /// <summary>
        ///STRING(150)
        ///</summary>
        [MaxLength(150)]
        public string? EMailDestinatarioNFE { get; set; }
        /// <summary>
        ///Emissor de Nota Fiscal Eletrônica
        ///</summary>
        public byte? EmissorNotaFiscalEletronica { get; set; }
        /// <summary>
        ///Omite Informações do Logo na Danfe
        ///</summary>
        public byte? OmiteInformacaoLogoDanfe { get; set; }
        /// <summary>
        ///Divide Parametros Bancários
        ///</summary>
        public byte? DivideParametrosBancarios { get; set; }
        /// <summary>
        ///Várias Empresas no Grupo
        ///</summary>
        public byte? VariasEmpresasGrupo { get; set; }
        /// <summary>
        ///Divide Serviços da NF-e
        ///</summary>
        public byte? DivideServicoNFe { get; set; }
        /// <summary>
        ///Atualiza Estoque na Emissão da Nota Eletronica
        ///</summary>
        public byte? AtualizaEstoqueNFe { get; set; }
        /// <summary>
        ///Divide Parâmetros de Tributação NF por Empresa
        ///</summary>
        public byte? DivideParametrosTributacao { get; set; }
        /// <summary>
        ///Calculo Nota com Valores Rateado
        ///</summary>
        public byte? CalculoNotaValoresRateado { get; set; }
        /// <summary>
        ///Emissor do Sped Fiscal
        ///</summary>
        public byte? EmissorSpedFiscal { get; set; }
        /// <summary>
        ///Permite Aproveitamento de Crédito de ICMS na Classificação Fiscal
        ///</summary>
        public byte? AprovCreditoClassFiscal { get; set; }
        public int? InscricaoEstadualSubsTributaria { get; set; }
        /// <summary>
        ///Grava Bordero com o Número do Pedido
        ///</summary>
        public byte? GravaBorderoNrPedido { get; set; }
        /// <summary>
        ///Código do Contador
        ///</summary>
        public int? CodigoContador { get; set; }
        /// <summary>
        ///Regime Tributário
        ///</summary>
        public int? RegimeTributario { get; set; }
        /// <summary>
        ///Divide Crédito por Empresa
        ///</summary>
        public byte? DivideCreditoPorEmpresa { get; set; }
        /// <summary>
        ///Habilita Digitação do CPF ou CNPJ no Cupom
        ///</summary>
        public byte? HabilitaCPF_CNPJ_ECF { get; set; }
        /// <summary>
        ///Habilita 2 Linha de Descrição
        ///</summary>
        public byte? HabilitaDescricao2 { get; set; }
        /// <summary>
        ///STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? CaixaPostal { get; set; }
        public byte? UsaSSV { get; set; }
        /// <summary>
        ///Tipo de Impressão da Danfe; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? TipoImpressaoDanfe { get; set; }
        /// <summary>
        ///STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? CepCaixaPostal { get; set; }
        /// <summary>
        ///Divide o Custo por EMP
        ///</summary>
        public byte? DivideCusto { get; set; }
        /// <summary>
        ///Usa Calculo Custo Contábil
        ///</summary>
        public byte? UsaCalculoCustoContabil { get; set; }
        /// <summary>
        ///Tipo de Apuração da Empresa; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? TipoApuracaoEmpresa { get; set; }
        /// <summary>
        ///Obriga a Escolha da Empresa na NF Entrada
        ///</summary>
        public byte? ObrigaEscolhaEmpresaNFEntrada { get; set; }
        /// <summary>
        ///Libera a Atualização do Custo Composição
        ///</summary>
        public byte? LiberaAtualizacaoCustoComposicao { get; set; }
        /// <summary>
        ///Envia arquivo digital por E-Mail
        ///</summary>
        public byte? EnviaArquivoEMail { get; set; }
        /// <summary>
        ///Nome para Exibição; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? NomeExibicao { get; set; }
        /// <summary>
        ///Endereço de E-Mail; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? EMail { get; set; }
        /// <summary>
        ///Servidor SMTP; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? ServidorSMTP { get; set; }
        /// <summary>
        ///Nome de Usuário; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? Usuario { get; set; }
        /// <summary>
        ///Senha; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? Senha { get; set; }
        /// <summary>
        ///Porta
        ///</summary>
        public int? Porta { get; set; }
        /// <summary>
        ///ObrigaEscolhaLocalEntrega
        ///</summary>
        public byte? ByteLivre1 { get; set; }
        /// <summary>
        ///Obriga Centro Custo Almoxarifado
        ///</summary>
        public byte? ByteLivre2 { get; set; }
        /// <summary>
        ///LiberaAjusteClientes
        ///</summary>
        public byte? ByteLivre3 { get; set; }
        /// <summary>
        ///LiberaAjustesMateriais
        ///</summary>
        public byte? ByteLivre4 { get; set; }
        /// <summary>
        ///LiberaAjustesTributacao
        ///</summary>
        public byte? ByteLivre5 { get; set; }
        /// <summary>
        ///HabilitaCidadesNaRegiao
        ///</summary>
        public byte? ByteLivre6 { get; set; }
        /// <summary>
        ///HabilitaDadosPessoais
        ///</summary>
        public byte? ByteLivre7 { get; set; }
        /// <summary>
        ///Enviar e-mail automático NF-e
        ///</summary>
        public byte? ByteLivre8 { get; set; }
        /// <summary>
        ///Segurança SSL?
        ///</summary>
        public byte? ByteLivre9 { get; set; }
        /// <summary>
        ///HabilitaMultiCaixas
        ///</summary>
        public byte? ByteLivre10 { get; set; }
        /// <summary>
        ///ImportarPedidoCSV
        ///</summary>
        public byte? ByteLivre11 { get; set; }
        /// <summary>
        ///ServidorNuvem
        ///</summary>
        public byte? ByteLivre12 { get; set; }
        /// <summary>
        ///ControleParcelasCartao
        ///</summary>
        public byte? ByteLivre13 { get; set; }
        /// <summary>
        ///HabilitaContaPrevisaoFluxoCaixa
        ///</summary>
        public byte? ByteLivre14 { get; set; }
        /// <summary>
        ///DivideCadastrosDespesa
        ///</summary>
        public byte? ByteLivre15 { get; set; }
        /// <summary>
        ///DataLimiteLibAjusteCliente
        ///</summary>
        public int? LongLivre1 { get; set; }
        /// <summary>
        ///DataLimiteLibAjusteMateriais
        ///</summary>
        public int? LongLivre2 { get; set; }
        /// <summary>
        ///DataLimiteLibAjusteTributacao
        ///</summary>
        public int? LongLivre3 { get; set; }
        /// <summary>
        ///CodigoEmpresaCadastrosDespesa
        ///</summary>
        public int? LongLivre4 { get; set; }
        /// <summary>
        ///ParametrosFaturamento
        ///</summary>
        public int? LongLivre5 { get; set; }
        /// <summary>
        ///Horário de Verão
        ///</summary>
        public int? LongLivre6 { get; set; }
        /// <summary>
        ///EmpresaGravacaoXML
        ///</summary>
        public int? LongLivre7 { get; set; }
        /// <summary>
        ///CodigoExterno
        ///</summary>
        public int? LongLivre8 { get; set; }
        /// <summary>
        ///Tipo do Office; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? StringLivre1_20 { get; set; }
        /// <summary>
        ///RNTRC; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? StringLivre2_20 { get; set; }
        /// <summary>
        ///FinalidadeCliente; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre3_50 { get; set; }
        /// <summary>
        ///UsuarioLoginWebServices; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre4_50 { get; set; }
        /// <summary>
        ///SenhaLoginWebServices; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre5_50 { get; set; }
        /// <summary>
        ///MetodoSoapWebServices; STRING(80)
        ///</summary>
        [MaxLength(80)]
        public string? StringLivre6_80 { get; set; }
        /// <summary>
        ///EnderecoWebServices; STRING(255)
        ///</summary>
        [MaxLength(255)]
        public string? StringLivre7_80 { get; set; }
        /// <summary>
        ///SiglaUnidadeBelgoCercas; STRING(80)
        ///</summary>
        [MaxLength(80)]
        public string? StringLivre8_100 { get; set; }
        /// <summary>
        ///Caminho PAF DJSystem; STRING(80)
        ///</summary>
        [MaxLength(80)]
        public string? StringLivre9_100 { get; set; }
        /// <summary>
        ///CaminhoExpImpMobile; STRING(80)
        ///</summary>
        [MaxLength(80)]
        public string? StringLivre10_100 { get; set; }
        /// <summary>
        ///AliquotaCPP - Contribuição Patronal Previdenciária; DECIMAL(10,2)
        ///</summary>
        [Column(TypeName = "Decimal(10,2)")]
        public decimal? DecimalLivre1_2 { get; set; }
        /// <summary>
        ///CodigoDBMTruckWEB; DECIMAL(10,2)
        ///</summary>
        [Column(TypeName = "Decimal(10,2)")]
        public decimal? DecimalLivre2_2 { get; set; }
        /// <summary>
        ///AliquotaIBPT; DECIMAL(10,2)
        ///</summary>
        [Column(TypeName = "Decimal(10,2)")]
        public decimal? DecimalLivre3_2 { get; set; }
        /// <summary>
        ///AliquotaTotalSimples; DECIMAL(10,3)
        ///</summary>
        [Column(TypeName = "Decimal(10,3)")]
        public decimal? DecimalLivre4_3 { get; set; }
        /// <summary>
        ///Aliquota maxima para credito de COFINS. Acima disso sera adicionado no custo contabil; DECIMAL(10,3)
        ///</summary>
        [Column(TypeName = "Decimal(10,3)")]
        public decimal? DecimalLivre5_3 { get; set; }
        /// <summary>
        ///Escritório Globo
        ///</summary>
        public byte? ByteLivre16 { get; set; }
        /// <summary>
        ///LiberaCalculoSaldoRetroativoBco
        ///</summary>
        public byte? ByteLivre17 { get; set; }
        /// <summary>
        ///LancamentoMultiCaixa
        ///</summary>
        public byte? ByteLivre18 { get; set; }
        /// <summary>
        ///AumentaMenuSelecaoEmpresa
        ///</summary>
        public byte? ByteLivre19 { get; set; }
        /// <summary>
        ///CriaTAGEstimativaImpostos
        ///</summary>
        public byte? ByteLivre20 { get; set; }
        /// <summary>
        ///SomaCreditoSimplesNacionalTagImposto
        ///</summary>
        public byte? ByteLivre21 { get; set; }
        /// <summary>
        ///AtualizaCaixaSemFechar
        ///</summary>
        public byte? ByteLivre22 { get; set; }
        /// <summary>
        ///BelgoCercas
        ///</summary>
        public byte? ByteLivre23 { get; set; }
        /// <summary>
        ///CodigoUnidadeBelgoCercas
        ///</summary>
        public byte? ByteLivre24 { get; set; }
        /// <summary>
        ///Integra PAF DJSystem
        ///</summary>
        public byte? ByteLivre25 { get; set; }
        /// <summary>
        ///HabilitaLanctoDespesaAntecipada
        ///</summary>
        public byte? ByteLivre26 { get; set; }
        /// <summary>
        ///NaoConsideraECFFaturamento
        ///</summary>
        public byte? ByteLivre27 { get; set; }
        /// <summary>
        ///Tempo em Minutos para o Alerta do Correio de Pendencias, Agenda de Compromissos e Atividades Mensais
        ///</summary>
        public byte? ByteLivre28 { get; set; }
        /// <summary>
        ///IntegracaoTruckWEB
        ///</summary>
        public byte? ByteLivre29 { get; set; }
        /// <summary>
        ///EmissorMDFe
        ///</summary>
        public byte? ByteLivre30 { get; set; }
        /// <summary>
        ///Escritorio de Vendas SAP - GCDBA
        ///</summary>
        public int? LongLivre9 { get; set; }
        /// <summary>
        ///RNTRC
        ///</summary>
        public int? LongLivre10 { get; set; }
        /// <summary>
        ///CSTRING(8000)
        ///</summary>
        [MaxLength(8000)]
        public string? CertificadoDigital { get; set; }
        /// <summary>
        ///Finalidade da Empresa; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? Finalidade { get; set; }
        /// <summary>
        ///Nome do Depósito; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? NomeDeposito { get; set; }
        /// <summary>
        ///Localizacao do Estoque; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? LocalizacaoEstoque { get; set; }
        /// <summary>
        ///Caminho Parametro Estoque; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? CaminhoParametroEstoque { get; set; }
        /// <summary>
        ///TravaPedidoRepetidoRomaneio
        ///</summary>
        public byte? ByteLivre31 { get; set; }
        /// <summary>
        ///HabilitaSiglaAcessoHCL
        ///</summary>
        public byte? ByteLivre32 { get; set; }
        /// <summary>
        ///NaoFiltrarClienteArquivado
        ///</summary>
        public byte? ByteLivre33 { get; set; }
        /// <summary>
        ///Gera Número Aleatório Chave Acesso
        ///</summary>
        public byte? ByteLivre34 { get; set; }
        /// <summary>
        ///Empresa DBA
        ///</summary>
        public byte? ByteLivre35 { get; set; }
        /// <summary>
        ///Habilita Integração do CTe com ArcelorMittal
        ///</summary>
        public byte? ByteLivre36 { get; set; }
        /// <summary>
        ///Integra Balcão Caixa
        ///</summary>
        public byte? ByteLivre37 { get; set; }
        /// <summary>
        ///Não Baixa Título Balcão
        ///</summary>
        public byte? ByteLivre38 { get; set; }
        /// <summary>
        ///AvisaMaterialRepetidoNoPedido
        ///</summary>
        public byte? ByteLivre39 { get; set; }
        /// <summary>
        ///UtilizaCadFuncionariosRequisicoesAlmoxarif
        ///</summary>
        public byte? ByteLivre40 { get; set; }
        /// <summary>
        ///Nr de Seria impressora Fiscal; STRING(30)
        ///</summary>
        [MaxLength(30)]
        public string? NrSerieImpressora { get; set; }
        /// <summary>
        ///NrSerieImpressora2; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre11 { get; set; }
        /// <summary>
        ///Código Transportador ArcelorMittal; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre12 { get; set; }
        /// <summary>
        ///Caixa Integração; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre13 { get; set; }
        /// <summary>
        ///Empresa Dados FCI
        ///</summary>
        public int? LongLivre11 { get; set; }
        /// <summary>
        ///Código Tipo Lançamento Caixa
        ///</summary>
        public int? LongLivre12 { get; set; }
        /// <summary>
        ///Habilita Tabela Preço Cliente
        ///</summary>
        public int? LongLivre13 { get; set; }
        /// <summary>
        ///Habilita Cadastro Materiais FCI
        ///</summary>
        public byte? HabilitaCadastroFCI { get; set; }
        /// <summary>
        ///Caminho do Arquivo de Lote FCI; STRING(255)
        ///</summary>
        [MaxLength(255)]
        public string? CaminhoArquivoFCI { get; set; }
        /// <summary>
        ///Habilita o Aviso de Falta de Backup
        ///</summary>
        public byte? HabilitaAvisoFaltaBackup { get; set; }
        /// <summary>
        ///Quantidade de Dias Aviso Falta Backup
        ///</summary>
        public int? QtdeDiasAvisoFaltaBackup { get; set; }
        /// <summary>
        ///Siglas de Acesso Aviso Falta Backup; STRING(30)
        ///</summary>
        [MaxLength(30)]
        public string? SiglasAcessoAvisoFaltaBackup { get; set; }
        /// <summary>
        ///Enviar Email Aviso Falta backup
        ///</summary>
        public byte? EnviaEmailAvisoFaltaBackup { get; set; }
        /// <summary>
        ///Destinatário Email Aviso Falta Backup; STRING(255)
        ///</summary>
        [MaxLength(255)]
        public string? DestinatarioEmailAvisoFaltaBackup { get; set; }
        /// <summary>
        ///Tipos Venda Direta; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? TiposVendaDireta { get; set; }
        /// <summary>
        ///Clientes Venda Direta; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? ClientesVendaDireta { get; set; }
        /// <summary>
        ///Libera Gera Duplicatas na Empresa
        ///</summary>
        public int? LongLivre14 { get; set; }
        /// <summary>
        ///QtdeDiasVencimentoRevisaoCadastroCliente
        ///</summary>
        public int? LongLivre15 { get; set; }
        /// <summary>
        ///AmbienteNFCe
        ///</summary>
        public int? AmbienteNFCe { get; set; }
        /// <summary>
        ///CodigoCondPagtoNFCe
        ///</summary>
        public int? CodigoCondPagtoNFCe { get; set; }
        /// <summary>
        ///Vincula Cód. Material na Venda Serviço
        ///</summary>
        public byte? VinculaCodigoMaterialVendaServico { get; set; }
        /// <summary>
        ///IncluiIPITabelaPreco
        ///</summary>
        public byte? IncluiIPITabelaPreco { get; set; }
        /// <summary>
        ///UsaRateioComissao
        ///</summary>
        public byte? UsaRateioComissao { get; set; }
        /// <summary>
        ///ImprimeLoteNFe
        ///</summary>
        public byte? ImprimeLoteNFe { get; set; }
        /// <summary>
        ///FormaRateioComissao; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre14 { get; set; }
        /// <summary>
        ///NrSerieImpressora3; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre15 { get; set; }
        /// <summary>
        ///CodigoSegurancaNFCe; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre16 { get; set; }
        /// <summary>
        ///ConsultaQRCodeNFCeEstadual; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre17 { get; set; }
        /// <summary>
        ///SiteConsultaChaveEstadual; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre18 { get; set; }
        /// <summary>
        ///TipoNotaNFCe
        ///</summary>
        public int? TipoNotaNFCe { get; set; }
        /// <summary>
        ///ClienteNFCeSemCadastro
        ///</summary>
        public int? ClienteNFCeSemCadastro { get; set; }
        /// <summary>
        ///SerieNFCe
        ///</summary>
        public int? SerieNFCe { get; set; }
        /// <summary>
        ///Integração G11
        ///</summary>
        public byte? IntegracaoG11 { get; set; }
        /// <summary>
        ///Verificar Liberação Somente N.F. Faturamento
        ///</summary>
        public byte? VerificarLiberacaoSomenteNFFaturamento { get; set; }
        /// <summary>
        ///NaoConsideraMovEstoqueECFnaAuditoria
        ///</summary>
        public byte? NaoConsideraMovEstoqueECFnaAuditoria { get; set; }
        /// <summary>
        ///TravaFaturamentoRevisaoCadastroClienteVencida
        ///</summary>
        public byte? TravaFaturamentoRevisaoCadastroClienteVencida { get; set; }
        /// <summary>
        ///EmissorNFCe
        ///</summary>
        public byte? EmissorNFCe { get; set; }
        /// <summary>
        ///BloquearTipoControleEmpresa
        ///</summary>
        public byte? BloquearTipoControleEmpresa { get; set; }
        /// <summary>
        ///TipoImpressaoNFCe; STRING(30)
        ///</summary>
        [MaxLength(30)]
        public string? TipoImpressaoNFCe { get; set; }
        /// <summary>
        ///StatusNFCe; STRING(30)
        ///</summary>
        [MaxLength(30)]
        public string? StatusNFCe { get; set; }
        /// <summary>
        ///IdCodigoSegurancaNFCe
        ///</summary>
        public int? LongLivre21 { get; set; }
        /// <summary>
        ///Código Integração Contábil Drogal
        ///</summary>
        public int? LongLivre22 { get; set; }
        /// <summary>
        ///Qtde Dias Vencimento Revisão Cadastro Fornecedor
        ///</summary>
        public int? LongLivre23 { get; set; }
        /// <summary>
        ///Transfere NF Entrada em Lote
        ///</summary>
        public byte? TransfereNFEntradaLote { get; set; }
        /// <summary>
        ///Integração Gatec
        ///</summary>
        public byte? IntegracaoGatec { get; set; }
        /// <summary>
        ///Imprime Danfe em Lote
        ///</summary>
        public byte? ImprimeDanfeLote { get; set; }
        /// <summary>
        ///Transmite Nota Fiscal Serviço P/ WebService
        ///</summary>
        public byte? TransmiteNotaFiscalServicoWebService { get; set; }
        /// <summary>
        ///Habilita Código Específico Material Cliente
        ///</summary>
        public byte? HabilitaCodigoEspecificoMaterialCliente { get; set; }
        /// <summary>
        ///PercLeiTranspSimples; DECIMAL(11,2)
        ///</summary>
        [Column(TypeName = "Decimal(11,2)")]
        public decimal? DecimalLivre6_2 { get; set; }
        /// <summary>
        ///DECIMAL(11,2)
        ///</summary>
        [Column(TypeName = "Decimal(11,2)")]
        public decimal? DecimalLivre7_2 { get; set; }
        /// <summary>
        ///TipoNFVendaEntregaFutura_MAE; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? StringLivre21_20 { get; set; }
        /// <summary>
        ///TipoNFVendaEntrega_FILHA; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? StringLivre22_20 { get; set; }
        /// <summary>
        ///CodigoSegurancaNFCe; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre23_50 { get; set; }
        /// <summary>
        ///Tipos de NF para Integração com SAP; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre24_50 { get; set; }
        /// <summary>
        ///Habilita Montagem de CTE por XML;
        ///</summary>
        public byte? HabilitaMontagemCTEXML { get; set; }
        /// <summary>
        ///EmpTabelasProducao
        ///</summary>
        public int? LongLivre24 { get; set; }
        /// <summary>
        ///Data Implantação Caixa Novo
        ///</summary>
        public int? LongLivre25 { get; set; }
        /// <summary>
        ///AmbienteMDFE
        ///</summary>
        public int? LongLivre26 { get; set; }
        /// <summary>
        ///HabilitaComposicaoMaoObra
        ///</summary>
        public byte? HabilitaComposicaoMaoObra { get; set; }
        /// <summary>
        ///ClassificarHistoricoComercialSomenteVendedor
        ///</summary>
        public byte? ClassificarHistoricoComercialSomenteVendedor { get; set; }
        /// <summary>
        ///Exige Aprovação da Cotação
        ///</summary>
        public byte? ExigeAprovacaoCotacao { get; set; }
        /// <summary>
        ///Confirmação de Leitura ?
        ///</summary>
        public byte? ConfirmacaoLeitura { get; set; }
        /// <summary>
        ///DivideTabelaProducao
        ///</summary>
        public byte? ByteLivre59 { get; set; }
        /// <summary>
        ///Habilita Opções de Emissor de CT-E
        ///</summary>
        public int? ByteLivre60 { get; set; }
        /// <summary>
        ///VinculaCentroDespesaCentroCustos
        ///</summary>
        public int? ByteLivre61 { get; set; }
        /// <summary>
        ///HabilitaMultiplosLotesItemVenda
        ///</summary>
        public int? ByteLivre62 { get; set; }
        /// <summary>
        ///Divide Ficha Produção Por Segmento
        ///</summary>
        public byte? ByteLivre63 { get; set; }
        /// <summary>
        ///NaoChecaQtdeNFEntradaComPedidoCompra
        ///</summary>
        public byte? ByteLivre64 { get; set; }
        /// <summary>
        ///HabilitaBoletoTIDSoftware
        ///</summary>
        public byte? ByteLivre65 { get; set; }
        /// <summary>
        ///HabilitaSiglaAcessoHFF
        ///</summary>
        public byte? ByteLivre66 { get; set; }
        /// <summary>
        ///Nome exibição para envio de e-mail; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre25_50 { get; set; }
        /// <summary>
        ///CaminhoCSVCotacaoCompra; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre26_100 { get; set; }
        /// <summary>
        ///Usuarios Permitidos p/ Lancto Retroativo de Estoque; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre27_100 { get; set; }
        /// <summary>
        ///Habilita Vínculo de Título no Cheque
        ///</summary>
        public byte? HabilitaVinculoTituloCheque { get; set; }
        /// <summary>
        ///Versão da NF-e; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? StringLivre28_20 { get; set; }
        /// <summary>
        ///STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? StringLivre29_20 { get; set; }
        /// <summary>
        ///Habilita Remessa Boleto Cliente (Email)
        ///</summary>
        public int? ByteLivre67 { get; set; }
        /// <summary>
        ///Libera Vinculo Solicitação ao Pedido Compra sem Cotação
        ///</summary>
        public int? ByteLivre68 { get; set; }
        /// <summary>
        ///Usa Conta Corrente (Novo)
        ///</summary>
        public int? ByteLivre69 { get; set; }
        /// <summary>
        ///Habilita Alterar/Excluir Duplicatas
        ///</summary>
        public int? ByteLivre70 { get; set; }
        /// <summary>
        ///Habilita Revisão do Cadastro de Fornecedores
        ///</summary>
        public int? ByteLivre71 { get; set; }
        /// <summary>
        ///Habilita Integração com Software Belgo Pronto
        ///</summary>
        public int? ByteLivre72 { get; set; }
        /// <summary>
        ///FiltraIndividualmenteVendedorAcessoRCF
        ///</summary>
        public int? ByteLivre73 { get; set; }
        /// <summary>
        ///Habilita Acesso Empresa Por Sigla
        ///</summary>
        public int? ByteLivre74 { get; set; }
        /// <summary>
        ///Segurança TLS?
        ///</summary>
        public int? ByteLivre75 { get; set; }
        /// <summary>
        ///UsaDivisaoCreditoClientes
        ///</summary>
        public int? ByteLivre76 { get; set; }
        /// <summary>
        ///TipoEmitenteMDFE
        ///</summary>
        public int? LongLivre27 { get; set; }
        /// <summary>
        ///Alíquota ICMS Interna; DECIMAL(11,2)
        ///</summary>
        [Column(TypeName = "Decimal(11,2)")]
        public decimal? DecimalLivre8_2 { get; set; }
        /// <summary>
        ///Valor Mínimo Parcela Supplier; DECIMAL(11,2)
        ///</summary>
        [Column(TypeName = "Decimal(11,2)")]
        public decimal? DecimalLivre9_2 { get; set; }
        /// <summary>
        ///DECIMAL(11,2)
        ///</summary>
        [Column(TypeName = "Decimal(11,2)")]
        public decimal? DecimalLivre10_2 { get; set; }
        /// <summary>
        ///DECIMAL(11,2)
        ///</summary>
        [Column(TypeName = "Decimal(11,2)")]
        public decimal? DecimalLivre11_2 { get; set; }
        /// <summary>
        ///SerieMDFE
        ///</summary>
        public int? LongLivre28 { get; set; }
        /// <summary>
        ///SituacaoEmissaoMDFE
        ///</summary>
        public int? LongLivre29 { get; set; }
        /// <summary>
        ///CodigoMaterialImportacaoCTe
        ///</summary>
        public int? LongLivre30 { get; set; }
        /// <summary>
        ///Divide Caixa por EMP
        ///</summary>
        public byte? ByteLivre77 { get; set; }
        /// <summary>
        ///Emissor SAT
        ///</summary>
        public byte? ByteLivre78 { get; set; }
        /// <summary>
        ///IntegraLanctoCreditoClientesContabilidade
        ///</summary>
        public byte? ByteLivre79 { get; set; }
        /// <summary>
        ///Divide Tipo Material por Empresa
        ///</summary>
        public byte? ByteLivre80 { get; set; }
        /// <summary>
        ///Omite links no Envio Emai
        ///</summary>
        public byte? ByteLivre81 { get; set; }
        /// <summary>
        ///Soma Valor IPI no Custo Contabil
        ///</summary>
        public byte? ByteLivre82 { get; set; }
        /// <summary>
        ///CertificadoA3Nuvem
        ///</summary>
        public byte? ByteLivre83 { get; set; }
        /// <summary>
        ///Integracao EDI Frete Brasil
        ///</summary>
        public byte? ByteLivre84 { get; set; }
        /// <summary>
        ///GeraPDFBoletoTID
        ///</summary>
        public byte? ByteLivre85 { get; set; }
        /// <summary>
        ///Libera Ajuste Fornecedor
        ///</summary>
        public byte? ByteLivre86 { get; set; }
        /// <summary>
        ///TipoEstornoCancelamentoPosicaoPagamento; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre30_50 { get; set; }
        /// <summary>
        ///Consulta QRCodeMFDe Estadual; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre31_50 { get; set; }
        /// <summary>
        ///ControlaFechamentoDespesaMesReferencia
        ///</summary>
        public byte? ByteLivre87 { get; set; }
        /// <summary>
        ///Habilita Inclusão Automática do Código de Barras
        ///</summary>
        public byte? ByteLivre88 { get; set; }
        /// <summary>
        ///Obriga Centro de Despesa Almoxarifado
        ///</summary>
        public byte? ByteLivre89 { get; set; }
        /// <summary>
        ///Habilita Controle na Mesma Empresa Matriz/Filial
        ///</summary>
        public byte? ByteLivre90 { get; set; }
        /// <summary>
        ///Data Limite Liberação Ajuste Fornecedor
        ///</summary>
        public int? LongLivre31 { get; set; }
        /// <summary>
        ///Empresa Sequência Única Pedido Venda
        ///</summary>
        public int? LongLivre32 { get; set; }
        /// <summary>
        ///Data Implantação Conciliação Bancária Nova
        ///</summary>
        public int? LongLivre33 { get; set; }
        /// <summary>
        ///Codigo da Empresa de Cadastro de RH
        ///</summary>
        public int? LongLivre34 { get; set; }
        /// <summary>
        ///AmbienteCTe
        ///</summary>
        public int? LongLivre35 { get; set; }
        /// <summary>
        ///Habilita Borderô de Devolução
        ///</summary>
        public byte? HabilitaBorderoDevolucao { get; set; }
        /// <summary>
        ///Habilita Pré Visualização Danfe
        ///</summary>
        public byte? HabilitaPreVisualizacaoDanfe { get; set; }
        /// <summary>
        ///Testa NSU Repetido de Parcela decartao
        ///</summary>
        public byte? ByteLivre91 { get; set; }
        /// <summary>
        ///Habilita Conversão de Unidades
        ///</summary>
        public byte? ByteLivre92 { get; set; }
        /// <summary>
        ///Habilita Aliquota do Simples por CFOP
        ///</summary>
        public byte? ByteLivre93 { get; set; }
        /// <summary>
        ///Habilita Envio Boleto (TID) E-Mail
        ///</summary>
        public byte? ByteLivre94 { get; set; }
        /// <summary>
        ///Habilita Atualizador Custo (excel/compras)
        ///</summary>
        public byte? ByteLivre95 { get; set; }
        /// <summary>
        ///Habilita Atalho no Menu
        ///</summary>
        public byte? ByteLivre96 { get; set; }
        /// <summary>
        ///Habilita Custo Venda
        ///</summary>
        public byte? ByteLivre97 { get; set; }
        /// <summary>
        ///Novo cálculo estoque comprometido
        ///</summary>
        public byte? ByteLivre98 { get; set; }
        /// <summary>
        ///Obriga Inclusão Pedido de Venda como Orçamento
        ///</summary>
        public byte? ByteLivre99 { get; set; }
        /// <summary>
        ///Filtra Vendedor no Pedido de Venda (Acesso MPV)
        ///</summary>
        public byte? ByteLivre100 { get; set; }
        /// <summary>
        ///IdCodigoSegurancaCTe
        ///</summary>
        public int? LongLivre36 { get; set; }
        /// <summary>
        ///IdCodigoSegurancaMDFe
        ///</summary>
        public int? LongLivre37 { get; set; }
        /// <summary>
        ///Ambiente Integração CIOT
        ///</summary>
        public int? LongLivre38 { get; set; }
        /// <summary>
        ///Quantidade de Dias Expira Link de Pagamento
        ///</summary>
        public int? LongLivre39 { get; set; }
        /// <summary>
        ///DECIMAL(12,3)
        ///</summary>
        [Column(TypeName = "Decimal(12,3)")]
        public decimal? DecimalLivre12_3 { get; set; }
        /// <summary>
        ///DECIMAL(12,3)
        ///</summary>
        [Column(TypeName = "Decimal(12,3)")]
        public decimal? DecimalLivre13_3 { get; set; }
        /// <summary>
        ///DECIMAL(12,3)
        ///</summary>
        [Column(TypeName = "Decimal(12,3)")]
        public decimal? DecimalLivre14_3 { get; set; }
        /// <summary>
        ///Versão da Impressão; STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? StringLivre32_20 { get; set; }
        /// <summary>
        ///CodigoSegurancaCTe; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre33_50 { get; set; }
        /// <summary>
        ///Razão Social para NFe; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre34_100 { get; set; }
        public byte? ObservacaoDANFEPadrao { get; set; }
        public byte? HabilitaForcaPesoLiquido { get; set; }
        public byte? HabilitaForcaPerfil { get; set; }
        /// <summary>
        ///Habilita Testa Liberação Orçamento
        ///</summary>
        public byte? ByteLivre101 { get; set; }
        /// <summary>
        ///habilita ferramenta ativa/inativa material
        ///</summary>
        public byte? ByteLivre102 { get; set; }
        /// <summary>
        ///Habilita Lancto Retroativo de Estoque
        ///</summary>
        public byte? ByteLivre103 { get; set; }
        /// <summary>
        ///Habilita Lançto Manual Bloco K
        ///</summary>
        public byte? ByteLivre104 { get; set; }
        /// <summary>
        ///Divide Cadastro RH por empresa
        ///</summary>
        public byte? ByteLivre105 { get; set; }
        /// <summary>
        ///Gera E-ressarcimento
        ///</summary>
        public byte? ByteLivre106 { get; set; }
        /// <summary>
        ///IntegracaoTiddfe - NFe
        ///</summary>
        public byte? ByteLivre107 { get; set; }
        /// <summary>
        ///Inclui Informações do Responsável Técnico no XML da NFE
        ///</summary>
        public byte? ByteLivre108 { get; set; }
        /// <summary>
        ///Habilita Bordero de Instrução (CONEXBCO)
        ///</summary>
        public byte? ByteLivre109 { get; set; }
        /// <summary>
        ///Habilita Relatórios SQL
        ///</summary>
        public byte? ByteLivre110 { get; set; }
        /// <summary>
        ///UrlWebServiceTIDDFE; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre35_50 { get; set; }
        /// <summary>
        ///UsuarioWebServiceTIDDFE; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre36_50 { get; set; }
        /// <summary>
        ///SenhaWebServiceTIDDFE; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre37_50 { get; set; }
        /// <summary>
        ///STRING(3000)
        ///</summary>
        [MaxLength(3000)]
        public string? CorpoEmail { get; set; }
        /// <summary>
        ///Gera Registros 88STES e 88STITNF
        ///</summary>
        public byte? ByteLivre111 { get; set; }
        /// <summary>
        ///Habilita Visualização/Impressão Boleto TID
        ///</summary>
        public byte? ByteLivre112 { get; set; }
        /// <summary>
        ///Importa Dados Linha Faturamento no Serviço
        ///</summary>
        public byte? ByteLivre113 { get; set; }
        /// <summary>
        ///Habilita CNAE Específico
        ///</summary>
        public byte? ByteLivre114 { get; set; }
        /// <summary>
        ///Integra Fase PRDROTE com remessa ind. item venda
        ///</summary>
        public byte? ByteLivre115 { get; set; }
        /// <summary>
        ///Inclui Informações Técnicas no XML do Manifesto
        ///</summary>
        public byte? ByteLivre116 { get; set; }
        /// <summary>
        ///Inclui Informações Técnicas no XML do CTE
        ///</summary>
        public byte? ByteLivre117 { get; set; }
        /// <summary>
        ///STRING(255)
        ///</summary>
        [MaxLength(255)]
        public string? CaminhoIntegracaoRetornoIndustrializacaoSAP { get; set; }
        /// <summary>
        ///ConsultaQRCodeCTeEstadual; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre38_100 { get; set; }
        /// <summary>
        ///CodigoSegurancaMDFe; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre39_50 { get; set; }
        /// <summary>
        ///Valida NCM do XML da Nota Fiscal de Entrada
        ///</summary>
        public byte? ValidaNCMXMLNotaFiscalEntrada { get; set; }
        /// <summary>
        ///Tipo - Parâmetros de Fornecedores; STRING(50)
        ///</summary>
        [MaxLength(50)]
        public string? StringLivre40_50 { get; set; }
        /// <summary>
        ///STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre41_100 { get; set; }
        /// <summary>
        ///Usuário CIOT; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre42_100 { get; set; }
        /// <summary>
        ///Último NSU NF-e
        ///</summary>
        public int? LongLivre40 { get; set; }
        /// <summary>
        ///Data Retorno Consumo Indevido
        ///</summary>
        public int? LongLivre41 { get; set; }
        /// <summary>
        ///Importa Vendas Duplicatas Balcão
        ///</summary>
        public byte? ByteLivre118 { get; set; }
        /// <summary>
        ///Usa Classificação Fiscal Vegetal no Material
        ///</summary>
        public byte? ByteLivre119 { get; set; }
        /// <summary>
        ///Permitir Alterar Pedido Compra Com Nota
        ///</summary>
        public byte? ByteLivre120 { get; set; }
        /// <summary>
        ///Não exibe empresa almoxarifado/logar automaticamente
        ///</summary>
        public byte? ByteLivre121 { get; set; }
        /// <summary>
        ///DividePorEMPMontagemTribEntrada
        ///</summary>
        public byte? ByteLivre122 { get; set; }
        /// <summary>
        ///Não Desconta NF Devolução nas Consultas Gerenciais
        ///</summary>
        public byte? ByteLivre123 { get; set; }
        public byte? TrabalhaOpcionaisComposicao { get; set; }
        public byte? DividePlanejamentoDespesa { get; set; }
        public byte? HabilitaComplementoEnderecoCliente { get; set; }
        /// <summary>
        ///Não Permite Lancto Direto na Conciliação Bancária (Nova)
        ///</summary>
        public byte? ByteLivre124 { get; set; }
        /// <summary>
        ///ForcaOrigemMaterialPedidoVenda
        ///</summary>
        public byte? ByteLivre125 { get; set; }
        /// <summary>
        ///Hora Retorno Consumo Indevido
        ///</summary>
        public int? LongLivre42 { get; set; }
        /// <summary>
        ///Status Retorno Consumo Indevido
        ///</summary>
        public int? LongLivre43 { get; set; }
        public int? LongLivre44 { get; set; }
        /// <summary>
        ///Senha CIOT; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre43_100 { get; set; }
        /// <summary>
        ///Nome da Empresa Venda Balcao NOVO; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre44_100 { get; set; }
        /// <summary>
        ///Caminho pasta averbaçao; STRING(150)
        ///</summary>
        [MaxLength(150)]
        public string? StringLivre45_150 { get; set; }
        public byte? AtualizaEstoqueCustoPedidoCompraNFEntradaLote { get; set; }
        /// <summary>
        ///Habilita Agrupamento Solicitações
        ///</summary>
        public byte? ByteLivre126 { get; set; }
        /// <summary>
        ///Libera Solicitação Compra Centro Custo
        ///</summary>
        public byte? ByteLivre127 { get; set; }
        /// <summary>
        ///Habilita Portal de Clientes TIDSCI
        ///</summary>
        public byte? ByteLivre128 { get; set; }
        /// <summary>
        ///Integração CIOT
        ///</summary>
        public byte? ByteLivre129 { get; set; }
        /// <summary>
        ///Integração Tiddfe - MDFe
        ///</summary>
        public byte? ByteLivre130 { get; set; }
        /// <summary>
        ///Habilita Mensagem Segurança Corpo Email Remessa de Boletos
        ///</summary>
        public byte? ByteLivre131 { get; set; }
        /// <summary>
        ///Habilita Venda Balcao NOVO
        ///</summary>
        public byte? ByteLivre132 { get; set; }
        /// <summary>
        ///Integração Tiddfe - CTe
        ///</summary>
        public byte? ByteLivre133 { get; set; }
        /// <summary>
        ///Habilita Vinculo do Borderô ao Grupo Econômico e da Renegociação ao Grupo Economico'
        ///</summary>
        public byte? ByteLivre134 { get; set; }
        /// <summary>
        ///Não permitir faturamento de pedidos com tipo Faturamento marcado
        ///</summary>
        public byte? ByteLivre135 { get; set; }
        /// <summary>
        ///Login Integrador Cielo (Link de Pagamento); STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre46 { get; set; }
        /// <summary>
        ///Senha Integrador Cielo (Link de Pagamento); STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre47 { get; set; }
        /// <summary>
        ///Usuário Guardian WEB; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre48 { get; set; }
        /// <summary>
        ///Senha Guardian WEB; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre49 { get; set; }
        /// <summary>
        ///Usa Relatório CSharp
        ///</summary>
        public byte? ByteLivre136 { get; set; }
        /// <summary>
        ///Loja Redetem
        ///</summary>
        public byte? ByteLivre137 { get; set; }
        /// <summary>
        ///Senha Integração TID TEF; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre50 { get; set; }
        /// <summary>
        ///Nome Exibição Menu Sistema; STRING(100)
        ///</summary>
        [MaxLength(100)]
        public string? StringLivre51 { get; set; }
        /// <summary>
        ///Último NSU CT-e
        ///</summary>
        public int? LongLivre45 { get; set; }
        /// <summary>
        ///Bloquear Transmissão NFe
        ///</summary>
        public byte? ByteLivre138 { get; set; }
        /// <summary>
        ///Retorno Consumo Indevido
        ///</summary>
        public byte? ByteLivre139 { get; set; }
        /// <summary>
        ///DivideTabelasINDEXTPorEMP
        ///</summary>
        public byte? ByteLivre140 { get; set; }
        /// <summary>
        ///STRING(150)
        ///</summary>
        [MaxLength(150)]
        public string? StringLivre52 { get; set; }
        /// <summary>
        ///STRING(150)
        ///</summary>
        [MaxLength(150)]
        public string? StringLivre53 { get; set; }
        /// <summary>
        ///STRING(150)
        ///</summary>
        [MaxLength(150)]
        public string? StringLivre54 { get; set; }
        /// <summary>
        ///Não Considerar Estoque Disponível
        ///</summary>
        public byte? ByteLivre141 { get; set; }
        /// <summary>
        ///Data Retorno Consumo Indevido CTE
        ///</summary>
        public int? LongLivre46 { get; set; }
        /// <summary>
        ///Hora Retorno Consumo Indevido CTE
        ///</summary>
        public int? LongLivre47 { get; set; }
        /// <summary>
        ///Status Retorno Consumo Indevido CTE
        ///</summary>
        public int? LongLivre48 { get; set; }
        public int? LongLivre49 { get; set; }
        /// <summary>
        ///Retorno Consumo Indevido CTE
        ///</summary>
        public byte? ByteLivre142 { get; set; }
        /// <summary>
        ///Habilita Execucao CSharp Nova
        ///</summary>
        public byte? ByteLivre143 { get; set; }
        /// <summary>
        ///Habilita Logs Execucao Csharp Nova
        ///</summary>
        public byte? ByteLivre144 { get; set; }
        public byte? ByteLivre145 { get; set; }
        public byte? ByteLivre146 { get; set; }
        /// <summary>
        ///STRING(255)
        ///</summary>
        [MaxLength(255)]
        public string? ClientIdMSAL { get; set; }
        /// <summary>
        ///STRING(255)
        ///</summary>
        [MaxLength(255)]
        public string? TenantMSAL { get; set; }
        /// <summary>
        ///STRING(255)
        ///</summary>
        [MaxLength(255)]
        public string? SecretMSAL { get; set; }
        public byte? UsaMsalAuthEnvioEmail { get; set; }
        /// <summary>
        ///STRING(20)
        ///</summary>
        [MaxLength(20)]
        public string? StringLivre56 { get; set; }
        public byte? ByteLivre147 { get; set; }
        public int? LongLivre50 { get; set; }
        public int? LongLivre51 { get; set; }
        public int? LongLivre52 { get; set; }
        public int? LongLivre53 { get; set; }
    }

}
