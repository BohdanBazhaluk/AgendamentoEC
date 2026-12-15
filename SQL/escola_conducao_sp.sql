-- Stored procedures
USE AgendamentoEC;
GO

-- === AUXILIARES ===
-- Chamadas pelas outras SPs

CREATE OR ALTER PROCEDURE dbo.sp_ExigirFuncionario
AS
BEGIN
    IF SESSION_CONTEXT(N'id_utilizador') IS NULL
        THROW 50021, 'Inicie sessão para continuar.', 1;
    IF dbo.fn_EFuncionario() = 0
        THROW 50020, 'Não tem permissão para esta operação.', 1;
END;
GO

-- Cliente só usa as suas inscrições
CREATE OR ALTER PROCEDURE dbo.sp_ExigirInscricao
    @id_inscricao INT
AS
BEGIN
    IF SESSION_CONTEXT(N'id_utilizador') IS NULL
        THROW 50021, 'Inicie sessão para continuar.', 1;
    IF dbo.fn_PodeUsarInscricao(@id_inscricao) = 0
        THROW 50020, 'Não tem permissão para esta operação.', 1;
END;
GO

-- Auditoria: o utilizador vem da ligação
CREATE OR ALTER PROCEDURE dbo.sp_RegistarAuditoria
    @operacao    VARCHAR(40),
    @entidade    VARCHAR(30),
    @id_registo  INT,
    @detalhe     VARCHAR(200)
AS
BEGIN
    INSERT INTO Auditoria (utilizador, perfil, operacao, entidade, id_registo, detalhe)
    SELECT nome_utilizador, perfil, @operacao, @entidade, @id_registo, @detalhe
    FROM Utilizador
    WHERE id_utilizador = CAST(SESSION_CONTEXT(N'id_utilizador') AS INT);
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ValidarInstrutor
    @id_instrutor  INT,
    @data          DATE,
    @id_bloco      INT
AS
BEGIN
    IF NOT EXISTS (SELECT * FROM Instrutor WHERE id_instrutor = @id_instrutor AND data_validade_carteira >= @data)
        THROW 50043, 'A carteira profissional do instrutor não é válida nessa data.', 1;
    IF NOT EXISTS (SELECT * FROM Disponibilidade_Instrutor
                   WHERE id_instrutor = @id_instrutor AND dia_semana = dbo.fn_DiaSemana(@data) AND id_bloco = @id_bloco)
        THROW 50044, 'O instrutor não tem disponibilidade nesse dia da semana e bloco.', 1;
    IF EXISTS (SELECT * FROM Agendamento_Aula
               WHERE id_instrutor = @id_instrutor AND data = @data AND id_bloco = @id_bloco AND estado = 'Marcado')
        THROW 50045, 'O instrutor já tem uma aula marcada nesse dia e bloco.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ValidarVeiculo
    @id_veiculo    INT,
    @id_categoria  INT,
    @data          DATE,
    @id_bloco      INT
AS
BEGIN
    IF NOT EXISTS (SELECT * FROM Veiculo WHERE id_veiculo = @id_veiculo)
        THROW 50046, 'O veículo não existe.', 1;
    IF NOT EXISTS (SELECT * FROM Veiculo WHERE id_veiculo = @id_veiculo AND id_categoria = @id_categoria)
        THROW 50047, 'O veículo não é da categoria da aula.', 1;
    IF NOT EXISTS (SELECT * FROM Veiculo WHERE id_veiculo = @id_veiculo AND estado = 'Ativo')
        THROW 50048, 'O veículo não está ativo.', 1;
    IF EXISTS (SELECT * FROM Agendamento_Aula
               WHERE id_veiculo = @id_veiculo AND data = @data AND id_bloco = @id_bloco AND estado = 'Marcado')
        THROW 50049, 'O veículo já está ocupado nesse dia e bloco.', 1;
END;
GO

-- O aluno pode entrar nesta aula?
CREATE OR ALTER PROCEDURE dbo.sp_ValidarAlunoNaAula
    @id_inscricao  INT,
    @id_categoria  INT,
    @tipo_aula     VARCHAR(8),
    @data          DATE,
    @id_bloco      INT
