-- TESTES GERADOS COM AJUDA DE IA
-- Testes às funções, triggers e stored procedures
-- Correr no fim, depois de ddl, dados, udf, triggers e sp
-- Cada teste escreve OK ou FALHOU; tudo é desfeito no fim (pode repetir-se)
-- Números: inscrição 1 = Joana, 2 = Rui, 3 = Marta (como em dados.sql)
USE AgendamentoEC;
GO
SET NOCOUNT ON;

DECLARE @id_agendamento INT, @id_pagamento INT, @id_exame INT, @id_inscricao INT, @id_pacote INT, @id_aluno INT;
DECLARE @aulas_antes INT, @por_dar_antes INT;

-- Dia fixo: terça, 17-11-2026, 8h
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';


PRINT '--- Funções ---';

-- U1) fn_Agora e fn_Hoje
IF dbo.fn_Hoje() = '2026-11-17' AND dbo.fn_Agora() = '2026-11-17T08:00:00'
    PRINT 'OK      U1 fn_Hoje e fn_Agora usam a data do SESSION_CONTEXT';
ELSE
    PRINT 'FALHOU  U1 fn_Hoje e fn_Agora usam a data do SESSION_CONTEXT';

-- U2) fn_DiaSemana: terça = 2, domingo = 7
IF dbo.fn_DiaSemana('2026-11-17') = 2 AND dbo.fn_DiaSemana('2026-11-22') = 7
    PRINT 'OK      U2 fn_DiaSemana: terça-feira = 2, domingo = 7';
ELSE
    PRINT 'FALHOU  U2 fn_DiaSemana: terça-feira = 2, domingo = 7';

-- U3) fn_TotalPago: só conta pagamentos pagos
IF dbo.fn_TotalPago(1) = 300 AND dbo.fn_TotalPago(3) = 0
    PRINT 'OK      U3 fn_TotalPago só soma os pagamentos pagos';
ELSE
    PRINT 'FALHOU  U3 fn_TotalPago só soma os pagamentos pagos';

-- U4) fn_EFuncionario
EXEC sp_set_session_context N'perfil', NULL;
IF dbo.fn_EFuncionario() = 0
    PRINT 'OK      U4a fn_EFuncionario é 0 sem perfil';
ELSE
    PRINT 'FALHOU  U4a fn_EFuncionario é 0 sem perfil';

EXEC sp_set_session_context N'perfil', 'Funcionario';
IF dbo.fn_EFuncionario() = 1 AND dbo.fn_PodeUsarInscricao(2) = 1
    PRINT 'OK      U4b o Funcionário pode usar qualquer inscrição';
ELSE
    PRINT 'FALHOU  U4b o Funcionário pode usar qualquer inscrição';

-- U5) fn_PodeUsarInscricao: a Joana só usa a sua
EXEC sp_set_session_context N'perfil', 'Cliente';
EXEC sp_set_session_context N'id_utilizador', 2;
IF dbo.fn_PodeUsarInscricao(1) = 1
    PRINT 'OK      U5a o Cliente pode usar a sua inscrição';
ELSE
    PRINT 'FALHOU  U5a o Cliente pode usar a sua inscrição';

IF dbo.fn_PodeUsarInscricao(2) = 0
    PRINT 'OK      U5b o Cliente não pode usar a inscrição de outro aluno';
ELSE
    PRINT 'FALHOU  U5b o Cliente não pode usar a inscrição de outro aluno';

-- U6) contagens de aulas (aula de mota do Rui, 02-03-2027)
SET @aulas_antes = dbo.fn_ContarAulasInscricao(2, 'Pratica');
SET @por_dar_antes = dbo.fn_ContarAulasPorDar(2);
BEGIN TRAN;
    INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
    VALUES (2, 2, 2, 1, '2027-03-02', 'Pratica');
    SET @id_agendamento = SCOPE_IDENTITY();
    INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (@id_agendamento, 2, 2);

    IF dbo.fn_ContarAlunosAula(@id_agendamento) = 1
        PRINT 'OK      U6a fn_ContarAlunosAula conta os alunos da aula';
    ELSE
        PRINT 'FALHOU  U6a fn_ContarAlunosAula conta os alunos da aula';

    IF dbo.fn_ContarAulasInscricao(2, 'Pratica') = @aulas_antes + 1
        PRINT 'OK      U6b fn_ContarAulasInscricao conta a aula marcada';
    ELSE
        PRINT 'FALHOU  U6b fn_ContarAulasInscricao conta a aula marcada';

    IF dbo.fn_ContarAulasPorDar(2) = @por_dar_antes + 1
        PRINT 'OK      U6c fn_ContarAulasPorDar conta a aula que ainda não aconteceu';
    ELSE
        PRINT 'FALHOU  U6c fn_ContarAulasPorDar conta a aula que ainda não aconteceu';

    IF dbo.fn_AlunoOcupado(2, '2027-03-02', 1) = 1 AND dbo.fn_AlunoOcupado(2, '2027-03-02', 2) = 0
        PRINT 'OK      U6d fn_AlunoOcupado só dá 1 no dia e bloco da aula';
    ELSE
        PRINT 'FALHOU  U6d fn_AlunoOcupado só dá 1 no dia e bloco da aula';

    UPDATE Agendamento_Aula SET estado = 'Cancelado' WHERE id_agendamento = @id_agendamento;
    IF dbo.fn_ContarAulasInscricao(2, 'Pratica') = @aulas_antes AND dbo.fn_AlunoOcupado(2, '2027-03-02', 1) = 0
        PRINT 'OK      U6e uma aula cancelada deixa de contar';
    ELSE
        PRINT 'FALHOU  U6e uma aula cancelada deixa de contar';
ROLLBACK;


PRINT '--- Trigger trg_Pagamento_TotalPago (50001) ---';

-- T1) passa: a Joana pagou 300 de 850 e paga os 550 que faltam
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento, estado_pagamento) VALUES (1, 550.00, 'Multibanco', 'Pago');
    ROLLBACK;
    PRINT 'OK      T1 pagar exatamente o que falta é aceite';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  T1 pagar exatamente o que falta é aceite: ' + ERROR_MESSAGE();
END CATCH;

-- T2) falha 50001: um cêntimo a mais do que falta
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento, estado_pagamento) VALUES (1, 550.01, 'Multibanco', 'Pago');
    ROLLBACK;
    PRINT 'FALHOU  T2 pagar mais do que o preço do pacote devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50001
        PRINT 'OK      T2 pagar mais do que o preço do pacote é recusado (50001)';
    ELSE
        PRINT 'FALHOU  T2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- T3) falha 50001: pendente de 800 não pode passar a pago
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento, estado_pagamento) VALUES (1, 800.00, 'Transferencia', 'Pendente');
    SET @id_pagamento = SCOPE_IDENTITY();
    UPDATE Pagamento SET estado_pagamento = 'Pago' WHERE id_pagamento = @id_pagamento;
    ROLLBACK;
    PRINT 'FALHOU  T3 confirmar um pagamento que passa do preço devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50001
        PRINT 'OK      T3 confirmar um pagamento que passa do preço é recusado (50001)';
    ELSE
        PRINT 'FALHOU  T3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;


PRINT '--- Trigger trg_AgendamentoInscricao_LimiteAlunos (50002) ---';

-- T4) passa: dois alunos (Rui e Marta) na mesma aula prática de mota (A1 permite 2)
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
    VALUES (2, 2, 2, 1, '2027-03-02', 'Pratica');
    SET @id_agendamento = SCOPE_IDENTITY();
    INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (@id_agendamento, 2, 2);
    INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (@id_agendamento, 3, 2);
    ROLLBACK;
    PRINT 'OK      T4 dois alunos numa aula prática de mota são aceites';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  T4 dois alunos numa aula prática de mota são aceites: ' + ERROR_MESSAGE();
END CATCH;

-- T5) falha 50002: dois alunos (Joana e Marta) na mesma aula prática de carro (B permite 1)
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
    VALUES (1, 1, 1, 1, '2027-03-02', 'Pratica');
    SET @id_agendamento = SCOPE_IDENTITY();
    INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (@id_agendamento, 1, 1);
    INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (@id_agendamento, 3, 1);
    ROLLBACK;
    PRINT 'FALHOU  T5 o segundo aluno numa aula prática de carro devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50002
        PRINT 'OK      T5 o segundo aluno numa aula prática de carro é recusado (50002)';
    ELSE
        PRINT 'FALHOU  T5 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- T6) passa: o limite é só das aulas práticas; uma aula teórica de B leva a Joana e a Marta
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
    VALUES (1, 1, NULL, 1, '2027-03-02', 'Teorica');
    SET @id_agendamento = SCOPE_IDENTITY();
    INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (@id_agendamento, 1, 1);
    INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (@id_agendamento, 3, 1);
    ROLLBACK;
    PRINT 'OK      T6 uma aula teórica não tem limite de alunos';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  T6 uma aula teórica não tem limite de alunos: ' + ERROR_MESSAGE();
