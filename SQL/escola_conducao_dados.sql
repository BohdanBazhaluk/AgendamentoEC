-- Dados iniciais
-- Correr depois do ddl
USE AgendamentoEC;

INSERT INTO Categoria_Carta (sigla, descricao, max_alunos_pratica) VALUES ('B', 'Ligeiros de passageiros', 1);
INSERT INTO Categoria_Carta (sigla, descricao, max_alunos_pratica) VALUES ('A1', 'Motociclos ate 125cc', 2);

INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Joana Silva', '234567890', 'joana@mail.pt', '912345678', '2006-03-14');
INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Rui Costa', '245678901', 'rui@mail.pt', '913456789', '2004-11-02');
INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Marta Pires', '256789012', 'marta@mail.pt', '914567890', '2005-07-21');

-- Contas (utilizador / palavra-passe):
--   funcionario / Escola#2026    joana / Joana#2026    rui / Rui#2026
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('funcionario', 'Funcionario', NULL, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('joana', 'Cliente', 1, 'vT+93EgkOV9rLIHZy2VidVeuYgOlR5CeH2VNDjEqX1Q=', 'jlC4SohyMDjurPK54OmC0g==');
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('rui', 'Cliente', 2, '7iF9zs2JuQgS++7Ax7lPqZLt9r1tnwPkIdEY3k8huxc=', 'epVRMrZh/thmk3BxZDVbsg==');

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
INSERT INTO Veiculo (id_categoria, matricula, marca, modelo, estado, data_proxima_inspecao)
VALUES (1, 'EE-56-FF', 'Peugeot', '208', 'Manutencao', '2027-03-10');

INSERT INTO Bloco_Horario (hora_inicio, hora_fim) VALUES ('09:00', '09:50');
INSERT INTO Bloco_Horario (hora_inicio, hora_fim) VALUES ('10:00', '10:50');
INSERT INTO Bloco_Horario (hora_inicio, hora_fim) VALUES ('11:00', '11:50');

-- Carlos: seg a sex; Ana: ter a qui
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 1, 1);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 1, 2);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 1, 3);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 2, 1);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 2, 2);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 2, 3);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 3, 1);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 3, 2);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 3, 3);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 4, 1);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 4, 2);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 4, 3);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 5, 1);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 5, 2);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (1, 5, 3);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (2, 2, 1);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (2, 2, 2);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (2, 2, 3);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (2, 3, 1);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (2, 3, 2);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (2, 3, 3);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (2, 4, 1);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (2, 4, 2);
INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (2, 4, 3);

-- Joana: B, Rui: A1, Marta: B + A1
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

-- Um pagamento por inscrição
INSERT INTO Pagamento (id_inscricao, valor, data_pagamento, metodo_pagamento, estado_pagamento)
VALUES (1, 300.00, '2026-01-12', 'MBWay', 'Pago');
INSERT INTO Pagamento (id_inscricao, valor, data_pagamento, metodo_pagamento, estado_pagamento)
VALUES (2, 200.00, '2026-02-21', 'Multibanco', 'Pago');
INSERT INTO Pagamento (id_inscricao, valor, data_pagamento, metodo_pagamento, estado_pagamento)
VALUES (3, 250.00, '2026-03-06', 'Transferencia', 'Pendente');

-- Mais alunos: Sofia (B) e Diogo (A1)
INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Sofia Ramos', '267890123', 'sofia@mail.pt', '915678901', '2007-09-09');
INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Diogo Matos', '278901234', 'diogo@mail.pt', NULL, '2003-12-25');

INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca)
VALUES (4, 1, 'LA-2026-0004', '2026-04-02');
INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca)
VALUES (5, 2, 'LA-2026-0005', '2026-05-10');

INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (4, 1, 1);
INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (5, 2, 2);

INSERT INTO Pagamento (id_inscricao, valor, data_pagamento, metodo_pagamento, estado_pagamento)
VALUES (4, 425.00, '2026-04-03', 'Dinheiro', 'Pago');
INSERT INTO Pagamento (id_inscricao, valor, data_pagamento, metodo_pagamento, estado_pagamento)
VALUES (5, 100.00, '2026-05-11', 'MBWay', 'Pendente');

-- Aulas de exemplo (Sofia e Diogo): realizada, faltou, cancelada e por dar
-- Ids 101 a 105 e RESEED no fim, para os testes continuarem a começar nos agendamentos 1, 2, 3...
SET IDENTITY_INSERT Agendamento_Aula ON;
INSERT INTO Agendamento_Aula (id_agendamento, id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula, estado)
VALUES (101, 1, 1, 1, 1, '2026-12-01', 'Pratica', 'Marcado');
INSERT INTO Agendamento_Aula (id_agendamento, id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula, estado)
VALUES (102, 1, 1, 1, 1, '2026-12-10', 'Pratica', 'Cancelado');
INSERT INTO Agendamento_Aula (id_agendamento, id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula, estado)
VALUES (103, 1, 1, 1, 1, '2026-12-22', 'Pratica', 'Marcado');
INSERT INTO Agendamento_Aula (id_agendamento, id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula, estado)
VALUES (104, 2, 2, 2, 2, '2026-12-10', 'Pratica', 'Marcado');
INSERT INTO Agendamento_Aula (id_agendamento, id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula, estado)
VALUES (105, 2, 2, NULL, 3, '2026-12-17', 'Teorica', 'Marcado');
SET IDENTITY_INSERT Agendamento_Aula OFF;
DBCC CHECKIDENT ('Agendamento_Aula', RESEED, 0);

INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (101, 4, 1);
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (102, 4, 1);
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (103, 4, 1);
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (104, 5, 2);
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (105, 5, 2);

INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca, nota_instrutor, observacoes)
VALUES (101, 4, 'Presente', 4, 'Boa postura e controlo da embraiagem');
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca)
VALUES (104, 5, 'Faltou');