AS
BEGIN
    DECLARE @id_aluno INT, @estado_inscricao VARCHAR(12), @aulas_do_pacote INT;

    SELECT @id_aluno = i.id_aluno, @estado_inscricao = i.estado_inscricao,
           @aulas_do_pacote = CASE WHEN @tipo_aula = 'Teorica' THEN p.qtd_aulas_teoricas ELSE p.qtd_aulas_praticas END
    FROM Inscricao i
    JOIN Pacote p ON p.id_pacote = i.id_pacote
    WHERE i.id_inscricao = @id_inscricao;

    IF @id_aluno IS NULL
        THROW 50010, 'A inscrição não existe.', 1;
    IF @estado_inscricao <> 'Ativa'
        THROW 50033, 'A inscrição do aluno não está ativa.', 1;
    IF NOT EXISTS (SELECT * FROM Inscricao_Categoria WHERE id_inscricao = @id_inscricao AND id_categoria = @id_categoria)
        THROW 50050, 'O aluno não está inscrito na categoria desta aula.', 1;
    IF dbo.fn_AlunoOcupado(@id_aluno, @data, @id_bloco) = 1
        THROW 50052, 'O aluno já tem outra aula marcada nesse dia e bloco.', 1;
    IF dbo.fn_ContarAulasInscricao(@id_inscricao, @tipo_aula) >= @aulas_do_pacote
        THROW 50053, 'O aluno já tem marcadas todas as aulas deste tipo a que o pacote dá direito.', 1;
END;
GO

-- @id_aluno = 0 num aluno novo (o NIF e o email do próprio não contam como repetidos)
CREATE OR ALTER PROCEDURE dbo.sp_ValidarAluno
    @id_aluno         INT,
    @nome             VARCHAR(100),
    @nif              VARCHAR(20),
    @email            VARCHAR(100),
    @data_nascimento  DATE
AS
BEGIN
    IF @nome = ''
        THROW 50080, 'Indique o nome do aluno.', 1;
    IF @nif NOT LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'
        THROW 50081, 'O NIF tem de ter 9 algarismos.', 1;
    IF @email NOT LIKE '%@%'
        THROW 50082, 'Indique um email válido.', 1;
    IF @data_nascimento >= dbo.fn_Hoje()
        THROW 50083, 'A data de nascimento tem de ser anterior a hoje.', 1;
    IF EXISTS (SELECT * FROM Aluno WHERE nif = @nif AND id_aluno <> @id_aluno)
        THROW 50084, 'Já existe um aluno com esse NIF.', 1;
    IF EXISTS (SELECT * FROM Aluno WHERE email = @email AND id_aluno <> @id_aluno)
        THROW 50085, 'Já existe um aluno com esse email.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ValidarPagamentoNovo
    @valor             DECIMAL(8,2),
    @estado_pagamento  VARCHAR(10)
AS
BEGIN
    IF @valor <= 0
        THROW 50012, 'O valor do pagamento tem de ser maior do que zero.', 1;
    IF @estado_pagamento NOT IN ('Pago', 'Pendente')
        THROW 50013, 'Um pagamento novo fica Pago ou Pendente.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ValidarInscricaoNova
    @id_aluno                  INT,
    @id_pacote                 INT,
    @num_licenca_aprendizagem  VARCHAR(20)
AS
BEGIN
    IF @num_licenca_aprendizagem = ''
        THROW 50070, 'Indique o número da licença de aprendizagem.', 1;
    IF EXISTS (SELECT * FROM Inscricao WHERE num_licenca_aprendizagem = @num_licenca_aprendizagem)
        THROW 50071, 'Já existe uma inscrição com esse número de licença.', 1;
    IF EXISTS (SELECT * FROM Inscricao WHERE id_aluno = @id_aluno AND id_pacote = @id_pacote AND estado_inscricao = 'Ativa')
        THROW 50072, 'O aluno já tem uma inscrição ativa neste pacote.', 1;
    IF NOT EXISTS (SELECT * FROM Pacote_Categoria WHERE id_pacote = @id_pacote)
        THROW 50073, 'O pacote não tem categorias.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ValidarPresenca
    @presenca        VARCHAR(8),
    @nota_instrutor  INT