END CATCH;


PRINT '--- Trigger trg_Exame_LicencaValida (50003) ---';

-- T7) passa: a licença da Joana (10-01-2026) vale até 10-01-2028; exame nesse último dia
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
    VALUES (1, 1, 'Teorico', '2028-01-10T10:00:00', 'IMT Aveiro');
    ROLLBACK;
    PRINT 'OK      T7 exame no último dia da licença é aceite';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  T7 exame no último dia da licença é aceite: ' + ERROR_MESSAGE();
END CATCH;

-- T8) falha 50003: exame no dia seguinte ao fim da licença
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
    VALUES (1, 1, 'Teorico', '2028-01-11T10:00:00', 'IMT Aveiro');
    ROLLBACK;
    PRINT 'FALHOU  T8 exame depois do fim da licença devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50003
        PRINT 'OK      T8 exame depois do fim da licença é recusado (50003)';
    ELSE
        PRINT 'FALHOU  T8 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- Algumas SPs devolvem o id novo: aparece uma linha por chamada (normal)
-- Aulas marcadas para terça, 24-11-2026


PRINT '--- Stored procedures de pagamentos ---';

-- Utilizador: funcionário (1)
EXEC sp_set_session_context N'id_utilizador', 1;
EXEC sp_set_session_context N'perfil', 'Funcionario';

-- P1) passa: regista um pagamento e a auditoria
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPagamento @id_inscricao = 1, @valor = 200.00, @metodo_pagamento = 'Multibanco', @estado_pagamento = 'Pago';
    SELECT @id_pagamento = MAX(id_pagamento) FROM Pagamento WHERE id_inscricao = 1;
    IF dbo.fn_TotalPago(1) = 500 AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Registar pagamento' AND id_registo = @id_pagamento)
        PRINT 'OK      P1 sp_RegistarPagamento regista um pagamento e a auditoria';
    ELSE
        PRINT 'FALHOU  P1 sp_RegistarPagamento regista um pagamento e a auditoria: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  P1 sp_RegistarPagamento regista um pagamento e a auditoria: ' + ERROR_MESSAGE();
END CATCH;

-- P2) falha 50010: uma inscrição que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPagamento @id_inscricao = -1, @valor = 200.00, @metodo_pagamento = 'Multibanco', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  P2 sp_RegistarPagamento recusa uma inscrição que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50010
        PRINT 'OK      P2 sp_RegistarPagamento recusa uma inscrição que não existe (50010)';
    ELSE
        PRINT 'FALHOU  P2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- P3) falha 50012: um valor que não é positivo
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPagamento @id_inscricao = 1, @valor = 0, @metodo_pagamento = 'Multibanco', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  P3 sp_RegistarPagamento recusa um valor que não é positivo: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50012
        PRINT 'OK      P3 sp_RegistarPagamento recusa um valor que não é positivo (50012)';
    ELSE
        PRINT 'FALHOU  P3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- P4) falha 50013: um pagamento novo já anulado
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPagamento @id_inscricao = 1, @valor = 200.00, @metodo_pagamento = 'Multibanco', @estado_pagamento = 'Anulado';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  P4 sp_RegistarPagamento recusa um pagamento novo já anulado: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50013
        PRINT 'OK      P4 sp_RegistarPagamento recusa um pagamento novo já anulado (50013)';
    ELSE
        PRINT 'FALHOU  P4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- P5) falha 50001: passar do preço do pacote
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPagamento @id_inscricao = 1, @valor = 550.01, @metodo_pagamento = 'Multibanco', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  P5 sp_RegistarPagamento recusa passar do preço do pacote: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50001
        PRINT 'OK      P5 sp_RegistarPagamento recusa passar do preço do pacote (50001)';
    ELSE
        PRINT 'FALHOU  P5 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- P6) operação recusada não deixa auditoria
IF NOT EXISTS (SELECT * FROM Auditoria WHERE operacao = 'Registar pagamento' AND detalhe LIKE '550.01%')
    PRINT 'OK      P6 um pagamento recusado não fica na auditoria';
ELSE
    PRINT 'FALHOU  P6 um pagamento recusado não fica na auditoria';

-- C1) passa: passa um pagamento pendente a pago
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPagamento @id_inscricao = 1, @valor = 100.00, @metodo_pagamento = 'Multibanco', @estado_pagamento = 'Pendente';
    SELECT @id_pagamento = MAX(id_pagamento) FROM Pagamento WHERE id_inscricao = 1;
    EXEC dbo.sp_ConfirmarPagamento @id_pagamento = @id_pagamento;
    IF dbo.fn_TotalPago(1) = 400 AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Confirmar pagamento' AND id_registo = @id_pagamento)
        PRINT 'OK      C1 sp_ConfirmarPagamento passa um pagamento pendente a pago';
    ELSE
        PRINT 'FALHOU  C1 sp_ConfirmarPagamento passa um pagamento pendente a pago: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  C1 sp_ConfirmarPagamento passa um pagamento pendente a pago: ' + ERROR_MESSAGE();
END CATCH;

-- C2) falha 50011: um pagamento que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_ConfirmarPagamento @id_pagamento = -1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  C2 sp_ConfirmarPagamento recusa um pagamento que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50011
        PRINT 'OK      C2 sp_ConfirmarPagamento recusa um pagamento que não existe (50011)';
    ELSE
        PRINT 'FALHOU  C2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- C3) falha 50014: um pagamento que já está pago
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_ConfirmarPagamento @id_pagamento = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  C3 sp_ConfirmarPagamento recusa um pagamento que já está pago: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50014
        PRINT 'OK      C3 sp_ConfirmarPagamento recusa um pagamento que já está pago (50014)';
    ELSE
        PRINT 'FALHOU  C3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- C4) falha 50001: passar do preço do pacote
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPagamento @id_inscricao = 1, @valor = 800.00, @metodo_pagamento = 'Multibanco', @estado_pagamento = 'Pendente';
    SELECT @id_pagamento = MAX(id_pagamento) FROM Pagamento WHERE id_inscricao = 1;
    EXEC dbo.sp_ConfirmarPagamento @id_pagamento = @id_pagamento;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  C4 sp_ConfirmarPagamento recusa passar do preço do pacote: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50001
        PRINT 'OK      C4 sp_ConfirmarPagamento recusa passar do preço do pacote (50001)';
    ELSE
        PRINT 'FALHOU  C4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- A1) passa: anula e o pagamento deixa de contar
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AnularPagamento @id_pagamento = 1;
    IF dbo.fn_TotalPago(1) = 0
       AND EXISTS (SELECT * FROM Auditoria WHERE operacao = 'Anular pagamento' AND id_registo = 1 AND detalhe = 'estava Pago')
        PRINT 'OK      A1 sp_AnularPagamento anula e o pagamento deixa de contar';
    ELSE
        PRINT 'FALHOU  A1 sp_AnularPagamento anula e o pagamento deixa de contar: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  A1 sp_AnularPagamento anula e o pagamento deixa de contar: ' + ERROR_MESSAGE();
END CATCH;

-- A2) falha 50011: um pagamento que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AnularPagamento @id_pagamento = -1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  A2 sp_AnularPagamento recusa um pagamento que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50011
        PRINT 'OK      A2 sp_AnularPagamento recusa um pagamento que não existe (50011)';
    ELSE
        PRINT 'FALHOU  A2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- A3) falha 50015: anular duas vezes
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AnularPagamento @id_pagamento = 1;
    EXEC dbo.sp_AnularPagamento @id_pagamento = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  A3 sp_AnularPagamento recusa anular duas vezes: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50015
        PRINT 'OK      A3 sp_AnularPagamento recusa anular duas vezes (50015)';
    ELSE
        PRINT 'FALHOU  A3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;


PRINT '--- Stored procedures de exames ---';

-- E1) passa: marca um exame teórico para a Joana
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    SELECT @id_exame = MAX(id_exame) FROM Exame WHERE id_inscricao = 1;
    IF EXISTS (SELECT * FROM Exame WHERE id_exame = @id_exame AND resultado = 'Pendente') AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Marcar exame' AND id_registo = @id_exame)
        PRINT 'OK      E1 sp_MarcarExame marca um exame teórico para a Joana';
    ELSE
        PRINT 'FALHOU  E1 sp_MarcarExame marca um exame teórico para a Joana: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  E1 sp_MarcarExame marca um exame teórico para a Joana: ' + ERROR_MESSAGE();
END CATCH;

