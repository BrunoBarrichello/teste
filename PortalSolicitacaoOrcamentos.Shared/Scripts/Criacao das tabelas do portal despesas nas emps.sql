DECLARE @dbName NVARCHAR(128);
DECLARE @sql NVARCHAR(MAX);
DECLARE @createTables NVARCHAR(MAX);

-- Script de criação das tabelas (com aspas simples duplicadas para escapar)
SET @createTables = N'
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = ''DetalhamentoCustoPortalSolicitacaoOrcamentos'' AND xtype = ''U'')
BEGIN
    CREATE TABLE DetalhamentoCustoPortalSolicitacaoOrcamentos (
        ID INT PRIMARY KEY,
        NumeroRelatorio INT NULL,
        SequenciaRelatorio INT NULL,
        SequenciaAlimentacao INT NULL,
        ValorDespesa DECIMAL(18, 2) NOT NULL,
        Descricao NVARCHAR(MAX) NULL,
        DataDespesa INT NOT NULL,
        DataLancto INT NOT NULL,
        HoraLancto INT NOT NULL,
        CodigoTecnicoLancto INT NOT NULL
    );
END;

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = ''GestoresDespesasViagem'' AND xtype = ''U'')
BEGIN
    CREATE TABLE GestoresDespesasViagem (
        ID INT NOT NULL,
        CodigoUsuarioTIDSCI INT NOT NULL,
        PRIMARY KEY (ID, CodigoUsuarioTIDSCI)
    );
END;

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = ''GestoresDespesasViagemFaixaAutonomia'' AND xtype = ''U'')
BEGIN
    CREATE TABLE GestoresDespesasViagemFaixaAutonomia (
        ID INT PRIMARY KEY,
        CodigoGestorDespesas INT NOT NULL,
        CodigoTipoDespesa INT NOT NULL,
        FaixaValorAprovacaoInicial DECIMAL(18, 2) NOT NULL,
        FaixaValorAprovacaoFinal DECIMAL(18, 2) NOT NULL
    );
END;

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = ''TecnicosCamapnhasGestorResponsavel'' AND xtype = ''U'')
BEGIN
    CREATE TABLE TecnicosCamapnhasGestorResponsavel (
        CodigoGestor INT NOT NULL,
        CodigoTecnico INT NOT NULL,
        PRIMARY KEY (CodigoGestor, CodigoTecnico)
    );
END;

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = ''DespesasViagemComplementosEspecificos'' AND xtype = ''U'')
BEGIN
    CREATE TABLE DespesasViagemComplementosEspecificos (
        ID INT PRIMARY KEY,
        CodigoTecnico INT NOT NULL,
        CodigoTipoDespesa INT NOT NULL,
        LimiteGasto DECIMAL(18, 2) NOT NULL,
        ExibePortal BIT NOT NULL,
        QuantidadeDiaria INT NOT NULL
    );
END;

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = ''DespesasViagemComplementosGerais'' AND xtype = ''U'')
BEGIN
    CREATE TABLE DespesasViagemComplementosGerais (
        ID INT PRIMARY KEY,
        CodigoTipoDespesa INT NOT NULL,
        LimiteGasto DECIMAL(18, 2) NOT NULL,
        ExibePortal BIT NOT NULL,
        QuantidadeDiaria INT NOT NULL
    );
END;
';

-- Cursor para iterar pelos bancos que começam com TID_EMP
DECLARE db_cursor CURSOR FOR
SELECT name
FROM sys.databases
WHERE name LIKE 'TID_EMP%';

OPEN db_cursor;
FETCH NEXT FROM db_cursor INTO @dbName;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = N'USE [' + @dbName + N'];' + CHAR(13) + CHAR(10) + @createTables;

    PRINT 'Executando em: ' + @dbName;
    EXEC sp_executesql @sql;

    FETCH NEXT FROM db_cursor INTO @dbName;
END;

CLOSE db_cursor;
DEALLOCATE db_cursor;