AS
BEGIN
    IF @presenca NOT IN ('Presente', 'Faltou')
        THROW 50090, 'A presença tem de ser Presente ou Faltou.', 1;
    IF @nota_instrutor < 1 OR @nota_instrutor > 5
        THROW 50091, 'A nota do instrutor vai de 1 a 5.', 1;
    IF @presenca = 'Faltou' AND @nota_instrutor IS NOT NULL
        THROW 50092, 'Um aluno que faltou não tem nota.', 1;
END;
GO


-- === PAGAMENTOS ===

CREATE OR ALTER PROCEDURE dbo.sp_RegistarPagamento
    @id_inscricao      INT,
    @valor             DECIMAL(8,2),
    @metodo_pagamento  VARCHAR(15),
    @estado_pagamento  VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id_pagamento INT, @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        IF NOT EXISTS (SELECT * FROM Inscricao WHERE id_inscricao = @id_inscricao)
            THROW 50010, 'A inscrição não existe.', 1;
        EXEC dbo.sp_ValidarPagamentoNovo @valor, @estado_pagamento;

        BEGIN TRAN;

        -- trg_Pagamento_TotalPago pode recusar (50001)
        INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento, estado_pagamento)
        VALUES (@id_inscricao, @valor, @metodo_pagamento, @estado_pagamento);
        SET @id_pagamento = SCOPE_IDENTITY();

        SET @detalhe = CONCAT(@valor, ' €, ', @estado_pagamento, ', inscrição ', @id_inscricao);
        EXEC dbo.sp_RegistarAuditoria 'Registar pagamento', 'Pagamento', @id_pagamento, @detalhe;

        COMMIT;

        SELECT @id_pagamento AS id_pagamento;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ConfirmarPagamento
    @id_pagamento INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @estado_atual VARCHAR(10);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        SELECT @estado_atual = estado_pagamento FROM Pagamento WHERE id_pagamento = @id_pagamento;
        IF @estado_atual IS NULL
            THROW 50011, 'O pagamento não existe.', 1;
        IF @estado_atual <> 'Pendente'
            THROW 50014, 'Só um pagamento pendente pode passar a pago.', 1;

        BEGIN TRAN;

        -- trg_Pagamento_TotalPago pode recusar (50001)
        UPDATE Pagamento SET estado_pagamento = 'Pago' WHERE id_pagamento = @id_pagamento;

        EXEC dbo.sp_RegistarAuditoria 'Confirmar pagamento', 'Pagamento', @id_pagamento, NULL;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_AnularPagamento
    @id_pagamento INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @estado_atual VARCHAR(10), @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        SELECT @estado_atual = estado_pagamento FROM Pagamento WHERE id_pagamento = @id_pagamento;
        IF @estado_atual IS NULL
            THROW 50011, 'O pagamento não existe.', 1;
        IF @estado_atual = 'Anulado'
            THROW 50015, 'O pagamento já está anulado.', 1;

        BEGIN TRAN;

        -- Não se apaga: fica Anulado
        UPDATE Pagamento SET estado_pagamento = 'Anulado' WHERE id_pagamento = @id_pagamento;

        SET @detalhe = CONCAT('estava ', @estado_atual);
        EXEC dbo.sp_RegistarAuditoria 'Anular pagamento', 'Pagamento', @id_pagamento, @detalhe;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

-- Regras de um exame novo
CREATE OR ALTER PROCEDURE dbo.sp_ValidarExame
    @id_inscricao   INT,
    @id_categoria   INT,
    @tipo_exame     VARCHAR(8)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT * FROM Inscricao WHERE id_inscricao = @id_inscricao)
        THROW 50010, 'A inscrição não existe.', 1;
    IF NOT EXISTS (SELECT * FROM Inscricao WHERE id_inscricao = @id_inscricao AND estado_inscricao = 'Ativa')
        THROW 50033, 'A inscrição do aluno não está ativa.', 1;
    IF NOT EXISTS (SELECT * FROM Inscricao_Categoria WHERE id_inscricao = @id_inscricao AND id_categoria = @id_categoria)
        THROW 50034, 'O exame tem de ser de uma categoria da inscrição.', 1;
    IF EXISTS (SELECT * FROM Exame WHERE id_inscricao = @id_inscricao AND id_categoria = @id_categoria
                                     AND tipo_exame = @tipo_exame AND resultado = 'Pendente')
        THROW 50035, 'Já existe um exame deste tipo e categoria ainda pendente.', 1;
