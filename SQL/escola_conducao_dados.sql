-- Dados iniciais da escola
-- Correr depois do escola_conducao_ddl.sql, com as tabelas acabadas de criar
USE AgendamentoEC;

INSERT INTO Categoria_Carta (sigla, descricao, max_alunos_pratica) VALUES ('B', 'Ligeiros de passageiros', 1);
INSERT INTO Categoria_Carta (sigla, descricao, max_alunos_pratica) VALUES ('A1', 'Motociclos ate 125cc', 2);

INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Joana Silva', '234567890', 'joana@mail.pt', '912345678', '2006-03-14');
INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Rui Costa', '245678901', 'rui@mail.pt', '913456789', '2004-11-02');
INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
VALUES ('Marta Pires', '256789012', 'marta@mail.pt', '914567890', '2005-07-21');

-- contas para entrar na aplicação (a palavra-passe não está aqui, só o hash e o salt):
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

-- Carlos dá aulas de segunda a sexta; Ana só à terça, quarta e quinta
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

-- cada inscrição nasce com um pagamento
INSERT INTO Pagamento (id_inscricao, valor, data_pagamento, metodo_pagamento, estado_pagamento)
VALUES (1, 300.00, '2026-01-12', 'MBWay', 'Pago');
INSERT INTO Pagamento (id_inscricao, valor, data_pagamento, metodo_pagamento, estado_pagamento)
VALUES (2, 200.00, '2026-02-21', 'Multibanco', 'Pago');
INSERT INTO Pagamento (id_inscricao, valor, data_pagamento, metodo_pagamento, estado_pagamento)
VALUES (3, 250.00, '2026-03-06', 'Transferencia', 'Pendente');
