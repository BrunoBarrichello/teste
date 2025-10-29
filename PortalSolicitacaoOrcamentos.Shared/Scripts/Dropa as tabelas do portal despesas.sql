DECLARE @dbName NVARCHAR(128);
DECLARE @sql NVARCHAR(MAX);
DECLARE @dropTables NVARCHAR(MAX);

SET @dropTables = N'
IF OBJECT_ID(''DetalhamentoCustoPortalSolicitacaoOrcamentos'', ''U'') IS NOT NULL DROP TABLE DetalhamentoCustoPortalSolicitacaoOrcamentos;
IF OBJECT_ID(''GestoresDespesasViagem'', ''U'') IS NOT NULL DROP TABLE GestoresDespesasViagem;
IF OBJECT_ID(''GestoresDespesasViagemFaixaAutonomia'', ''U'') IS NOT NULL DROP TABLE GestoresDespesasViagemFaixaAutonomia;
IF OBJECT_ID(''TecnicosCamapnhasGestorResponsavel'', ''U'') IS NOT NULL DROP TABLE TecnicosCamapnhasGestorResponsavel;
IF OBJECT_ID(''DespesasViagemComplementosEspecificos'', ''U'') IS NOT NULL DROP TABLE DespesasViagemComplementosEspecificos;
IF OBJECT_ID(''DespesasViagemComplementosGerais'', ''U'') IS NOT NULL DROP TABLE DespesasViagemComplementosGerais;
';

DECLARE db_cursor CURSOR FOR
SELECT name
FROM sys.databases
WHERE name LIKE 'TID_EMP%' AND state_desc = 'ONLINE';

OPEN db_cursor;
FETCH NEXT FROM db_cursor INTO @dbName;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = N'USE [' + @dbName + N'];
    PRINT ''-- Dropando tabelas no banco: ' + @dbName + ''';
    ' + @dropTables;

    EXEC sp_executesql @sql;

    FETCH NEXT FROM db_cursor INTO @dbName;
END;

CLOSE db_cursor;
DEALLOCATE db_cursor;
