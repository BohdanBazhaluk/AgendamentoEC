-- Testes de Manuseamento de Dados - Escola de Condução
USE AgendamentoEC;

--consultar a quantidade de aulas agendadas por cada instrutor
SELECT i.nome AS Instrutor, COUNT(aa.id_agendamento) AS Total_Aulas_Agendadas
FROM Instrutor i
LEFT JOIN Agendamento_Aula aa ON i.id_instrutor = aa.id_instrutor
GROUP BY i.nome;

-- listar os alunos, os pacotes em que se inscreveram e o estado da inscrição
SELECT a.nome AS Aluno, p.nome AS Pacote, i.estado_inscricao, i.data_licenca
FROM Aluno a
JOIN Inscricao i ON a.id_aluno = i.id_aluno
JOIN Pacote p ON i.id_pacote = p.id_pacote;

-- verificar o valor total de pagamentos já efetuados e aprovados
SELECT metodo_pagamento, SUM(valor) AS Total_Recebido
FROM Pagamento
WHERE estado_pagamento = 'Pago'
GROUP BY metodo_pagamento;

-- contar quantos alunos estão alocados em cada agendamento
SELECT aa.id_agendamento, aa.data, c.sigla AS Categoria, COUNT(ai.id_inscricao) AS Numero_Alunos
FROM Agendamento_Aula aa
JOIN Categoria_Carta c ON aa.id_categoria = c.id_categoria
JOIN Agendamento_Inscricao ai ON aa.id_agendamento = ai.id_agendamento
GROUP BY aa.id_agendamento, aa.data, c.sigla;