-- E2) falha 50030: um exame sem centro
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = '  ', @taxa_imt_paga = 0;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  E2 sp_MarcarExame recusa um exame sem centro: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50030
        PRINT 'OK      E2 sp_MarcarExame recusa um exame sem centro (50030)';
    ELSE
        PRINT 'FALHOU  E2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- E3) falha 50031: um tipo de exame que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Oral', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  E3 sp_MarcarExame recusa um tipo de exame que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50031
        PRINT 'OK      E3 sp_MarcarExame recusa um tipo de exame que não existe (50031)';
    ELSE
        PRINT 'FALHOU  E3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- E4) falha 50032: uma data que já passou
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2026-11-16T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  E4 sp_MarcarExame recusa uma data que já passou: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50032
        PRINT 'OK      E4 sp_MarcarExame recusa uma data que já passou (50032)';
    ELSE
        PRINT 'FALHOU  E4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- E5) falha 50010: uma inscrição que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = -1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  E5 sp_MarcarExame recusa uma inscrição que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50010
        PRINT 'OK      E5 sp_MarcarExame recusa uma inscrição que não existe (50010)';
    ELSE
        PRINT 'FALHOU  E5 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- E6) falha 50033: uma inscrição que não está ativa
BEGIN TRY
    BEGIN TRAN;
    UPDATE Inscricao SET estado_inscricao = 'Cancelada' WHERE id_inscricao = 1;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  E6 sp_MarcarExame recusa uma inscrição que não está ativa: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50033
        PRINT 'OK      E6 sp_MarcarExame recusa uma inscrição que não está ativa (50033)';
    ELSE
        PRINT 'FALHOU  E6 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- E7) falha 50034: uma categoria que não é da inscrição
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 2, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  E7 sp_MarcarExame recusa uma categoria que não é da inscrição: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50034
        PRINT 'OK      E7 sp_MarcarExame recusa uma categoria que não é da inscrição (50034)';
    ELSE
        PRINT 'FALHOU  E7 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- E8) falha 50035: um segundo exame igual ainda pendente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-07-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  E8 sp_MarcarExame recusa um segundo exame igual ainda pendente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50035
        PRINT 'OK      E8 sp_MarcarExame recusa um segundo exame igual ainda pendente (50035)';
    ELSE
        PRINT 'FALHOU  E8 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- E9) falha 50003: um exame depois do fim da licença
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2028-01-11T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  E9 sp_MarcarExame recusa um exame depois do fim da licença: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50003
        PRINT 'OK      E9 sp_MarcarExame recusa um exame depois do fim da licença (50003)';
    ELSE
        PRINT 'FALHOU  E9 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- R1) passa: regista o resultado
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    SELECT @id_exame = MAX(id_exame) FROM Exame WHERE id_inscricao = 1;
    EXEC dbo.sp_RegistarResultadoExame @id_exame = @id_exame, @resultado = 'Aprovado';
    IF EXISTS (SELECT * FROM Exame WHERE id_exame = @id_exame AND resultado = 'Aprovado')
       AND EXISTS (SELECT * FROM Auditoria WHERE operacao = 'Registar resultado do exame' AND id_registo = @id_exame AND detalhe = 'Pendente -> Aprovado')
        PRINT 'OK      R1 sp_RegistarResultadoExame regista o resultado';
    ELSE
        PRINT 'FALHOU  R1 sp_RegistarResultadoExame regista o resultado: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  R1 sp_RegistarResultadoExame regista o resultado: ' + ERROR_MESSAGE();
END CATCH;

-- R2) falha 50037: um resultado fora da lista
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    SELECT @id_exame = MAX(id_exame) FROM Exame WHERE id_inscricao = 1;
    EXEC dbo.sp_RegistarResultadoExame @id_exame = @id_exame, @resultado = 'Passou';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  R2 sp_RegistarResultadoExame recusa um resultado fora da lista: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50037
        PRINT 'OK      R2 sp_RegistarResultadoExame recusa um resultado fora da lista (50037)';
    ELSE
        PRINT 'FALHOU  R2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- R3) falha 50036: um exame que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarResultadoExame @id_exame = -1, @resultado = 'Aprovado';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  R3 sp_RegistarResultadoExame recusa um exame que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50036
        PRINT 'OK      R3 sp_RegistarResultadoExame recusa um exame que não existe (50036)';
    ELSE
        PRINT 'FALHOU  R3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- R4) falha 50035: não deixa dois exames iguais pendentes
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    SELECT @id_exame = MAX(id_exame) FROM Exame WHERE id_inscricao = 1;
    EXEC dbo.sp_RegistarResultadoExame @id_exame = @id_exame, @resultado = 'Reprovado';
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-07-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    EXEC dbo.sp_RegistarResultadoExame @id_exame = @id_exame, @resultado = 'Pendente';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  R4 sp_RegistarResultadoExame não deixa dois exames iguais pendentes: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50035
        PRINT 'OK      R4 sp_RegistarResultadoExame não deixa dois exames iguais pendentes (50035)';
    ELSE
        PRINT 'FALHOU  R4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- I1) passa: marca a taxa do IMT como paga
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    SELECT @id_exame = MAX(id_exame) FROM Exame WHERE id_inscricao = 1;
    EXEC dbo.sp_RegistarTaxaImt @id_exame = @id_exame;
    IF EXISTS (SELECT * FROM Exame WHERE id_exame = @id_exame AND taxa_imt_paga = 1) AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Registar taxa do IMT' AND id_registo = @id_exame)
        PRINT 'OK      I1 sp_RegistarTaxaImt marca a taxa do IMT como paga';
    ELSE
        PRINT 'FALHOU  I1 sp_RegistarTaxaImt marca a taxa do IMT como paga: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  I1 sp_RegistarTaxaImt marca a taxa do IMT como paga: ' + ERROR_MESSAGE();
END CATCH;

-- I2) falha 50036: um exame que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarTaxaImt @id_exame = -1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  I2 sp_RegistarTaxaImt recusa um exame que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50036
        PRINT 'OK      I2 sp_RegistarTaxaImt recusa um exame que não existe (50036)';
    ELSE
        PRINT 'FALHOU  I2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;


PRINT '--- Stored procedures de agendamento ---';

-- M1) passa: marca uma aula prática de carro com a Joana
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    IF dbo.fn_ContarAlunosAula(@id_agendamento) = 1 AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Marcar aula' AND id_registo = @id_agendamento)
        PRINT 'OK      M1 sp_MarcarAula marca uma aula prática de carro com a Joana';
    ELSE
        PRINT 'FALHOU  M1 sp_MarcarAula marca uma aula prática de carro com a Joana: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M1 sp_MarcarAula marca uma aula prática de carro com a Joana: ' + ERROR_MESSAGE();
END CATCH;

-- M2) passa: marca uma aula teórica sem veículo
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Teorica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = NULL, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    IF EXISTS (SELECT * FROM Agendamento_Aula WHERE id_agendamento = @id_agendamento AND tipo_aula = 'Teorica' AND id_veiculo IS NULL)
        PRINT 'OK      M2 sp_MarcarAula marca uma aula teórica sem veículo';
    ELSE
        PRINT 'FALHOU  M2 sp_MarcarAula marca uma aula teórica sem veículo: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M2 sp_MarcarAula marca uma aula teórica sem veículo: ' + ERROR_MESSAGE();
END CATCH;

