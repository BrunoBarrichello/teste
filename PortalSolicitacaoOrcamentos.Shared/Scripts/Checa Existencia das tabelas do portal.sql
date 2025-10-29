DECLARE @dbName NVARCHAR(128);
DECLARE @sql NVARCHAR(MAX);
DECLARE @tabela NVARCHAR(128);

-- Lista das tabelas que você quer verificar
DECLARE @tabelas TABLE (NomeTabela NVARCHAR(128));
INSERT INTO @tabelas (NomeTabela)
VALUES 
    ('DetalhamentoCustoPortalSolicitacaoOrcamentos'),
    ('GestoresDespesasViagem'),
    ('GestoresDespesasViagemFaixaAutonomia'),
    ('TecnicosCamapnhasGestorResponsavel'),
    ('DespesasViagemComplementosEspecificos'),
    ('DespesasViagemComplementosGerais');

-- Cursor para iterar pelos bancos com nome TID_EMP%
DECLARE db_cursor CURSOR FOR
SELECT name
FROM sys.databases
WHERE name LIKE 'TID_EMP%' AND state_desc = 'ONLINE';

OPEN db_cursor;
FETCH NEXT FROM db_cursor INTO @dbName;

WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT '--- Verificando no banco: ' + @dbName;

    DECLARE tabela_cursor CURSOR FOR SELECT NomeTabela FROM @tabelas;
    OPEN tabela_cursor;
    FETCH NEXT FROM tabela_cursor INTO @tabela;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @sql = '
        IF EXISTS (
            SELECT 1 
            FROM [' + @dbName + '].sys.objects 
            WHERE object_id = OBJECT_ID(N''' + @dbName + '.dbo.' + @tabela + ''') 
            AND type = ''U''
        )
        BEGIN
            PRINT ''Tabela [' + @tabela + '] EXISTE no banco [' + @dbName + ']'';
        END
        ELSE
        BEGIN
            PRINT ''Tabela [' + @tabela + '] NÃO EXISTE no banco [' + @dbName + ']'';
        END
        ';
        EXEC sp_executesql @sql;

        FETCH NEXT FROM tabela_cursor INTO @tabela;
    END

    CLOSE tabela_cursor;
    DEALLOCATE tabela_cursor;

    FETCH NEXT FROM db_cursor INTO @dbName;
END;

CLOSE db_cursor;
DEALLOCATE db_cursor;
