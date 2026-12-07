-- Testes às restrições da base de dados
-- Correr por esta ordem, numa base de dados acabada de criar:
--   escola_conducao_ddl.sql -> escola_conducao_dados.sql -> este ficheiro
-- (os números dos agendamentos nos comentários contam com isso)
USE AgendamentoEC;


-- ====================== TÊM DE PASSAR ======================

-- 1) Aula prática no Clio (categoria B), com o Carlos, dia 17-11-2026 às 9h (agendamento 1), com a Joana
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 1, 1, 1, '2026-11-17', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (1, 1, 1);

-- 2) Aula teórica de A1, com a Ana, sem veículo, às 11h (agendamento 2), com o Rui
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 2, NULL, 3, '2026-11-17', 'Teorica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (2, 2, 2);

-- 3) Efetivação da aula da Joana
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca, nota_instrutor, observacoes)
VALUES (1, 1, 'Presente', 4, 'Boa evolucao no arranque em subida');

-- 4) Cancelar uma aula liberta o instrutor e o veículo:
--    o agendamento 3 é cancelado e o agendamento 4 ocupa o mesmo dia, bloco, instrutor e veículo
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 1, 1, 2, '2026-11-17', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (3, 1, 1);
UPDATE Agendamento_Aula SET estado = 'Cancelado' WHERE id_agendamento = 3;

INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 1, 1, 2, '2026-11-17', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (4, 1, 1);

-- 5) A Marta (pacote B + A1) pode ter aula na mota (agendamento 5) e no Clio (agendamento 6)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 2, 2, 3, '2026-11-18', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (5, 3, 2);

INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, 1, 2, '2026-11-18', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (6, 3, 1);

INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
VALUES (3, 2, 'Pratico', '2027-01-15T09:30:00', 'IMT Aveiro');

-- 6) Duas aulas teóricas no mesmo dia e bloco, com instrutores diferentes (agendamentos 7 e 8)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, NULL, 1, '2026-11-18', 'Teorica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (7, 1, 1);

INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 1, NULL, 1, '2026-11-18', 'Teorica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (8, 2, 2);

-- 7) Dois alunos na mesma aula de mota: o Rui junta-se à Marta no agendamento 5
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (5, 2, 2);

-- 8) A presença fica registada por aluno: na aula 5 a Marta esteve presente e o Rui faltou
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca, nota_instrutor)
VALUES (5, 3, 'Presente', 5);
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca)
VALUES (5, 2, 'Faltou');

-- 9) A validade da licença é calculada: data_licenca + 2 anos
SELECT id_inscricao, data_licenca, validade_licenca FROM Inscricao;


-- ====================== TÊM DE FALHAR ======================

-- 10) FK_Inscricao_Categoria_Pacote: dar a categoria A1 à Joana, cujo pacote (1) só tem a categoria B
INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (1, 2, 1);

-- 11) FK_Inscricao_Categoria_Inscricao: tentar contornar indicando outro pacote (o da inscrição 1 é o 1, não o 2)
INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (1, 2, 2);

-- 12) UX_Agendamento_instrutor: o Carlos já tem aula no dia 17 às 9h
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 1, 2, 1, '2026-11-17', 'Pratica');

-- 13) UX_Agendamento_veiculo: o Clio já está ocupado no dia 17 às 9h
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, 1, 1, '2026-11-17', 'Pratica');

-- 14) CK_Agendamento_veiculo: aula prática sem veículo
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, NULL, 3, '2026-11-19', 'Pratica');

-- 15) CK_Agendamento_veiculo: aula teórica com veículo
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, 1, 3, '2026-11-19', 'Teorica');

-- 16) FK_Agendamento_Veiculo: o Clio é da categoria B e a aula é de A1
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 2, 1, 3, '2026-11-19', 'Pratica');

-- 17) FK_Agend_Insc_Inscricao: a Joana só está inscrita em B e a aula 5 é de mota
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (5, 1, 2);

-- 18) FK_Agend_Insc_Agendamento: a aula 2 é de A1, não se pode alocar um aluno como se fosse de B
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (2, 3, 1);

-- 19) PK_Aula_Realizada: segunda efetivação da Joana na aula 1
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca) VALUES (1, 1, 'Faltou');

-- 20) FK_Aula_Realizada_Agend_Insc: registar a presença do Rui na aula 1, onde ele não está
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca) VALUES (1, 2, 'Presente');

-- 21) CK_Aula_Realizada_nota: a nota do instrutor vai de 1 a 5
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca, nota_instrutor) VALUES (4, 1, 'Presente', 6);

-- 22) CK_Exame_resultado: resultado de exame fora da lista
INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame, resultado)
VALUES (1, 1, 'Teorico', '2026-12-01T10:00:00', 'IMT Aveiro', 'Passou');

-- 23) FK_Exame_Inscricao_Categoria: exame de A1 para a Joana, que só está inscrita em B
INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
VALUES (1, 2, 'Pratico', '2026-12-01T10:00:00', 'IMT Aveiro');

-- 24) CK_Aluno_nif: o NIF só pode ter algarismos
INSERT INTO Aluno (nome, nif, email, data_nascimento)
VALUES ('Tiago Reis', '26789012A', 'tiago@mail.pt', '2005-01-30');

-- 25) UQ_Aluno_nif: já existe um aluno com este NIF (o da Joana)
INSERT INTO Aluno (nome, nif, email, data_nascimento)
VALUES ('Tiago Reis', '234567890', 'tiago@mail.pt', '2005-01-30');

-- 26) CK_Pagamento_valor: pagamento com valor zero
INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento) VALUES (1, 0, 'Dinheiro');

-- 27) CK_Pagamento_metodo: método de pagamento fora da lista
INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento) VALUES (1, 50.00, 'Cheque');

-- 28) CK_Categoria_Carta_max_alunos: uma aula prática tem pelo menos um aluno
INSERT INTO Categoria_Carta (sigla, descricao, max_alunos_pratica) VALUES ('C', 'Pesados de mercadorias', 0);


-- ====================== REGRAS ACRESCENTADAS: TÊM DE PASSAR ======================

-- 29) Depois de o exame prático de A1 da Marta ter resultado, pode marcar-se outro igual
UPDATE Exame SET resultado = 'Reprovado'
WHERE id_inscricao = 3 AND id_categoria = 2 AND tipo_exame = 'Pratico';
INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
VALUES (3, 2, 'Pratico', '2027-03-15T09:30:00', 'IMT Aveiro');

-- 30) Uma inscrição cancelada não impede outra no mesmo pacote (o Rui tinha desistido da carta A1 em 2025)
INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca, estado_inscricao)
VALUES (2, 2, 'LA-2025-0090', '2025-01-15', 'Cancelada');

-- 31) Pode haver vários funcionários (sem aluno) e a Marta ainda não tinha conta
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('secretaria', 'Funcionario', NULL, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('marta', 'Cliente', 3, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');


-- ====================== REGRAS ACRESCENTADAS: TÊM DE FALHAR ======================

-- 32) UX_Exame_pendente: a Marta já tem um exame prático de A1 à espera de resultado
INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
VALUES (3, 2, 'Pratico', '2027-04-20T09:30:00', 'IMT Aveiro');

-- 33) UX_Inscricao_ativa: o Rui já tem uma inscrição ativa no pacote da carta A1
INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca)
VALUES (2, 2, 'LA-2026-0091', '2026-06-01');

-- 34) CK_Utilizador_aluno: uma conta de cliente tem de pertencer a um aluno
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('cliente.sem.aluno', 'Cliente', NULL, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');

-- 35) CK_Utilizador_aluno: uma conta de funcionário não fica ligada a um aluno
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('funcionario.aluno', 'Funcionario', 3, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');

-- 36) UX_Utilizador_aluno: a Joana já tem conta
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('joana2', 'Cliente', 1, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');

-- 37) UQ_Utilizador_nome: o nome de utilizador não se repete
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('funcionario', 'Funcionario', NULL, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');

-- 38) CK_Utilizador_aluno: só existem os perfis Cliente e Funcionario
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('gerente', 'Gerente', NULL, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');