-- M3) falha 50040: uma aula teórica com veículo
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Teorica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M3 sp_MarcarAula recusa uma aula teórica com veículo: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50040
        PRINT 'OK      M3 sp_MarcarAula recusa uma aula teórica com veículo (50040)';
    ELSE
        PRINT 'FALHOU  M3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M4) falha 50041: uma aula prática sem veículo
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = NULL, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M4 sp_MarcarAula recusa uma aula prática sem veículo: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50041
        PRINT 'OK      M4 sp_MarcarAula recusa uma aula prática sem veículo (50041)';
    ELSE
        PRINT 'FALHOU  M4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M5) falha 50042: uma data passada
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-16', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M5 sp_MarcarAula recusa uma data passada: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50042
        PRINT 'OK      M5 sp_MarcarAula recusa uma data passada (50042)';
    ELSE
        PRINT 'FALHOU  M5 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M6) falha 50043: um instrutor com a carteira caducada nessa data
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 2, @id_veiculo = 1, @id_bloco = 1, @data = '2027-07-06', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M6 sp_MarcarAula recusa um instrutor com a carteira caducada nessa data: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50043
        PRINT 'OK      M6 sp_MarcarAula recusa um instrutor com a carteira caducada nessa data (50043)';
    ELSE
        PRINT 'FALHOU  M6 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M7) falha 50044: um instrutor sem disponibilidade nesse dia
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 2, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-23', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M7 sp_MarcarAula recusa um instrutor sem disponibilidade nesse dia: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50044
        PRINT 'OK      M7 sp_MarcarAula recusa um instrutor sem disponibilidade nesse dia (50044)';
    ELSE
        PRINT 'FALHOU  M7 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M8) falha 50045: um instrutor que já tem aula nesse bloco
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M8 sp_MarcarAula recusa um instrutor que já tem aula nesse bloco: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50045
        PRINT 'OK      M8 sp_MarcarAula recusa um instrutor que já tem aula nesse bloco (50045)';
    ELSE
        PRINT 'FALHOU  M8 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M9) falha 50046: um veículo que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = -1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M9 sp_MarcarAula recusa um veículo que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50046
        PRINT 'OK      M9 sp_MarcarAula recusa um veículo que não existe (50046)';
    ELSE
        PRINT 'FALHOU  M9 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M10) falha 50047: um veículo de outra categoria
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M10 sp_MarcarAula recusa um veículo de outra categoria: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50047
        PRINT 'OK      M10 sp_MarcarAula recusa um veículo de outra categoria (50047)';
    ELSE
        PRINT 'FALHOU  M10 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M11) falha 50048: um veículo que não está ativo
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 3, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M11 sp_MarcarAula recusa um veículo que não está ativo: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50048
        PRINT 'OK      M11 sp_MarcarAula recusa um veículo que não está ativo (50048)';
    ELSE
        PRINT 'FALHOU  M11 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M12) falha 50049: um veículo que já tem aula nesse bloco
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 2, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 3;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M12 sp_MarcarAula recusa um veículo que já tem aula nesse bloco: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50049
        PRINT 'OK      M12 sp_MarcarAula recusa um veículo que já tem aula nesse bloco (50049)';
    ELSE
        PRINT 'FALHOU  M12 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M13) falha 50010: uma inscrição que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = -1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M13 sp_MarcarAula recusa uma inscrição que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50010
        PRINT 'OK      M13 sp_MarcarAula recusa uma inscrição que não existe (50010)';
    ELSE
        PRINT 'FALHOU  M13 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M14) falha 50033: uma inscrição que não está ativa
BEGIN TRY
    BEGIN TRAN;
    UPDATE Inscricao SET estado_inscricao = 'Cancelada' WHERE id_inscricao = 1;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M14 sp_MarcarAula recusa uma inscrição que não está ativa: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50033
        PRINT 'OK      M14 sp_MarcarAula recusa uma inscrição que não está ativa (50033)';
    ELSE
        PRINT 'FALHOU  M14 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M15) falha 50050: um aluno que não está inscrito na categoria
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M15 sp_MarcarAula recusa um aluno que não está inscrito na categoria: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50050
        PRINT 'OK      M15 sp_MarcarAula recusa um aluno que não está inscrito na categoria (50050)';
    ELSE
        PRINT 'FALHOU  M15 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M16) falha 50052: um aluno que já tem aula nesse dia e bloco
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Teorica', @id_categoria = 1, @id_instrutor = 2, @id_veiculo = NULL, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M16 sp_MarcarAula recusa um aluno que já tem aula nesse dia e bloco: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50052
        PRINT 'OK      M16 sp_MarcarAula recusa um aluno que já tem aula nesse dia e bloco (50052)';
    ELSE
        PRINT 'FALHOU  M16 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M17) falha 50053: passar das aulas a que o pacote dá direito
BEGIN TRY
    BEGIN TRAN;
    UPDATE Pacote SET qtd_aulas_praticas = 1 WHERE id_pacote = 1;
    UPDATE Agendamento_Aula SET estado = 'Cancelado' WHERE id_agendamento IN (SELECT id_agendamento FROM Agendamento_Inscricao WHERE id_inscricao = 1);
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 2, @data = '2026-11-24', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  M17 sp_MarcarAula recusa passar das aulas a que o pacote dá direito: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50053
        PRINT 'OK      M17 sp_MarcarAula recusa passar das aulas a que o pacote dá direito (50053)';
    ELSE
        PRINT 'FALHOU  M17 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- M18) marcação recusada não deixa aula nem auditoria
IF NOT EXISTS (SELECT * FROM Agendamento_Aula WHERE data = '2026-11-24')
   AND NOT EXISTS (SELECT * FROM Auditoria WHERE operacao = 'Marcar aula' AND detalhe LIKE '%24/11/2026%')
    PRINT 'OK      M18 uma marcação recusada não deixa nada gravado';
ELSE
    PRINT 'FALHOU  M18 uma marcação recusada não deixa nada gravado';

-- J1) passa: junta a Marta à aula de mota do Rui
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_JuntarAluno @id_agendamento = @id_agendamento, @id_inscricao = 3;
    IF dbo.fn_ContarAlunosAula(@id_agendamento) = 2 AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Juntar aluno à aula' AND id_registo = @id_agendamento)
        PRINT 'OK      J1 sp_JuntarAluno junta a Marta à aula de mota do Rui';
    ELSE
        PRINT 'FALHOU  J1 sp_JuntarAluno junta a Marta à aula de mota do Rui: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  J1 sp_JuntarAluno junta a Marta à aula de mota do Rui: ' + ERROR_MESSAGE();
END CATCH;

-- J2) falha 50054: uma aula que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_JuntarAluno @id_agendamento = -1, @id_inscricao = 3;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  J2 sp_JuntarAluno recusa uma aula que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50054
        PRINT 'OK      J2 sp_JuntarAluno recusa uma aula que não existe (50054)';
    ELSE
        PRINT 'FALHOU  J2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- J3) falha 50055: uma aula cancelada
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_CancelarAula @id_agendamento = @id_agendamento;
    EXEC dbo.sp_JuntarAluno @id_agendamento = @id_agendamento, @id_inscricao = 3;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  J3 sp_JuntarAluno recusa uma aula cancelada: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50055
        PRINT 'OK      J3 sp_JuntarAluno recusa uma aula cancelada (50055)';
    ELSE
        PRINT 'FALHOU  J3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- J4) falha 50056: uma aula que já passou
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC sp_set_session_context N'agora', '2026-12-01T08:00:00';
    EXEC dbo.sp_JuntarAluno @id_agendamento = @id_agendamento, @id_inscricao = 3;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  J4 sp_JuntarAluno recusa uma aula que já passou: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50056
        PRINT 'OK      J4 sp_JuntarAluno recusa uma aula que já passou (50056)';
    ELSE
        PRINT 'FALHOU  J4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';

-- J5) falha 50051: um aluno que já está na aula
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_JuntarAluno @id_agendamento = @id_agendamento, @id_inscricao = 2;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  J5 sp_JuntarAluno recusa um aluno que já está na aula: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50051
        PRINT 'OK      J5 sp_JuntarAluno recusa um aluno que já está na aula (50051)';
    ELSE
        PRINT 'FALHOU  J5 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- J6) falha 50002: o segundo aluno numa aula prática de carro
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_JuntarAluno @id_agendamento = @id_agendamento, @id_inscricao = 3;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  J6 sp_JuntarAluno recusa o segundo aluno numa aula prática de carro: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50002
        PRINT 'OK      J6 sp_JuntarAluno recusa o segundo aluno numa aula prática de carro (50002)';
    ELSE
        PRINT 'FALHOU  J6 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- RT1) passa: tira a Marta e o Rui continua na aula
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_JuntarAluno @id_agendamento = @id_agendamento, @id_inscricao = 3;
    EXEC dbo.sp_RetirarAluno @id_agendamento = @id_agendamento, @id_inscricao = 3;
    IF dbo.fn_ContarAlunosAula(@id_agendamento) = 1 AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Retirar aluno da aula' AND id_registo = @id_agendamento)
        PRINT 'OK      RT1 sp_RetirarAluno tira a Marta e o Rui continua na aula';
    ELSE
        PRINT 'FALHOU  RT1 sp_RetirarAluno tira a Marta e o Rui continua na aula: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  RT1 sp_RetirarAluno tira a Marta e o Rui continua na aula: ' + ERROR_MESSAGE();
END CATCH;

-- RT2) falha 50058: um aluno que não está na aula
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_RetirarAluno @id_agendamento = @id_agendamento, @id_inscricao = 3;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  RT2 sp_RetirarAluno recusa um aluno que não está na aula: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50058
        PRINT 'OK      RT2 sp_RetirarAluno recusa um aluno que não está na aula (50058)';
    ELSE
        PRINT 'FALHOU  RT2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- RT3) falha 50060: tirar o único aluno da aula
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_RetirarAluno @id_agendamento = @id_agendamento, @id_inscricao = 2;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  RT3 sp_RetirarAluno recusa tirar o único aluno da aula: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50060
        PRINT 'OK      RT3 sp_RetirarAluno recusa tirar o único aluno da aula (50060)';
    ELSE
        PRINT 'FALHOU  RT3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- RT4) falha 50059: tirar um aluno com presença registada
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_JuntarAluno @id_agendamento = @id_agendamento, @id_inscricao = 3;
    EXEC sp_set_session_context N'agora', '2026-11-24T08:00:00';
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 3, @presenca = 'Presente', @nota_instrutor = 4, @observacoes = NULL;
    EXEC dbo.sp_RetirarAluno @id_agendamento = @id_agendamento, @id_inscricao = 3;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  RT4 sp_RetirarAluno recusa tirar um aluno com presença registada: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50059
        PRINT 'OK      RT4 sp_RetirarAluno recusa tirar um aluno com presença registada (50059)';
    ELSE
        PRINT 'FALHOU  RT4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';