END;
GO

-- === EXAMES ===

CREATE OR ALTER PROCEDURE dbo.sp_MarcarExame
    @id_inscricao   INT,
    @id_categoria   INT,
    @tipo_exame     VARCHAR(8),
    @data_hora      DATETIME,
    @centro_exame   VARCHAR(60),
    @taxa_imt_paga  BIT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id_exame INT, @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        IF COALESCE(LTRIM(RTRIM(@centro_exame)), '') = ''
            THROW 50030, 'Indique o centro de exame.', 1;
        IF @tipo_exame NOT IN ('Teorico', 'Pratico')
            THROW 50031, 'O tipo de exame não é válido.', 1;
        IF @data_hora <= dbo.fn_Agora()
            THROW 50032, 'O exame tem de ser marcado para uma data futura.', 1;
        EXEC dbo.sp_ValidarExame @id_inscricao, @id_categoria, @tipo_exame;

        BEGIN TRAN;

        -- trg_Exame_LicencaValida pode recusar (50003)
        INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame, taxa_imt_paga)
        VALUES (@id_inscricao, @id_categoria, @tipo_exame, @data_hora, LTRIM(RTRIM(@centro_exame)), @taxa_imt_paga);
        SET @id_exame = SCOPE_IDENTITY();

        SET @detalhe = CONCAT(@tipo_exame, ' em ', FORMAT(@data_hora, 'dd/MM/yyyy HH:mm'), ', inscrição ', @id_inscricao);
        EXEC dbo.sp_RegistarAuditoria 'Marcar exame', 'Exame', @id_exame, @detalhe;

        COMMIT;

        SELECT @id_exame AS id_exame;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RegistarResultadoExame
    @id_exame   INT,
    @resultado  VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id_inscricao INT, @id_categoria INT, @tipo_exame VARCHAR(8), @resultado_atual VARCHAR(10), @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        IF @resultado NOT IN ('Pendente', 'Aprovado', 'Reprovado', 'Faltou')
            THROW 50037, 'O resultado tem de ser Pendente, Aprovado, Reprovado ou Faltou.', 1;

        SELECT @id_inscricao = id_inscricao, @id_categoria = id_categoria, @tipo_exame = tipo_exame, @resultado_atual = resultado
        FROM Exame
        WHERE id_exame = @id_exame;
        IF @resultado_atual IS NULL
            THROW 50036, 'O exame não existe.', 1;

        -- Voltar a Pendente só se não houver outro pendente
        IF @resultado = 'Pendente' AND @resultado_atual <> 'Pendente'
           AND EXISTS (SELECT * FROM Exame WHERE id_inscricao = @id_inscricao AND id_categoria = @id_categoria
                                             AND tipo_exame = @tipo_exame AND resultado = 'Pendente')
            THROW 50035, 'Já existe um exame deste tipo e categoria ainda pendente.', 1;

        BEGIN TRAN;

        UPDATE Exame SET resultado = @resultado WHERE id_exame = @id_exame;

        SET @detalhe = CONCAT(@resultado_atual, ' -> ', @resultado);
        EXEC dbo.sp_RegistarAuditoria 'Registar resultado do exame', 'Exame', @id_exame, @detalhe;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RegistarTaxaImt
    @id_exame INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        IF NOT EXISTS (SELECT * FROM Exame WHERE id_exame = @id_exame)
            THROW 50036, 'O exame não existe.', 1;

        BEGIN TRAN;

        UPDATE Exame SET taxa_imt_paga = 1 WHERE id_exame = @id_exame;

        EXEC dbo.sp_RegistarAuditoria 'Registar taxa do IMT', 'Exame', @id_exame, NULL;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO


-- === AGENDAMENTO DE AULAS ===

