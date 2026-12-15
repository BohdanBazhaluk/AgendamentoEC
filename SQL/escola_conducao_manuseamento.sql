-- Consultas e alterações de exemplo
-- Correr depois do testes.sql
USE AgendamentoEC;

-- Aulas marcadas por instrutor
SELECT i.nome AS Instrutor, COUNT(aa.id_agendamento) AS Total_Aulas_Agendadas
FROM Instrutor i
LEFT JOIN Agendamento_Aula aa ON i.id_instrutor = aa.id_instrutor AND aa.estado = 'Marcado'
GROUP BY i.id_instrutor, i.nome;

-- Inscrições dos alunos
SELECT a.nome AS Aluno, p.nome AS Pacote, i.estado_inscricao, i.data_licenca
FROM Aluno a
JOIN Inscricao i ON a.id_aluno = i.id_aluno
JOIN Pacote p ON i.id_pacote = p.id_pacote;

-- Total recebido por método
SELECT metodo_pagamento, SUM(valor) AS Total_Recebido
FROM Pagamento
WHERE estado_pagamento = 'Pago'
GROUP BY metodo_pagamento;

-- Alunos por aula
SELECT aa.id_agendamento, aa.data, c.sigla AS Categoria, COUNT(ai.id_inscricao) AS Numero_Alunos
FROM Agendamento_Aula aa
JOIN Categoria_Carta c ON aa.id_categoria = c.id_categoria
LEFT JOIN Agendamento_Inscricao ai ON aa.id_agendamento = ai.id_agendamento
GROUP BY aa.id_agendamento, aa.data, c.sigla;

-- Agenda de um instrutor num dia
SELECT bh.hora_inicio, bh.hora_fim, aa.tipo_aula, c.sigla AS Categoria, v.matricula
FROM Agendamento_Aula aa
JOIN Bloco_Horario bh ON aa.id_bloco = bh.id_bloco
JOIN Categoria_Carta c ON aa.id_categoria = c.id_categoria
LEFT JOIN Veiculo v ON aa.id_veiculo = v.id_veiculo
WHERE aa.id_instrutor = 2 AND aa.data = '2026-11-18' AND aa.estado = 'Marcado'
ORDER BY bh.hora_inicio;

-- Veículos livres num dia e bloco
SELECT v.id_veiculo, v.matricula, v.marca, v.modelo
FROM Veiculo v
WHERE v.id_categoria = 1 AND v.estado = 'Ativo'
  AND v.id_veiculo NOT IN (SELECT aa.id_veiculo
                           FROM Agendamento_Aula aa
                           WHERE aa.data = '2026-11-18' AND aa.id_bloco = 3
                             AND aa.estado = 'Marcado' AND aa.id_veiculo IS NOT NULL);

-- Total pago e valor em falta
SELECT a.nome AS Aluno, p.nome AS Pacote, p.preco_total, SUM(pg.valor) AS Total_Pago, p.preco_total - SUM(pg.valor) AS Em_Falta
FROM Inscricao i
JOIN Aluno a ON i.id_aluno = a.id_aluno
JOIN Pacote p ON i.id_pacote = p.id_pacote
JOIN Pagamento pg ON i.id_inscricao = pg.id_inscricao
WHERE pg.estado_pagamento = 'Pago'
GROUP BY i.id_inscricao, a.nome, p.nome, p.preco_total;

-- Inscrições sem pagamento
SELECT i.id_inscricao, a.nome AS Aluno
FROM Inscricao i
JOIN Aluno a ON i.id_aluno = a.id_aluno
WHERE NOT EXISTS (SELECT * FROM Pagamento pg
                  WHERE pg.id_inscricao = i.id_inscricao AND pg.estado_pagamento = 'Pago');

-- Aulas práticas dadas vs. do pacote
SELECT a.nome AS Aluno, p.qtd_aulas_praticas AS Aulas_Pacote, COUNT(*) AS Aulas_Realizadas
FROM Aula_Realizada ar
JOIN Agendamento_Aula aa ON ar.id_agendamento = aa.id_agendamento
JOIN Inscricao i ON ar.id_inscricao = i.id_inscricao
JOIN Aluno a ON i.id_aluno = a.id_aluno
JOIN Pacote p ON i.id_pacote = p.id_pacote
WHERE ar.presenca = 'Presente' AND aa.tipo_aula = 'Pratica'
GROUP BY i.id_inscricao, a.nome, p.qtd_aulas_praticas;

-- Registar taxa do IMT e resultado do exame
UPDATE Exame SET taxa_imt_paga = 1, resultado = 'Aprovado' WHERE id_exame = 1;

-- Cancelar aula
UPDATE Agendamento_Aula SET estado = 'Cancelado' WHERE id_agendamento = 6;

-- Juntar aluno à aula
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (7, 3, 1);

-- Retirar aluno da aula
DELETE FROM Agendamento_Inscricao WHERE id_agendamento = 7 AND id_inscricao = 3;

-- Contas e alunos
SELECT u.nome_utilizador, u.perfil, a.nome AS Aluno
FROM Utilizador u
LEFT JOIN Aluno a ON u.id_aluno = a.id_aluno
ORDER BY u.perfil, u.nome_utilizador;

-- Exames pendentes
SELECT a.nome AS Aluno, c.sigla AS Categoria, e.tipo_exame, e.data_hora, e.taxa_imt_paga
FROM Exame e
JOIN Inscricao i ON e.id_inscricao = i.id_inscricao
JOIN Aluno a ON i.id_aluno = a.id_aluno
JOIN Categoria_Carta c ON e.id_categoria = c.id_categoria
WHERE e.resultado = 'Pendente'
ORDER BY e.data_hora;

-- Auditoria por utilizador
SELECT utilizador, operacao, COUNT(*) AS Vezes, MAX(data_hora) AS Ultima_Vez
FROM Auditoria
GROUP BY utilizador, operacao
ORDER BY utilizador, operacao;