-- CA1) passa: cancela a aula e liberta o instrutor
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_CancelarAula @id_agendamento = @id_agendamento;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 3;
    IF EXISTS (SELECT * FROM Agendamento_Aula WHERE id_agendamento = @id_agendamento AND estado = 'Cancelado') AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Cancelar aula' AND id_registo = @id_agendamento)
        PRINT 'OK      CA1 sp_CancelarAula cancela a aula e liberta o instrutor';
    ELSE
        PRINT 'FALHOU  CA1 sp_CancelarAula cancela a aula e liberta o instrutor: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  CA1 sp_CancelarAula cancela a aula e liberta o instrutor: ' + ERROR_MESSAGE();
END CATCH;

-- CA2) falha 50054: uma aula que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_CancelarAula @id_agendamento = -1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  CA2 sp_CancelarAula recusa uma aula que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50054
        PRINT 'OK      CA2 sp_CancelarAula recusa uma aula que não existe (50054)';
    ELSE
        PRINT 'FALHOU  CA2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- CA3) falha 50055: cancelar duas vezes
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_CancelarAula @id_agendamento = @id_agendamento;
    EXEC dbo.sp_CancelarAula @id_agendamento = @id_agendamento;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  CA3 sp_CancelarAula recusa cancelar duas vezes: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50055
        PRINT 'OK      CA3 sp_CancelarAula recusa cancelar duas vezes (50055)';
    ELSE
        PRINT 'FALHOU  CA3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- CA4) falha 50061: uma aula com presenças registadas
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC sp_set_session_context N'agora', '2026-11-24T08:00:00';
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 1, @presenca = 'Presente', @nota_instrutor = 4, @observacoes = NULL;
    EXEC dbo.sp_CancelarAula @id_agendamento = @id_agendamento;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  CA4 sp_CancelarAula recusa uma aula com presenças registadas: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50061
        PRINT 'OK      CA4 sp_CancelarAula recusa uma aula com presenças registadas (50061)';
    ELSE
        PRINT 'FALHOU  CA4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';

-- D1) passa: com outro aluno na aula tira só esse aluno
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_JuntarAluno @id_agendamento = @id_agendamento, @id_inscricao = 3;
    EXEC dbo.sp_DesmarcarAula @id_agendamento = @id_agendamento, @id_inscricao = 2;
    IF dbo.fn_ContarAlunosAula(@id_agendamento) = 1
       AND EXISTS (SELECT * FROM Agendamento_Aula WHERE id_agendamento = @id_agendamento AND estado = 'Marcado')
        PRINT 'OK      D1 sp_DesmarcarAula com outro aluno na aula tira só esse aluno';
    ELSE
        PRINT 'FALHOU  D1 sp_DesmarcarAula com outro aluno na aula tira só esse aluno: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  D1 sp_DesmarcarAula com outro aluno na aula tira só esse aluno: ' + ERROR_MESSAGE();
END CATCH;

-- D2) falha 50054: uma aula que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_DesmarcarAula @id_agendamento = -1, @id_inscricao = 2;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  D2 sp_DesmarcarAula recusa uma aula que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50054
        PRINT 'OK      D2 sp_DesmarcarAula recusa uma aula que não existe (50054)';
    ELSE
        PRINT 'FALHOU  D2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- D3) falha 50058: um aluno que não está na aula
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_DesmarcarAula @id_agendamento = @id_agendamento, @id_inscricao = 3;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  D3 sp_DesmarcarAula recusa um aluno que não está na aula: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50058
        PRINT 'OK      D3 sp_DesmarcarAula recusa um aluno que não está na aula (50058)';
    ELSE
        PRINT 'FALHOU  D3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- D4) falha 50056: uma aula que já passou
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC sp_set_session_context N'agora', '2026-12-01T08:00:00';
    EXEC dbo.sp_DesmarcarAula @id_agendamento = @id_agendamento, @id_inscricao = 2;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  D4 sp_DesmarcarAula recusa uma aula que já passou: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50056
        PRINT 'OK      D4 sp_DesmarcarAula recusa uma aula que já passou (50056)';
    ELSE
        PRINT 'FALHOU  D4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';


PRINT '--- Stored procedure de presenças ---';

-- PR1) passa: regista a presença e a nota no dia da aula
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC sp_set_session_context N'agora', '2026-11-24T08:00:00';
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 1, @presenca = 'Presente', @nota_instrutor = 4, @observacoes = NULL;
    IF EXISTS (SELECT * FROM Aula_Realizada WHERE id_agendamento = @id_agendamento AND id_inscricao = 1 AND presenca = 'Presente' AND nota_instrutor = 4)
       AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Registar presença' AND id_registo = @id_agendamento)
        PRINT 'OK      PR1 sp_RegistarPresenca regista a presença e a nota no dia da aula';
    ELSE
        PRINT 'FALHOU  PR1 sp_RegistarPresenca regista a presença e a nota no dia da aula: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  PR1 sp_RegistarPresenca regista a presença e a nota no dia da aula: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';

-- PR2) falha 50090: uma presença fora da lista
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC sp_set_session_context N'agora', '2026-11-24T08:00:00';
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 1, @presenca = 'Atrasado', @nota_instrutor = NULL, @observacoes = NULL;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  PR2 sp_RegistarPresenca recusa uma presença fora da lista: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50090
        PRINT 'OK      PR2 sp_RegistarPresenca recusa uma presença fora da lista (50090)';
    ELSE
        PRINT 'FALHOU  PR2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';

-- PR3) falha 50091: uma nota fora de 1 a 5
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC sp_set_session_context N'agora', '2026-11-24T08:00:00';
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 1, @presenca = 'Presente', @nota_instrutor = 6, @observacoes = NULL;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  PR3 sp_RegistarPresenca recusa uma nota fora de 1 a 5: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50091
        PRINT 'OK      PR3 sp_RegistarPresenca recusa uma nota fora de 1 a 5 (50091)';
    ELSE
        PRINT 'FALHOU  PR3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';

-- PR4) falha 50092: nota a quem faltou
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC sp_set_session_context N'agora', '2026-11-24T08:00:00';
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 1, @presenca = 'Faltou', @nota_instrutor = 3, @observacoes = NULL;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  PR4 sp_RegistarPresenca recusa nota a quem faltou: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50092
        PRINT 'OK      PR4 sp_RegistarPresenca recusa nota a quem faltou (50092)';
    ELSE
        PRINT 'FALHOU  PR4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';

-- PR5) falha 50054: uma aula que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPresenca @id_agendamento = -1, @id_inscricao = 1, @presenca = 'Presente', @nota_instrutor = 4, @observacoes = NULL;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  PR5 sp_RegistarPresenca recusa uma aula que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50054
        PRINT 'OK      PR5 sp_RegistarPresenca recusa uma aula que não existe (50054)';
    ELSE
        PRINT 'FALHOU  PR5 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- PR6) falha 50093: uma aula cancelada
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_CancelarAula @id_agendamento = @id_agendamento;
    EXEC sp_set_session_context N'agora', '2026-11-24T08:00:00';
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 1, @presenca = 'Presente', @nota_instrutor = 4, @observacoes = NULL;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  PR6 sp_RegistarPresenca recusa uma aula cancelada: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50093
        PRINT 'OK      PR6 sp_RegistarPresenca recusa uma aula cancelada (50093)';
    ELSE
        PRINT 'FALHOU  PR6 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';

-- PR7) falha 50094: uma aula que ainda não aconteceu
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 1, @presenca = 'Presente', @nota_instrutor = 4, @observacoes = NULL;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  PR7 sp_RegistarPresenca recusa uma aula que ainda não aconteceu: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50094
        PRINT 'OK      PR7 sp_RegistarPresenca recusa uma aula que ainda não aconteceu (50094)';
    ELSE
        PRINT 'FALHOU  PR7 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- PR8) falha 50058: um aluno que não está na aula
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC sp_set_session_context N'agora', '2026-11-24T08:00:00';
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 3, @presenca = 'Presente', @nota_instrutor = 4, @observacoes = NULL;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  PR8 sp_RegistarPresenca recusa um aluno que não está na aula: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50058
        PRINT 'OK      PR8 sp_RegistarPresenca recusa um aluno que não está na aula (50058)';
    ELSE
        PRINT 'FALHOU  PR8 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';