-- A aula nasce com o primeiro aluno
CREATE OR ALTER PROCEDURE dbo.sp_MarcarAula
    @tipo_aula     VARCHAR(8),
    @id_categoria  INT,
    @id_instrutor  INT,
    @id_veiculo    INT,
    @id_bloco      INT,
    @data          DATE,
    @id_inscricao  INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id_agendamento INT, @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirInscricao @id_inscricao;

        IF @tipo_aula = 'Teorica' AND @id_veiculo IS NOT NULL
            THROW 50040, 'Uma aula teórica não usa veículo.', 1;
        IF @tipo_aula = 'Pratica' AND @id_veiculo IS NULL
            THROW 50041, 'Uma aula prática precisa de um veículo.', 1;
        IF @data < dbo.fn_Hoje()
            THROW 50042, 'Não se marcam aulas em datas passadas.', 1;

        EXEC dbo.sp_ValidarInstrutor @id_instrutor, @data, @id_bloco;
        IF @id_veiculo IS NOT NULL
            EXEC dbo.sp_ValidarVeiculo @id_veiculo, @id_categoria, @data, @id_bloco;
        EXEC dbo.sp_ValidarAlunoNaAula @id_inscricao, @id_categoria, @tipo_aula, @data, @id_bloco;

        BEGIN TRAN;

        INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
        VALUES (@id_categoria, @id_instrutor, @id_veiculo, @id_bloco, @data, @tipo_aula);
        SET @id_agendamento = SCOPE_IDENTITY();

        INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria)
        VALUES (@id_agendamento, @id_inscricao, @id_categoria);

        SET @detalhe = CONCAT(@tipo_aula, ' em ', FORMAT(@data, 'dd/MM/yyyy'), ', inscrição ', @id_inscricao);
        EXEC dbo.sp_RegistarAuditoria 'Marcar aula', 'Agendamento_Aula', @id_agendamento, @detalhe;

        COMMIT;

        SELECT @id_agendamento AS id_agendamento;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_JuntarAluno
    @id_agendamento  INT,
    @id_inscricao    INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id_categoria INT, @tipo_aula VARCHAR(8), @data DATE, @id_bloco INT, @estado VARCHAR(10), @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        SELECT @id_categoria = id_categoria, @tipo_aula = tipo_aula, @data = data, @id_bloco = id_bloco, @estado = estado
        FROM Agendamento_Aula
        WHERE id_agendamento = @id_agendamento;

        IF @estado IS NULL
            THROW 50054, 'A aula não existe.', 1;
        IF @estado = 'Cancelado'
            THROW 50055, 'A aula já está cancelada.', 1;
        IF @data < dbo.fn_Hoje()
            THROW 50056, 'A aula já passou.', 1;
        IF EXISTS (SELECT * FROM Agendamento_Inscricao WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao)
            THROW 50051, 'O aluno já está nesta aula.', 1;

        EXEC dbo.sp_ValidarAlunoNaAula @id_inscricao, @id_categoria, @tipo_aula, @data, @id_bloco;

        BEGIN TRAN;

        -- trg_AgendamentoInscricao_LimiteAlunos pode recusar (50002)
        INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria)
        VALUES (@id_agendamento, @id_inscricao, @id_categoria);

        SET @detalhe = CONCAT('inscrição ', @id_inscricao);
        EXEC dbo.sp_RegistarAuditoria 'Juntar aluno à aula', 'Agendamento_Aula', @id_agendamento, @detalhe;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RetirarAluno
    @id_agendamento  INT,
    @id_inscricao    INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        IF NOT EXISTS (SELECT * FROM Agendamento_Inscricao WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao)
            THROW 50058, 'O aluno não está nesta aula.', 1;
        IF EXISTS (SELECT * FROM Aula_Realizada WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao)
            THROW 50059, 'A presença deste aluno já foi registada, não pode ser retirado da aula.', 1;
        IF dbo.fn_ContarAlunosAula(@id_agendamento) = 1
            THROW 50060, 'A aula tem de ficar com pelo menos um aluno. Cancele a aula.', 1;

        BEGIN TRAN;

        DELETE FROM Agendamento_Inscricao WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao;

        SET @detalhe = CONCAT('inscrição ', @id_inscricao);
        EXEC dbo.sp_RegistarAuditoria 'Retirar aluno da aula', 'Agendamento_Aula', @id_agendamento, @detalhe;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CancelarAula
    @id_agendamento INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @estado VARCHAR(10);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        SELECT @estado = estado FROM Agendamento_Aula WHERE id_agendamento = @id_agendamento;
        IF @estado IS NULL
            THROW 50054, 'A aula não existe.', 1;
        IF @estado = 'Cancelado'
            THROW 50055, 'A aula já está cancelada.', 1;
        IF EXISTS (SELECT * FROM Aula_Realizada WHERE id_agendamento = @id_agendamento)
            THROW 50061, 'A aula já tem presenças registadas, não pode ser cancelada.', 1;

        BEGIN TRAN;

        -- Não se apaga: fica Cancelado e liberta instrutor e veículo
        UPDATE Agendamento_Aula SET estado = 'Cancelado' WHERE id_agendamento = @id_agendamento;

        EXEC dbo.sp_RegistarAuditoria 'Cancelar aula', 'Agendamento_Aula', @id_agendamento, NULL;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

