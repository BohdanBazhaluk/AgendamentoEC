-- Funções usadas pelas SPs e triggers
USE AgendamentoEC;
GO

-- Data/hora do SESSION_CONTEXT (os testes fixam o dia); senão, a do servidor
CREATE OR ALTER FUNCTION dbo.fn_Agora()
RETURNS DATETIME
AS
BEGIN
    RETURN COALESCE(CAST(SESSION_CONTEXT(N'agora') AS DATETIME), GETDATE());
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_Hoje()
RETURNS DATE
AS
BEGIN
    RETURN CAST(dbo.fn_Agora() AS DATE);
END;
GO

-- 1 = segunda ... 7 = domingo
CREATE OR ALTER FUNCTION dbo.fn_DiaSemana(@data DATE)
RETURNS TINYINT
AS
BEGIN
    RETURN DATEDIFF(DAY, '19000101', @data) % 7 + 1;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_EFuncionario()
RETURNS BIT
AS
BEGIN
    IF CAST(SESSION_CONTEXT(N'perfil') AS VARCHAR(12)) = 'Funcionario'
        RETURN 1;

    RETURN 0;
END;
GO

-- Funcionário: qualquer inscrição; Cliente: só as suas
CREATE OR ALTER FUNCTION dbo.fn_PodeUsarInscricao(@id_inscricao INT)
RETURNS BIT
AS
BEGIN
    IF dbo.fn_EFuncionario() = 1
        RETURN 1;

    IF EXISTS (SELECT *
               FROM Utilizador u
               JOIN Inscricao i ON i.id_aluno = u.id_aluno
               WHERE u.id_utilizador = CAST(SESSION_CONTEXT(N'id_utilizador') AS INT)
                 AND i.id_inscricao = @id_inscricao)
        RETURN 1;

    RETURN 0;
END;
GO

-- Só conta pagamentos pagos
CREATE OR ALTER FUNCTION dbo.fn_TotalPago(@id_inscricao INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @total_pago DECIMAL(10,2);

    SELECT @total_pago = COALESCE(SUM(valor), 0)
    FROM Pagamento
    WHERE id_inscricao = @id_inscricao AND estado_pagamento = 'Pago';

    RETURN @total_pago;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_ContarAlunosAula(@id_agendamento INT)
RETURNS INT
AS
BEGIN
    DECLARE @total_alunos INT;

    SELECT @total_alunos = COUNT(*)
    FROM Agendamento_Inscricao
    WHERE id_agendamento = @id_agendamento;

    RETURN @total_alunos;
END;
GO

-- Aulas marcadas de um tipo
CREATE OR ALTER FUNCTION dbo.fn_ContarAulasInscricao(@id_inscricao INT, @tipo_aula VARCHAR(8))
RETURNS INT
AS
BEGIN
    DECLARE @total_aulas INT;

    SELECT @total_aulas = COUNT(*)
    FROM Agendamento_Inscricao ai
    JOIN Agendamento_Aula aa ON aa.id_agendamento = ai.id_agendamento
    WHERE ai.id_inscricao = @id_inscricao AND aa.tipo_aula = @tipo_aula
      AND aa.estado = 'Marcado';

    RETURN @total_aulas;
END;
GO

-- Aulas futuras sem presença registada
CREATE OR ALTER FUNCTION dbo.fn_ContarAulasPorDar(@id_inscricao INT)
RETURNS INT
AS
BEGIN
    DECLARE @total_aulas INT;

    SELECT @total_aulas = COUNT(*)
    FROM Agendamento_Inscricao ai
    JOIN Agendamento_Aula aa ON aa.id_agendamento = ai.id_agendamento
    WHERE ai.id_inscricao = @id_inscricao AND aa.estado = 'Marcado'
      AND aa.data >= dbo.fn_Hoje()
      AND NOT EXISTS (SELECT *
                      FROM Aula_Realizada ar
                      WHERE ar.id_agendamento = ai.id_agendamento
                        AND ar.id_inscricao = ai.id_inscricao);

    RETURN @total_aulas;
END;
GO

-- Aluno já tem aula nesse dia e bloco
CREATE OR ALTER FUNCTION dbo.fn_AlunoOcupado(@id_aluno INT, @data DATE, @id_bloco INT)
RETURNS BIT
AS
BEGIN
    IF EXISTS (SELECT *
               FROM Agendamento_Inscricao ai
               JOIN Agendamento_Aula aa ON aa.id_agendamento = ai.id_agendamento
               JOIN Inscricao i ON i.id_inscricao = ai.id_inscricao
               WHERE i.id_aluno = @id_aluno AND aa.data = @data AND aa.id_bloco = @id_bloco
                 AND aa.estado = 'Marcado')
        RETURN 1;

    RETURN 0;
END;
GO