-- PR9) falha 50095: registar duas vezes
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC sp_set_session_context N'agora', '2026-11-24T08:00:00';
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 1, @presenca = 'Presente', @nota_instrutor = 4, @observacoes = NULL;
    EXEC dbo.sp_RegistarPresenca @id_agendamento = @id_agendamento, @id_inscricao = 1, @presenca = 'Faltou', @nota_instrutor = NULL, @observacoes = NULL;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  PR9 sp_RegistarPresenca recusa registar duas vezes: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50095
        PRINT 'OK      PR9 sp_RegistarPresenca recusa registar duas vezes (50095)';
    ELSE
        PRINT 'FALHOU  PR9 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;
EXEC sp_set_session_context N'agora', '2026-11-17T08:00:00';


PRINT '--- Stored procedures de inscrições ---';

-- N1) passa: cria a inscrição, as categorias do pacote e o primeiro pagamento
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = 'LA-TESTE-01', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    SELECT @id_inscricao = id_inscricao FROM Inscricao WHERE num_licenca_aprendizagem = 'LA-TESTE-01';
    IF (SELECT COUNT(*) FROM Inscricao_Categoria WHERE id_inscricao = @id_inscricao) = 1
       AND dbo.fn_TotalPago(@id_inscricao) = 100
       AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Inscrever' AND id_registo = @id_inscricao)
       AND EXISTS (SELECT * FROM Auditoria WHERE operacao = 'Registar pagamento' AND detalhe LIKE CONCAT('%inscrição ', @id_inscricao))
        PRINT 'OK      N1 sp_Inscrever cria a inscrição, as categorias do pacote e o primeiro pagamento';
    ELSE
        PRINT 'FALHOU  N1 sp_Inscrever cria a inscrição, as categorias do pacote e o primeiro pagamento: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  N1 sp_Inscrever cria a inscrição, as categorias do pacote e o primeiro pagamento: ' + ERROR_MESSAGE();
END CATCH;

-- N2) falha 50070: uma inscrição sem número de licença
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = '  ', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  N2 sp_Inscrever recusa uma inscrição sem número de licença: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50070
        PRINT 'OK      N2 sp_Inscrever recusa uma inscrição sem número de licença (50070)';
    ELSE
        PRINT 'FALHOU  N2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- N3) falha 50071: um número de licença repetido
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = 'LA-2026-0001', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  N3 sp_Inscrever recusa um número de licença repetido: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50071
        PRINT 'OK      N3 sp_Inscrever recusa um número de licença repetido (50071)';
    ELSE
        PRINT 'FALHOU  N3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- N4) falha 50072: uma segunda inscrição ativa no mesmo pacote
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 1, @num_licenca_aprendizagem = 'LA-TESTE-01', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  N4 sp_Inscrever recusa uma segunda inscrição ativa no mesmo pacote: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50072
        PRINT 'OK      N4 sp_Inscrever recusa uma segunda inscrição ativa no mesmo pacote (50072)';
    ELSE
        PRINT 'FALHOU  N4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- N5) falha 50073: um pacote sem categorias
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO Pacote (nome, qtd_aulas_teoricas, qtd_aulas_praticas, preco_total) VALUES ('Pacote por definir', 1, 1, 100);
    SET @id_pacote = SCOPE_IDENTITY();
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = @id_pacote, @num_licenca_aprendizagem = 'LA-TESTE-01', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  N5 sp_Inscrever recusa um pacote sem categorias: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50073
        PRINT 'OK      N5 sp_Inscrever recusa um pacote sem categorias (50073)';
    ELSE
        PRINT 'FALHOU  N5 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- N6) falha 50012: um primeiro pagamento sem valor
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = 'LA-TESTE-01', @data_licenca = '2026-06-01', @valor = 0, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  N6 sp_Inscrever recusa um primeiro pagamento sem valor: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50012
        PRINT 'OK      N6 sp_Inscrever recusa um primeiro pagamento sem valor (50012)';
    ELSE
        PRINT 'FALHOU  N6 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- N7) falha 50013: um primeiro pagamento já anulado
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = 'LA-TESTE-01', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Anulado';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  N7 sp_Inscrever recusa um primeiro pagamento já anulado: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50013
        PRINT 'OK      N7 sp_Inscrever recusa um primeiro pagamento já anulado (50013)';
    ELSE
        PRINT 'FALHOU  N7 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- N8) falha 50001: um primeiro pagamento acima do preço do pacote
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = 'LA-TESTE-01', @data_licenca = '2026-06-01', @valor = 600.01, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  N8 sp_Inscrever recusa um primeiro pagamento acima do preço do pacote: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50001
        PRINT 'OK      N8 sp_Inscrever recusa um primeiro pagamento acima do preço do pacote (50001)';
    ELSE
        PRINT 'FALHOU  N8 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- N9) inscrição recusada não fica gravada
IF NOT EXISTS (SELECT * FROM Inscricao WHERE num_licenca_aprendizagem = 'LA-TESTE-01')
    PRINT 'OK      N9 uma inscrição recusada não fica gravada';
ELSE
    PRINT 'FALHOU  N9 uma inscrição recusada não fica gravada';

-- AE1) passa: conclui uma inscrição sem aulas por dar
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = 'LA-TESTE-01', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    SELECT @id_inscricao = id_inscricao FROM Inscricao WHERE num_licenca_aprendizagem = 'LA-TESTE-01';
    EXEC dbo.sp_AlterarEstadoInscricao @id_inscricao = @id_inscricao, @estado_inscricao = 'Concluida';
    IF EXISTS (SELECT * FROM Inscricao WHERE id_inscricao = @id_inscricao AND estado_inscricao = 'Concluida')
       AND EXISTS (SELECT * FROM Auditoria WHERE operacao = 'Alterar estado da inscrição' AND id_registo = @id_inscricao AND detalhe = 'Ativa -> Concluida')
        PRINT 'OK      AE1 sp_AlterarEstadoInscricao conclui uma inscrição sem aulas por dar';
    ELSE
        PRINT 'FALHOU  AE1 sp_AlterarEstadoInscricao conclui uma inscrição sem aulas por dar: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AE1 sp_AlterarEstadoInscricao conclui uma inscrição sem aulas por dar: ' + ERROR_MESSAGE();
END CATCH;

-- AE2) falha 50074: um estado fora da lista
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AlterarEstadoInscricao @id_inscricao = 1, @estado_inscricao = 'Suspensa';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AE2 sp_AlterarEstadoInscricao recusa um estado fora da lista: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50074
        PRINT 'OK      AE2 sp_AlterarEstadoInscricao recusa um estado fora da lista (50074)';
    ELSE
        PRINT 'FALHOU  AE2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- AE3) falha 50010: uma inscrição que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AlterarEstadoInscricao @id_inscricao = -1, @estado_inscricao = 'Cancelada';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AE3 sp_AlterarEstadoInscricao recusa uma inscrição que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50010
        PRINT 'OK      AE3 sp_AlterarEstadoInscricao recusa uma inscrição que não existe (50010)';
    ELSE
        PRINT 'FALHOU  AE3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- AE4) falha 50075: fechar uma inscrição com aulas por dar
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = 'LA-TESTE-01', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    SELECT @id_inscricao = id_inscricao FROM Inscricao WHERE num_licenca_aprendizagem = 'LA-TESTE-01';
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = @id_inscricao;
    EXEC dbo.sp_AlterarEstadoInscricao @id_inscricao = @id_inscricao, @estado_inscricao = 'Cancelada';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AE4 sp_AlterarEstadoInscricao recusa fechar uma inscrição com aulas por dar: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50075
        PRINT 'OK      AE4 sp_AlterarEstadoInscricao recusa fechar uma inscrição com aulas por dar (50075)';
    ELSE
        PRINT 'FALHOU  AE4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- AE5) falha 50072: reativar quando já há outra ativa no pacote
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = 'LA-TESTE-01', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    SELECT @id_inscricao = id_inscricao FROM Inscricao WHERE num_licenca_aprendizagem = 'LA-TESTE-01';
    EXEC dbo.sp_AlterarEstadoInscricao @id_inscricao = @id_inscricao, @estado_inscricao = 'Cancelada';
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = 'LA-TESTE-02', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    EXEC dbo.sp_AlterarEstadoInscricao @id_inscricao = @id_inscricao, @estado_inscricao = 'Ativa';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AE5 sp_AlterarEstadoInscricao recusa reativar quando já há outra ativa no pacote: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50072
        PRINT 'OK      AE5 sp_AlterarEstadoInscricao recusa reativar quando já há outra ativa no pacote (50072)';
    ELSE
        PRINT 'FALHOU  AE5 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;


PRINT '--- Stored procedures de alunos ---';