-- Sozinho na aula: cancela-a; senão, sai só ele
CREATE OR ALTER PROCEDURE dbo.sp_DesmarcarAula
    @id_agendamento  INT,
    @id_inscricao    INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @data DATE, @estado VARCHAR(10), @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirInscricao @id_inscricao;

        SELECT @data = data, @estado = estado FROM Agendamento_Aula WHERE id_agendamento = @id_agendamento;
        IF @estado IS NULL
            THROW 50054, 'A aula não existe.', 1;
        IF NOT EXISTS (SELECT * FROM Agendamento_Inscricao WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao)
            THROW 50058, 'O aluno não está nesta aula.', 1;
        IF EXISTS (SELECT * FROM Aula_Realizada WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao)
            THROW 50059, 'A presença deste aluno já foi registada, não pode ser retirado da aula.', 1;
        IF @estado = 'Cancelado'
            THROW 50055, 'A aula já está cancelada.', 1;
        IF @data < dbo.fn_Hoje()
            THROW 50056, 'A aula já passou.', 1;

        BEGIN TRAN;

        IF dbo.fn_ContarAlunosAula(@id_agendamento) = 1
        BEGIN
            UPDATE Agendamento_Aula SET estado = 'Cancelado' WHERE id_agendamento = @id_agendamento;
            SET @detalhe = CONCAT('inscrição ', @id_inscricao, ', aula cancelada');
        END
        ELSE
        BEGIN
            DELETE FROM Agendamento_Inscricao WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao;
            SET @detalhe = CONCAT('inscrição ', @id_inscricao, ', aluno retirado');
        END;

        EXEC dbo.sp_RegistarAuditoria 'Desmarcar aula', 'Agendamento_Aula', @id_agendamento, @detalhe;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO


-- === INSCRIÇÕES E ALUNOS ===

