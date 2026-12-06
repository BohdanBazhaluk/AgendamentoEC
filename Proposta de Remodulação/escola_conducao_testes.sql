-- Correr depois do escola_conducao_ddl.sql atualizado

INSERT INTO Categoria_Carta (sigla, descricao) VALUES ('B', 'Ligeiros de passageiros');
INSERT INTO Categoria_Carta (sigla, descricao) VALUES ('A1', 'Motociclos ate 125cc');

INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Joana Silva', '234567890', 'joana@mail.pt', '912345678', '2006-03-14');
INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Rui Costa', '245678901', 'rui@mail.pt', '913456789', '2004-11-02');
INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Marta Pires', '256789012', 'marta@mail.pt', '914567890', '2005-07-21');

INSERT INTO Instrutor (nome, nif, email, num_carteira_prof, data_validade_carteira)
VALUES ('Carlos Gomes', '198765432', 'carlos@escola.pt', 'IMT-1001', '2028-01-31');
INSERT INTO Instrutor (nome, nif, email, num_carteira_prof, data_validade_carteira)
VALUES ('Ana Lopes', '187654321', 'ana@escola.pt', 'IMT-1002', '2027-06-30');

INSERT INTO Pacote (nome, qtd_aulas_teoricas, qtd_aulas_praticas, preco_total)
VALUES ('Carta B completa', 28, 32, 850.00);
INSERT INTO Pacote (nome, qtd_aulas_teoricas, qtd_aulas_praticas, preco_total)
VALUES ('Carta A1', 20, 20, 600.00);
INSERT INTO Pacote (nome, qtd_aulas_teoricas, qtd_aulas_praticas, preco_total)
VALUES ('Carta B + A1', 28, 48, 1250.00);

INSERT INTO Pacote_Categoria (id_pacote, id_categoria) VALUES (1, 1);
INSERT INTO Pacote_Categoria (id_pacote, id_categoria) VALUES (2, 2);
INSERT INTO Pacote_Categoria (id_pacote, id_categoria) VALUES (3, 1);
INSERT INTO Pacote_Categoria (id_pacote, id_categoria) VALUES (3, 2);

INSERT INTO Veiculo (id_categoria, matricula, marca, modelo, data_proxima_inspecao)
VALUES (1, 'AA-12-BB', 'Renault', 'Clio', '2027-05-01');
INSERT INTO Veiculo (id_categoria, matricula, marca, modelo, data_proxima_inspecao)
VALUES (2, 'CC-34-DD', 'Honda', 'CB125', '2027-02-15');

INSERT INTO Bloco_Horario (hora_inicio, hora_fim) VALUES ('09:00', '09:50');
INSERT INTO Bloco_Horario (hora_inicio, hora_fim) VALUES ('10:00', '10:50');
INSERT INTO Bloco_Horario (hora_inicio, hora_fim) VALUES ('11:00', '11:50');

-- Joana tira a carta B, Rui a A1, Marta o pacote combinado B + A1
INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca)
VALUES (1, 1, 'LA-2026-0001', '2026-01-10');
INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca)
VALUES (2, 2, 'LA-2026-0002', '2026-02-20');
INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca)
VALUES (3, 3, 'LA-2026-0003', '2026-03-05');

INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (1, 1, 1);
INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (2, 2, 2);
INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (3, 1, 3);
INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (3, 2, 3);

INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento, estado_pagamento)
VALUES (1, 300.00, 'MBWay', 'Pago');

INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 2, 1);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 2, 2);


-- ====================== MARCAÇÃO DAS AULAS  ======================

-- aula pratica no Clio (categoria B), com o Carlos, dia 17-11-2026 as 9h (Agendamento ID = 1)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 1, 1, 1, '2026-11-17', 'Pratica');
-- Adicionar a Joana (Inscricao 1) à aula 1
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao) VALUES (1, 1);

-- aula teorica do Rui, sem veiculo, as 11h (Agendamento ID = 2)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 2, NULL, 3, '2026-11-17', 'Teorica');
-- Adicionar o Rui (Inscricao 2) à aula 2
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao) VALUES (2, 2);

-- efetivacao da aula da Joana
INSERT INTO Aula_Realizada (id_agendamento, presenca, nota_instrutor, observacoes)
VALUES (1, 'Presente', 4, 'Boa evolucao no arranque em subida');


-- ====================== TESTES FALHAR ======================

-- 1) Dar a categoria A1 a Joana, cujo pacote (1) so tem a categoria B
INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (1, 2, 1);

-- 1b) Tentar contornar indicando outro pacote: o pacote da inscricao 1 e o 1, nao o 2
INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (1, 2, 2);

-- 2) Aula pratica de mota com instrutor 2 (Agendamento ID = 3)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 2, 2, 2, '2026-11-18', 'Pratica');

-- 3) O Carlos ja tem aula no dia 17 as 9h (sobreposicao de instrutor - FALHA GARANTIDA PELO INDEX)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 1, 2, 1, '2026-11-17', 'Pratica');

-- 4) O Clio ja esta ocupado no dia 17 as 9h (sobreposicao de veiculo - FALHA GARANTIDA PELO INDEX)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, 1, 1, '2026-11-17', 'Pratica');

-- 5) Aula pratica sem veiculo (FALHA GARANTIDA PELO CHECK)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, NULL, 3, '2026-11-18', 'Pratica');

-- 6) Aula teorica com veiculo (FALHA GARANTIDA PELO CHECK)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, 1, 3, '2026-11-18', 'Teorica');

-- 7) Resultado de exame fora da lista
INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame, resultado)
VALUES (1, 1, 'Teorico', '2026-12-01 10:00', 'IMT Aveiro', 'Passou');

-- 7b) Exame de A1 para a Joana, que so esta inscrita em B
INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
VALUES (1, 2, 'Pratico', '2026-12-01 10:00', 'IMT Aveiro');

-- 8) Segunda efetivacao do mesmo agendamento
INSERT INTO Aula_Realizada (id_agendamento, presenca) VALUES (1, 'Faltou');


-- ====================== TESTES QUE TÊM DE PASSAR ======================

-- 10) Cancelar a aula do Carlos liberta o bloco para outra marcacao
UPDATE Agendamento_Aula SET estado = 'Cancelado' WHERE id_agendamento = 1;
-- Novo agendamento no mesmo horário (ID = 4)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 1, 1, 1, '2026-11-17', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao) VALUES (4, 1);

-- 11) A Marta (pacote B + A1, Inscricao 3) pode ter aula na mota e no Clio
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 2, 2, 3, '2026-11-18', 'Pratica'); -- ID = 5
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao) VALUES (5, 3);

INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, 1, 2, '2026-11-18', 'Pratica'); -- ID = 6
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao) VALUES (6, 3);

INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
VALUES (3, 2, 'Pratico', '2027-01-15 09:30', 'IMT Aveiro');

-- 12) Duas aulas teoricas no mesmo bloco com instrutores diferentes
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, NULL, 2, '2026-11-17', 'Teorica'); -- ID = 7
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao) VALUES (7, 1);

INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 1, NULL, 2, '2026-11-17', 'Teorica'); -- ID = 8
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao) VALUES (8, 2);

-- 13) Duas inscrições (alunos) no MESMO agendamento de mota
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao) VALUES (5, 2);

SELECT id_inscricao, data_licenca, validade_licenca FROM Inscricao;