-- AL1) passa: cria o aluno; o telefone vazio fica a NULL
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_CriarAluno @nome = '  Nuno Faria ', @nif = '299999999', @email = 'nuno@mail.pt', @telefone = '', @data_nascimento = '2004-05-20';
    SELECT @id_aluno = id_aluno FROM Aluno WHERE nif = '299999999';
    IF EXISTS (SELECT * FROM Aluno WHERE id_aluno = @id_aluno AND nome = 'Nuno Faria' AND telefone IS NULL) AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Criar aluno' AND id_registo = @id_aluno)
        PRINT 'OK      AL1 sp_CriarAluno cria o aluno; o telefone vazio fica a NULL';
    ELSE
        PRINT 'FALHOU  AL1 sp_CriarAluno cria o aluno; o telefone vazio fica a NULL: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AL1 sp_CriarAluno cria o aluno; o telefone vazio fica a NULL: ' + ERROR_MESSAGE();
END CATCH;

-- AL2) falha 50080: um aluno sem nome
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_CriarAluno @nome = '  ', @nif = '299999999', @email = 'nuno@mail.pt', @telefone = '', @data_nascimento = '2004-05-20';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AL2 sp_CriarAluno recusa um aluno sem nome: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50080
        PRINT 'OK      AL2 sp_CriarAluno recusa um aluno sem nome (50080)';
    ELSE
        PRINT 'FALHOU  AL2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- AL3) falha 50081: um NIF que não tem 9 algarismos
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_CriarAluno @nome = 'Nuno Faria', @nif = '29999999A', @email = 'nuno@mail.pt', @telefone = '', @data_nascimento = '2004-05-20';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AL3 sp_CriarAluno recusa um NIF que não tem 9 algarismos: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50081
        PRINT 'OK      AL3 sp_CriarAluno recusa um NIF que não tem 9 algarismos (50081)';
    ELSE
        PRINT 'FALHOU  AL3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- AL4) falha 50082: um email sem arroba
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_CriarAluno @nome = 'Nuno Faria', @nif = '299999999', @email = 'nuno.mail.pt', @telefone = '', @data_nascimento = '2004-05-20';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AL4 sp_CriarAluno recusa um email sem arroba: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50082
        PRINT 'OK      AL4 sp_CriarAluno recusa um email sem arroba (50082)';
    ELSE
        PRINT 'FALHOU  AL4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- AL5) falha 50083: uma data de nascimento que não é anterior a hoje
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_CriarAluno @nome = 'Nuno Faria', @nif = '299999999', @email = 'nuno@mail.pt', @telefone = '', @data_nascimento = '2026-11-17';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AL5 sp_CriarAluno recusa uma data de nascimento que não é anterior a hoje: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50083
        PRINT 'OK      AL5 sp_CriarAluno recusa uma data de nascimento que não é anterior a hoje (50083)';
    ELSE
        PRINT 'FALHOU  AL5 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- AL6) falha 50084: um NIF repetido
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_CriarAluno @nome = 'Nuno Faria', @nif = '234567890', @email = 'nuno@mail.pt', @telefone = '', @data_nascimento = '2004-05-20';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AL6 sp_CriarAluno recusa um NIF repetido: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50084
        PRINT 'OK      AL6 sp_CriarAluno recusa um NIF repetido (50084)';
    ELSE
        PRINT 'FALHOU  AL6 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- AL7) falha 50085: um email repetido
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_CriarAluno @nome = 'Nuno Faria', @nif = '299999999', @email = 'joana@mail.pt', @telefone = '', @data_nascimento = '2004-05-20';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AL7 sp_CriarAluno recusa um email repetido: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50085
        PRINT 'OK      AL7 sp_CriarAluno recusa um email repetido (50085)';
    ELSE
        PRINT 'FALHOU  AL7 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- AT1) passa: altera o aluno mantendo o seu NIF e email
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AlterarAluno @id_aluno = 1, @nome = 'Joana Silva Matos', @nif = '234567890', @email = 'joana@mail.pt', @telefone = '919999999', @data_nascimento = '2006-03-14';
    IF EXISTS (SELECT * FROM Aluno WHERE id_aluno = 1 AND nome = 'Joana Silva Matos' AND telefone = '919999999') AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Alterar aluno' AND id_registo = 1)
        PRINT 'OK      AT1 sp_AlterarAluno altera o aluno mantendo o seu NIF e email';
    ELSE
        PRINT 'FALHOU  AT1 sp_AlterarAluno altera o aluno mantendo o seu NIF e email: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AT1 sp_AlterarAluno altera o aluno mantendo o seu NIF e email: ' + ERROR_MESSAGE();
END CATCH;

-- AT2) falha 50086: um aluno que não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AlterarAluno @id_aluno = -1, @nome = 'Joana Silva Matos', @nif = '234567890', @email = 'joana@mail.pt', @telefone = '919999999', @data_nascimento = '2006-03-14';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AT2 sp_AlterarAluno recusa um aluno que não existe: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50086
        PRINT 'OK      AT2 sp_AlterarAluno recusa um aluno que não existe (50086)';
    ELSE
        PRINT 'FALHOU  AT2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- AT3) falha 50084: o NIF de outro aluno
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AlterarAluno @id_aluno = 1, @nome = 'Joana Silva Matos', @nif = '245678901', @email = 'joana@mail.pt', @telefone = '919999999', @data_nascimento = '2006-03-14';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  AT3 sp_AlterarAluno recusa o NIF de outro aluno: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50084
        PRINT 'OK      AT3 sp_AlterarAluno recusa o NIF de outro aluno (50084)';
    ELSE
        PRINT 'FALHOU  AT3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;


PRINT '--- Stored procedures de utilizadores ---';

-- UA1) passa: dá acesso à Marta (aluna 3) como Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_DefinirAcessoAluno @id_aluno = 3, @nome_utilizador = 'marta.teste', @hash_password = 'hash-de-teste', @salt = 'salt-de-teste';
    IF EXISTS (SELECT * FROM Utilizador WHERE id_aluno = 3 AND nome_utilizador = 'marta.teste' AND perfil = 'Cliente')
       AND (SELECT COUNT(*) FROM Utilizador WHERE id_aluno = 3) = 1 AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'funcionario' AND operacao = 'Definir acesso do aluno' AND id_registo = 3)
        PRINT 'OK      UA1 sp_DefinirAcessoAluno dá acesso à Marta (aluna 3) como Cliente';
    ELSE
        PRINT 'FALHOU  UA1 sp_DefinirAcessoAluno dá acesso à Marta (aluna 3) como Cliente: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  UA1 sp_DefinirAcessoAluno dá acesso à Marta (aluna 3) como Cliente: ' + ERROR_MESSAGE();
END CATCH;

-- UA2) passa: muda a conta que o aluno já tem, sem criar outra
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_DefinirAcessoAluno @id_aluno = 1, @nome_utilizador = 'joana.nova', @hash_password = 'hash-de-teste', @salt = 'salt-de-teste';
    IF (SELECT COUNT(*) FROM Utilizador WHERE id_aluno = 1) = 1
       AND EXISTS (SELECT * FROM Utilizador WHERE id_aluno = 1 AND nome_utilizador = 'joana.nova' AND hash_password = 'hash-de-teste')
        PRINT 'OK      UA2 sp_DefinirAcessoAluno muda a conta que o aluno já tem, sem criar outra';
    ELSE
        PRINT 'FALHOU  UA2 sp_DefinirAcessoAluno muda a conta que o aluno já tem, sem criar outra: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  UA2 sp_DefinirAcessoAluno muda a conta que o aluno já tem, sem criar outra: ' + ERROR_MESSAGE();
END CATCH;

-- UA3) falha 50096: um nome de utilizador vazio
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_DefinirAcessoAluno @id_aluno = 3, @nome_utilizador = '', @hash_password = 'hash-de-teste', @salt = 'salt-de-teste';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  UA3 sp_DefinirAcessoAluno recusa um nome de utilizador vazio: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50096
        PRINT 'OK      UA3 sp_DefinirAcessoAluno recusa um nome de utilizador vazio (50096)';
    ELSE
        PRINT 'FALHOU  UA3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- UA4) falha 50097: um nome que já é de outra conta
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_DefinirAcessoAluno @id_aluno = 3, @nome_utilizador = 'joana', @hash_password = 'hash-de-teste', @salt = 'salt-de-teste';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  UA4 sp_DefinirAcessoAluno recusa um nome que já é de outra conta: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50097
        PRINT 'OK      UA4 sp_DefinirAcessoAluno recusa um nome que já é de outra conta (50097)';
    ELSE
        PRINT 'FALHOU  UA4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- EN1) passa: regista uma entrada aceite
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarEntrada @nome_utilizador = 'funcionario', @id_utilizador = 1;
    IF EXISTS (SELECT * FROM Auditoria WHERE operacao = 'Entrar' AND utilizador = 'funcionario' AND perfil = 'Funcionario' AND id_registo = 1)
        PRINT 'OK      EN1 sp_RegistarEntrada regista uma entrada aceite';
    ELSE
        PRINT 'FALHOU  EN1 sp_RegistarEntrada regista uma entrada aceite: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  EN1 sp_RegistarEntrada regista uma entrada aceite: ' + ERROR_MESSAGE();