-- Inscrição, categorias e primeiro pagamento: tudo ou nada
CREATE OR ALTER PROCEDURE dbo.sp_Inscrever
    @id_aluno                  INT,
    @id_pacote                 INT,
    @num_licenca_aprendizagem  VARCHAR(20),
    @data_licenca              DATE,
    @valor                     DECIMAL(8,2),
    @metodo_pagamento          VARCHAR(15),
    @estado_pagamento          VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id_inscricao INT, @id_pagamento INT, @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        SET @num_licenca_aprendizagem = LTRIM(RTRIM(COALESCE(@num_licenca_aprendizagem, '')));
        EXEC dbo.sp_ValidarInscricaoNova @id_aluno, @id_pacote, @num_licenca_aprendizagem;
        EXEC dbo.sp_ValidarPagamentoNovo @valor, @estado_pagamento;

        BEGIN TRAN;

        INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca)
        VALUES (@id_aluno, @id_pacote, @num_licenca_aprendizagem, @data_licenca);
        SET @id_inscricao = SCOPE_IDENTITY();

        INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote)
        SELECT @id_inscricao, id_categoria, id_pacote FROM Pacote_Categoria WHERE id_pacote = @id_pacote;

        -- trg_Pagamento_TotalPago pode recusar (50001)
        INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento, estado_pagamento)
        VALUES (@id_inscricao, @valor, @metodo_pagamento, @estado_pagamento);
        SET @id_pagamento = SCOPE_IDENTITY();

        SET @detalhe = CONCAT('aluno ', @id_aluno, ', pacote ', @id_pacote);
        EXEC dbo.sp_RegistarAuditoria 'Inscrever', 'Inscricao', @id_inscricao, @detalhe;
        SET @detalhe = CONCAT(@valor, ' €, ', @estado_pagamento, ', inscrição ', @id_inscricao);
        EXEC dbo.sp_RegistarAuditoria 'Registar pagamento', 'Pagamento', @id_pagamento, @detalhe;

        COMMIT;

        SELECT @id_inscricao AS id_inscricao;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_AlterarEstadoInscricao
    @id_inscricao      INT,
    @estado_inscricao  VARCHAR(12)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id_aluno INT, @id_pacote INT, @estado_atual VARCHAR(12), @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        IF @estado_inscricao NOT IN ('Ativa', 'Concluida', 'Cancelada')
            THROW 50074, 'O estado da inscrição não é válido.', 1;

        SELECT @id_aluno = id_aluno, @id_pacote = id_pacote, @estado_atual = estado_inscricao
        FROM Inscricao
        WHERE id_inscricao = @id_inscricao;
        IF @estado_atual IS NULL
            THROW 50010, 'A inscrição não existe.', 1;

        -- Reativar só sem outra ativa no pacote
        IF @estado_inscricao = 'Ativa' AND @estado_atual <> 'Ativa'
           AND EXISTS (SELECT * FROM Inscricao WHERE id_aluno = @id_aluno AND id_pacote = @id_pacote AND estado_inscricao = 'Ativa')
            THROW 50072, 'O aluno já tem uma inscrição ativa neste pacote.', 1;
        -- Não fechar com aulas por dar
        IF @estado_inscricao <> 'Ativa' AND dbo.fn_ContarAulasPorDar(@id_inscricao) > 0
            THROW 50075, 'A inscrição tem aulas marcadas. Cancele as aulas ou retire o aluno primeiro.', 1;

        BEGIN TRAN;

        UPDATE Inscricao SET estado_inscricao = @estado_inscricao WHERE id_inscricao = @id_inscricao;

        SET @detalhe = CONCAT(@estado_atual, ' -> ', @estado_inscricao);
        EXEC dbo.sp_RegistarAuditoria 'Alterar estado da inscrição', 'Inscricao', @id_inscricao, @detalhe;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CriarAluno
    @nome             VARCHAR(100),
    @nif              VARCHAR(20),
    @email            VARCHAR(100),
    @telefone         VARCHAR(20),
    @data_nascimento  DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id_aluno INT;

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        SET @nome = LTRIM(RTRIM(COALESCE(@nome, '')));
        SET @nif = LTRIM(RTRIM(COALESCE(@nif, '')));
        SET @email = LTRIM(RTRIM(COALESCE(@email, '')));
        EXEC dbo.sp_ValidarAluno 0, @nome, @nif, @email, @data_nascimento;

        BEGIN TRAN;

        -- Telefone vazio fica NULL
        INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
        VALUES (@nome, @nif, @email, NULLIF(LTRIM(RTRIM(@telefone)), ''), @data_nascimento);
        SET @id_aluno = SCOPE_IDENTITY();

        EXEC dbo.sp_RegistarAuditoria 'Criar aluno', 'Aluno', @id_aluno, @nome;

        COMMIT;

        SELECT @id_aluno AS id_aluno;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_AlterarAluno
    @id_aluno         INT,
    @nome             VARCHAR(100),
    @nif              VARCHAR(20),
    @email            VARCHAR(100),
    @telefone         VARCHAR(20),
    @data_nascimento  DATE
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        IF NOT EXISTS (SELECT * FROM Aluno WHERE id_aluno = @id_aluno)
            THROW 50086, 'O aluno não existe.', 1;

        SET @nome = LTRIM(RTRIM(COALESCE(@nome, '')));
        SET @nif = LTRIM(RTRIM(COALESCE(@nif, '')));
        SET @email = LTRIM(RTRIM(COALESCE(@email, '')));
        EXEC dbo.sp_ValidarAluno @id_aluno, @nome, @nif, @email, @data_nascimento;

        BEGIN TRAN;

        UPDATE Aluno
        SET nome = @nome, nif = @nif, email = @email,
            telefone = NULLIF(LTRIM(RTRIM(@telefone)), ''), data_nascimento = @data_nascimento
        WHERE id_aluno = @id_aluno;

        EXEC dbo.sp_RegistarAuditoria 'Alterar aluno', 'Aluno', @id_aluno, @nome;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO


-- === PRESENÇAS ===

CREATE OR ALTER PROCEDURE dbo.sp_RegistarPresenca
    @id_agendamento  INT,
    @id_inscricao    INT,
    @presenca        VARCHAR(8),
    @nota_instrutor  INT,
    @observacoes     VARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @data DATE, @estado VARCHAR(10), @detalhe VARCHAR(200);

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;
        EXEC dbo.sp_ValidarPresenca @presenca, @nota_instrutor;

        SELECT @data = data, @estado = estado FROM Agendamento_Aula WHERE id_agendamento = @id_agendamento;
        IF @estado IS NULL
            THROW 50054, 'A aula não existe.', 1;
        IF @estado = 'Cancelado'
            THROW 50093, 'Não se regista presença numa aula cancelada.', 1;
        -- Só a partir do dia da aula
        IF @data > dbo.fn_Hoje()
            THROW 50094, 'A aula ainda não aconteceu.', 1;
        IF NOT EXISTS (SELECT * FROM Agendamento_Inscricao WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao)
            THROW 50058, 'O aluno não está nesta aula.', 1;
        IF EXISTS (SELECT * FROM Aula_Realizada WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao)
            THROW 50095, 'A presença deste aluno nesta aula já foi registada.', 1;

        BEGIN TRAN;

        INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca, nota_instrutor, observacoes)
        VALUES (@id_agendamento, @id_inscricao, @presenca, @nota_instrutor, NULLIF(LTRIM(RTRIM(@observacoes)), ''));

        SET @detalhe = CONCAT('inscrição ', @id_inscricao, ': ', @presenca);
        EXEC dbo.sp_RegistarAuditoria 'Registar presença', 'Aula_Realizada', @id_agendamento, @detalhe;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO


-- === UTILIZADORES ===

-- Dar ou mudar o acesso (só hash e salt, nunca a palavra-passe)
CREATE OR ALTER PROCEDURE dbo.sp_DefinirAcessoAluno
    @id_aluno         INT,
    @nome_utilizador  VARCHAR(30),
    @hash_password    VARCHAR(44),
    @salt             VARCHAR(24)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        EXEC dbo.sp_ExigirFuncionario;

        IF COALESCE(@nome_utilizador, '') = ''
            THROW 50096, 'Indique o nome de utilizador.', 1;
        IF EXISTS (SELECT * FROM Utilizador
                   WHERE nome_utilizador = @nome_utilizador AND (id_aluno IS NULL OR id_aluno <> @id_aluno))
            THROW 50097, 'Já existe um utilizador com esse nome.', 1;

        BEGIN TRAN;

        -- Uma conta por aluno: se já existe, altera-a
        IF EXISTS (SELECT * FROM Utilizador WHERE id_aluno = @id_aluno)
            UPDATE Utilizador
            SET nome_utilizador = @nome_utilizador, hash_password = @hash_password, salt = @salt
            WHERE id_aluno = @id_aluno;
        ELSE
            INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
            VALUES (@nome_utilizador, 'Cliente', @id_aluno, @hash_password, @salt);

        EXEC dbo.sp_RegistarAuditoria 'Definir acesso do aluno', 'Utilizador', @id_aluno, @nome_utilizador;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

-- Regista entradas, aceites e recusadas (@id_utilizador NULL = recusada)
CREATE OR ALTER PROCEDURE dbo.sp_RegistarEntrada
    @nome_utilizador  VARCHAR(30),
    @id_utilizador    INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRAN;

        IF @id_utilizador IS NULL
            INSERT INTO Auditoria (utilizador, perfil, operacao, entidade, id_registo, detalhe)
            VALUES (@nome_utilizador, NULL, 'Entrada recusada', 'Utilizador', NULL, NULL);
        ELSE
            INSERT INTO Auditoria (utilizador, perfil, operacao, entidade, id_registo, detalhe)
            SELECT nome_utilizador, perfil, 'Entrar', 'Utilizador', id_utilizador, NULL
            FROM Utilizador
            WHERE id_utilizador = @id_utilizador;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO
