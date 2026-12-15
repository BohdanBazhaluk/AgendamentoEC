-- Triggers
USE AgendamentoEC;
GO

-- Pagamentos pagos não passam do preço do pacote
CREATE OR ALTER TRIGGER trg_Pagamento_TotalPago
ON Pagamento
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT *
               FROM Inscricao i
               JOIN Pacote p ON p.id_pacote = i.id_pacote
               WHERE i.id_inscricao IN (SELECT id_inscricao FROM inserted WHERE estado_pagamento = 'Pago')
                 AND dbo.fn_TotalPago(i.id_inscricao) > p.preco_total)
        THROW 50001, 'O pagamento ultrapassa o preço do pacote.', 1;
END;
GO

-- Aula prática não passa do máximo de alunos da categoria
CREATE OR ALTER TRIGGER trg_AgendamentoInscricao_LimiteAlunos
ON Agendamento_Inscricao
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT *
               FROM Agendamento_Aula aa
               JOIN Categoria_Carta c ON c.id_categoria = aa.id_categoria
               WHERE aa.id_agendamento IN (SELECT id_agendamento FROM inserted)
                 AND aa.tipo_aula = 'Pratica'
                 AND dbo.fn_ContarAlunosAula(aa.id_agendamento) > c.max_alunos_pratica)
        THROW 50002, 'A aula já tem o máximo de alunos desta categoria.', 1;
END;
GO

-- Exame não pode ser depois do fim da licença
CREATE OR ALTER TRIGGER trg_Exame_LicencaValida
ON Exame
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT *
               FROM inserted e
               JOIN Inscricao i ON i.id_inscricao = e.id_inscricao
               WHERE CAST(e.data_hora AS DATE) > i.validade_licenca)
        THROW 50003, 'A licença de aprendizagem expira antes da data do exame.', 1;
END;
GO