END CATCH;

-- EN2) passa: regista uma entrada recusada, mesmo de quem não existe
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarEntrada @nome_utilizador = 'intruso', @id_utilizador = NULL;
    IF EXISTS (SELECT * FROM Auditoria WHERE operacao = 'Entrada recusada' AND utilizador = 'intruso' AND perfil IS NULL)
        PRINT 'OK      EN2 sp_RegistarEntrada regista uma entrada recusada, mesmo de quem não existe';
    ELSE
        PRINT 'FALHOU  EN2 sp_RegistarEntrada regista uma entrada recusada, mesmo de quem não existe: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  EN2 sp_RegistarEntrada regista uma entrada recusada, mesmo de quem não existe: ' + ERROR_MESSAGE();
END CATCH;

-- (sp_RegistarEntrada não tem regras: nada a falhar)


PRINT '--- Perfil Cliente e ligação sem sessão (50020 e 50021) ---';

-- Utilizador: Joana (2, Cliente, inscrição 1)
EXEC sp_set_session_context N'id_utilizador', 2;
EXEC sp_set_session_context N'perfil', 'Cliente';

-- X1) passa: o Cliente marca uma aula para a sua inscrição e fica na auditoria com o seu nome
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    IF EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'joana' AND perfil = 'Cliente' AND operacao = 'Marcar aula' AND id_registo = @id_agendamento)
        PRINT 'OK      X1 o Cliente marca uma aula para a sua inscrição e fica na auditoria com o seu nome';
    ELSE
        PRINT 'FALHOU  X1 o Cliente marca uma aula para a sua inscrição e fica na auditoria com o seu nome: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X1 o Cliente marca uma aula para a sua inscrição e fica na auditoria com o seu nome: ' + ERROR_MESSAGE();
END CATCH;

-- X2) passa: o Cliente desmarca a sua aula; sozinho na aula, ela fica cancelada
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    SELECT @id_agendamento = MAX(id_agendamento) FROM Agendamento_Aula;
    EXEC dbo.sp_DesmarcarAula @id_agendamento = @id_agendamento, @id_inscricao = 1;
    IF EXISTS (SELECT * FROM Agendamento_Aula WHERE id_agendamento = @id_agendamento AND estado = 'Cancelado')
       AND EXISTS (SELECT * FROM Auditoria WHERE utilizador = 'joana' AND operacao = 'Desmarcar aula' AND detalhe LIKE '%aula cancelada')
        PRINT 'OK      X2 o Cliente desmarca a sua aula; sozinho na aula, ela fica cancelada';
    ELSE
        PRINT 'FALHOU  X2 o Cliente desmarca a sua aula; sozinho na aula, ela fica cancelada: os dados não ficaram como esperado';
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X2 o Cliente desmarca a sua aula; sozinho na aula, ela fica cancelada: ' + ERROR_MESSAGE();
END CATCH;

-- X3) falha 50020: o Cliente que marca para a inscrição de outro aluno
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 2, @id_instrutor = 1, @id_veiculo = 2, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 2;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X3 sp_MarcarAula recusa o Cliente que marca para a inscrição de outro aluno: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X3 sp_MarcarAula recusa o Cliente que marca para a inscrição de outro aluno (50020)';
    ELSE
        PRINT 'FALHOU  X3 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X4) falha 50020: o Cliente que desmarca a inscrição de outro aluno
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_DesmarcarAula @id_agendamento = 1, @id_inscricao = 2;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X4 sp_DesmarcarAula recusa o Cliente que desmarca a inscrição de outro aluno: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X4 sp_DesmarcarAula recusa o Cliente que desmarca a inscrição de outro aluno (50020)';
    ELSE
        PRINT 'FALHOU  X4 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X5) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPagamento @id_inscricao = 1, @valor = 10.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X5 sp_RegistarPagamento recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X5 sp_RegistarPagamento recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X5 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X6) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_ConfirmarPagamento @id_pagamento = 3;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X6 sp_ConfirmarPagamento recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X6 sp_ConfirmarPagamento recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X6 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X7) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AnularPagamento @id_pagamento = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X7 sp_AnularPagamento recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X7 sp_AnularPagamento recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X7 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X8) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarExame @id_inscricao = 1, @id_categoria = 1, @tipo_exame = 'Teorico', @data_hora = '2027-06-01T10:00:00', @centro_exame = 'IMT Aveiro', @taxa_imt_paga = 0;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X8 sp_MarcarExame recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X8 sp_MarcarExame recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X8 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X9) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarResultadoExame @id_exame = 1, @resultado = 'Aprovado';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X9 sp_RegistarResultadoExame recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X9 sp_RegistarResultadoExame recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X9 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X10) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarTaxaImt @id_exame = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X10 sp_RegistarTaxaImt recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X10 sp_RegistarTaxaImt recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X10 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X11) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_JuntarAluno @id_agendamento = 1, @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X11 sp_JuntarAluno recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X11 sp_JuntarAluno recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X11 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X12) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RetirarAluno @id_agendamento = 1, @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X12 sp_RetirarAluno recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X12 sp_RetirarAluno recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X12 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X13) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_CancelarAula @id_agendamento = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X13 sp_CancelarAula recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X13 sp_CancelarAula recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X13 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X14) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPresenca @id_agendamento = 1, @id_inscricao = 1, @presenca = 'Presente', @nota_instrutor = 5, @observacoes = NULL;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X14 sp_RegistarPresenca recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X14 sp_RegistarPresenca recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X14 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X15) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_Inscrever @id_aluno = 1, @id_pacote = 2, @num_licenca_aprendizagem = 'LA-TESTE-01', @data_licenca = '2026-06-01', @valor = 100.00, @metodo_pagamento = 'MBWay', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X15 sp_Inscrever recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X15 sp_Inscrever recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X15 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X16) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AlterarEstadoInscricao @id_inscricao = 1, @estado_inscricao = 'Concluida';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X16 sp_AlterarEstadoInscricao recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X16 sp_AlterarEstadoInscricao recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X16 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X17) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_CriarAluno @nome = 'Nuno Faria', @nif = '299999999', @email = 'nuno@mail.pt', @telefone = NULL, @data_nascimento = '2004-05-20';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X17 sp_CriarAluno recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X17 sp_CriarAluno recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X17 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X18) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_AlterarAluno @id_aluno = 1, @nome = 'Joana', @nif = '234567890', @email = 'joana@mail.pt', @telefone = NULL, @data_nascimento = '2006-03-14';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X18 sp_AlterarAluno recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X18 sp_AlterarAluno recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X18 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- X19) falha 50020: o perfil Cliente
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_DefinirAcessoAluno @id_aluno = 1, @nome_utilizador = 'joana', @hash_password = 'hash-de-teste', @salt = 'salt-de-teste';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  X19 sp_DefinirAcessoAluno recusa o perfil Cliente: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50020
        PRINT 'OK      X19 sp_DefinirAcessoAluno recusa o perfil Cliente (50020)';
    ELSE
        PRINT 'FALHOU  X19 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- Sem sessão
EXEC sp_set_session_context N'id_utilizador', NULL;
EXEC sp_set_session_context N'perfil', NULL;

-- S1) falha 50021: uma ligação sem sessão iniciada
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_MarcarAula @tipo_aula = 'Pratica', @id_categoria = 1, @id_instrutor = 1, @id_veiculo = 1, @id_bloco = 1, @data = '2026-11-24', @id_inscricao = 1;
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  S1 sp_MarcarAula recusa uma ligação sem sessão iniciada: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50021
        PRINT 'OK      S1 sp_MarcarAula recusa uma ligação sem sessão iniciada (50021)';
    ELSE
        PRINT 'FALHOU  S1 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- S2) falha 50021: uma ligação sem sessão iniciada
BEGIN TRY
    BEGIN TRAN;
    EXEC dbo.sp_RegistarPagamento @id_inscricao = 1, @valor = 10.00, @metodo_pagamento = 'Multibanco', @estado_pagamento = 'Pago';
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'FALHOU  S2 sp_RegistarPagamento recusa uma ligação sem sessão iniciada: devia ter sido recusado';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    IF ERROR_NUMBER() = 50021
        PRINT 'OK      S2 sp_RegistarPagamento recusa uma ligação sem sessão iniciada (50021)';
    ELSE
        PRINT 'FALHOU  S2 recusado por outro erro: ' + ERROR_MESSAGE();
END CATCH;

-- Repor a ligação
EXEC sp_set_session_context N'agora', NULL;
EXEC sp_set_session_context N'perfil', NULL;
EXEC sp_set_session_context N'id_utilizador', NULL;
GO
