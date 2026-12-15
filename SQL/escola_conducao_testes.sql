-- TESTES GERADOS COM AJUDA DE IA
-- Testes às restrições (base de dados nova: ddl -> dados -> este ficheiro)
USE AgendamentoEC;


-- === TÊM DE PASSAR ===

-- 1) Aula prática de B (agendamento 1), com a Joana
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 1, 1, 1, '2026-11-17', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (1, 1, 1);

-- 2) Aula teórica de A1 (agendamento 2), com o Rui
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 2, NULL, 3, '2026-11-17', 'Teorica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (2, 2, 2);

-- 3) Registar a aula da Joana
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca, nota_instrutor, observacoes)
VALUES (1, 1, 'Presente', 4, 'Boa evolucao no arranque em subida');

-- 4) Aula cancelada liberta instrutor e veículo (3 cancelada, 4 ocupa o lugar)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 1, 1, 2, '2026-11-17', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (3, 1, 1);
UPDATE Agendamento_Aula SET estado = 'Cancelado' WHERE id_agendamento = 3;

INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 1, 1, 2, '2026-11-17', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (4, 1, 1);

-- 5) Marta: aula de mota (5) e de carro (6)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 2, 2, 3, '2026-11-18', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (5, 3, 2);

INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, 1, 2, '2026-11-18', 'Pratica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (6, 3, 1);

INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
VALUES (3, 2, 'Pratico', '2027-01-15T09:30:00', 'IMT Aveiro');

-- 6) Duas aulas teóricas no mesmo bloco (7 e 8)
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, NULL, 1, '2026-11-18', 'Teorica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (7, 1, 1);

INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 1, NULL, 1, '2026-11-18', 'Teorica');
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (8, 2, 2);

-- 7) Dois alunos na mesma aula de mota
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (5, 2, 2);

-- 8) Presença por aluno
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca, nota_instrutor)
VALUES (5, 3, 'Presente', 5);
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca)
VALUES (5, 2, 'Faltou');

-- 9) Validade da licença calculada
SELECT id_inscricao, data_licenca, validade_licenca FROM Inscricao;


-- === TÊM DE FALHAR ===

-- 10) FK_Inscricao_Categoria_Pacote: categoria fora do pacote
INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (1, 2, 1);

-- 11) FK_Inscricao_Categoria_Inscricao: pacote trocado
INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote) VALUES (1, 2, 2);

-- 12) UX_Agendamento_instrutor: instrutor ocupado
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 1, 2, 1, '2026-11-17', 'Pratica');

-- 13) UX_Agendamento_veiculo: veículo ocupado
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, 1, 1, '2026-11-17', 'Pratica');

-- 14) CK_Agendamento_veiculo: prática sem veículo
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, NULL, 3, '2026-11-19', 'Pratica');

-- 15) CK_Agendamento_veiculo: teórica com veículo
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (1, 2, 1, 3, '2026-11-19', 'Teorica');

-- 16) FK_Agendamento_Veiculo: veículo de outra categoria
INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
VALUES (2, 2, 1, 3, '2026-11-19', 'Pratica');

-- 17) FK_Agend_Insc_Inscricao: aluno não inscrito na categoria
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (5, 1, 2);

-- 18) FK_Agend_Insc_Agendamento: categoria diferente da aula
INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria) VALUES (2, 3, 1);

-- 19) PK_Aula_Realizada: presença repetida
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca) VALUES (1, 1, 'Faltou');

-- 20) FK_Aula_Realizada_Agend_Insc: aluno que não está na aula
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca) VALUES (1, 2, 'Presente');

-- 21) CK_Aula_Realizada_nota: nota fora de 1 a 5
INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca, nota_instrutor) VALUES (4, 1, 'Presente', 6);

-- 22) CK_Exame_resultado: resultado inválido
INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame, resultado)
VALUES (1, 1, 'Teorico', '2026-12-01T10:00:00', 'IMT Aveiro', 'Passou');

-- 23) FK_Exame_Inscricao_Categoria: categoria não inscrita
INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
VALUES (1, 2, 'Pratico', '2026-12-01T10:00:00', 'IMT Aveiro');

-- 24) CK_Aluno_nif: NIF com letras
INSERT INTO Aluno (nome, nif, email, data_nascimento)
VALUES ('Tiago Reis', '26789012A', 'tiago@mail.pt', '2005-01-30');

-- 25) UQ_Aluno_nif: NIF repetido
INSERT INTO Aluno (nome, nif, email, data_nascimento)
VALUES ('Tiago Reis', '234567890', 'tiago@mail.pt', '2005-01-30');

-- 26) CK_Pagamento_valor: valor zero
INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento) VALUES (1, 0, 'Dinheiro');

-- 27) CK_Pagamento_metodo: método inválido
INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento) VALUES (1, 50.00, 'Cheque');

-- 28) CK_Categoria_Carta_max_alunos: máximo zero
INSERT INTO Categoria_Carta (sigla, descricao, max_alunos_pratica) VALUES ('C', 'Pesados de mercadorias', 0);


-- === REGRAS ACRESCENTADAS: TÊM DE PASSAR ===

-- 29) Novo exame depois de o anterior ter resultado
UPDATE Exame SET resultado = 'Reprovado'
WHERE id_inscricao = 3 AND id_categoria = 2 AND tipo_exame = 'Pratico';
INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
VALUES (3, 2, 'Pratico', '2027-03-15T09:30:00', 'IMT Aveiro');

-- 30) Inscrição cancelada não impede outra no mesmo pacote
INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca, estado_inscricao)
VALUES (2, 2, 'LA-2025-0090', '2025-01-15', 'Cancelada');

-- 31) Vários funcionários e conta para a Marta
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('secretaria', 'Funcionario', NULL, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('marta', 'Cliente', 3, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');


-- === REGRAS ACRESCENTADAS: TÊM DE FALHAR ===

-- 32) UX_Exame_pendente: segundo exame pendente
INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame)
VALUES (3, 2, 'Pratico', '2027-04-20T09:30:00', 'IMT Aveiro');

-- 33) UX_Inscricao_ativa: segunda inscrição ativa no pacote
INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca)
VALUES (2, 2, 'LA-2026-0091', '2026-06-01');

-- 34) CK_Utilizador_aluno: cliente sem aluno
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('cliente.sem.aluno', 'Cliente', NULL, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');

-- 35) CK_Utilizador_aluno: funcionário com aluno
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('funcionario.aluno', 'Funcionario', 3, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');

-- 36) UX_Utilizador_aluno: aluno com duas contas
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('joana2', 'Cliente', 1, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');

-- 37) UQ_Utilizador_nome: nome repetido
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('funcionario', 'Funcionario', NULL, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');

-- 38) CK_Utilizador_aluno: perfil inválido
INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
VALUES ('gerente', 'Gerente', NULL, 'sxWJOPGJpjCbIHIdajIBAnqSpvfYGL6t3bNkPS904N4=', 'L9B8zv79fI/au69nk/RpDw==');
