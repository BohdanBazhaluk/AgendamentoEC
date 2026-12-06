# Plano de testes

Cada requisito é testado em dois níveis:

1. **Base de dados** — `SQL/escola_conducao_testes.sql` mostra que as restrições aceitam o que é válido e recusam o que não é, mesmo que alguém escreva diretamente nas tabelas.
2. **Aplicação** — o projeto `EscolaConducao.Testes` chama os serviços que os ecrãs usam e confirma que cada regra é recusada com a mensagem certa.

No fim há um roteiro manual para mostrar as regras nos ecrãs.

## 1. Requisitos e onde são testados

| # | Requisito | Garantido por | Testes SQL | Testes da aplicação |
|---|---|---|---|---|
| 1 | A licença de aprendizagem vale exatamente 2 anos | BD: coluna calculada `validade_licenca` | 9 | A licença de aprendizagem vale 2 anos |
| 2 | Com a licença expirada não se marcam exames | Aplicação | — | Exame até ao último dia da licença é marcado; Com a licença expirada não se marcam exames |
| 3 | Regista-se se a taxa do IMT do exame está paga | BD: `Exame.taxa_imt_paga` | — | A taxa do IMT fica registada como paga |
| 4 | O resultado do exame é Pendente, Aprovado, Reprovado ou Faltou | BD: `CK_Exame_resultado`; aplicação | 22 | O resultado só aceita Pendente, Aprovado, Reprovado ou Faltou |
| 5 | O exame é de uma categoria da inscrição | BD: `FK_Exame_Inscricao_Categoria`; aplicação | 5, 23 | O exame tem de ser de uma categoria da inscrição |
| 6 | O pacote define as aulas a que o aluno tem direito | Aplicação | — | O aluno não passa das aulas a que o pacote dá direito; Uma aula cancelada não conta para as aulas do pacote |
| 7 | Um instrutor não tem duas aulas no mesmo dia e bloco | BD: `UX_Agendamento_instrutor`; aplicação | 4, 6, 12 | O instrutor não tem duas aulas no mesmo dia e bloco; Cancelar uma aula liberta o instrutor e o veículo |
| 8 | Um veículo não tem duas aulas no mesmo dia e bloco | BD: `UX_Agendamento_veiculo`; aplicação | 4, 13 | O veículo não tem duas aulas no mesmo dia e bloco |
| 9 | Aula teórica sem veículo, aula prática com veículo | BD: `CK_Agendamento_veiculo`; aplicação | 2, 14, 15 | Aula teórica não usa veículo; Aula prática precisa de veículo |
| 10 | O veículo é da categoria da aula | BD: `FK_Agendamento_Veiculo`; aplicação | 16 | O veículo tem de ser da categoria da aula |
| 11 | O aluno está inscrito na categoria da aula | BD: `FK_Agend_Insc_Agendamento`, `FK_Agend_Insc_Inscricao`; aplicação | 5, 17, 18 | O aluno só entra em aulas de uma categoria em que está inscrito |
| 12 | Limite de alunos por aula: B = 1, A1 = 2, teórica sem limite | BD guarda o limite (`max_alunos_pratica`); aplicação conta | 7, 28 | Aula prática de ligeiros (B) só leva um aluno; Aula prática de mota (A1) leva dois alunos e recusa o terceiro; Aula teórica não tem limite de alunos |
| 13 | O aluno não tem duas aulas no mesmo dia e bloco | Aplicação | — | O aluno não tem duas aulas no mesmo dia e bloco; O aluno não entra duas vezes na mesma aula |
| 14 | O instrutor só dá aulas quando tem disponibilidade | Aplicação | — | O instrutor só dá aulas quando tem disponibilidade |
| 15 | Uma aula tem pelo menos um aluno | Aplicação | — | Aula prática válida fica marcada com o aluno; Uma aula não fica sem alunos; Uma marcação recusada não deixa nada gravado |
| 16 | A presença e a nota ficam por aluno, uma vez por aula | BD: chave e `CHECK` de `Aula_Realizada`; aplicação | 3, 8, 19, 20, 21 | os 8 testes de «Realização de aulas» |
| 17 | Uma inscrição nasce com um pagamento | Aplicação | — | Inscrever cria a inscrição, as categorias do pacote e o primeiro pagamento; Inscrição sem um primeiro pagamento válido não fica gravada |
| 18 | A soma dos pagamentos pagos não passa do preço do pacote | Aplicação | — | os 10 testes de «Pagamentos»; O primeiro pagamento não pode ultrapassar o preço do pacote |
| 19 | A inscrição só tem categorias do seu pacote | BD: `FK_Inscricao_Categoria_Pacote`, `FK_Inscricao_Categoria_Inscricao` | 10, 11 | Inscrever cria a inscrição, as categorias do pacote e o primeiro pagamento |
| 20 | NIF com 9 algarismos; NIF, email e licença não se repetem | BD: `CK_Aluno_nif`, `UQ_Aluno_nif`, `UQ_Aluno_email`, `UQ_Inscricao_licenca`; aplicação | 24, 25 | os 6 testes de «Alunos»; O número da licença não se repete |
| 21 | Valores de pagamento válidos | BD: `CK_Pagamento_valor`, `CK_Pagamento_metodo`; aplicação | 26, 27 | O valor do pagamento tem de ser positivo |

Regras acrescentadas por coerência com o modelo (não estavam nos requisitos):

| Regra | Testes da aplicação |
|---|---|
| O veículo tem de estar ativo | Veículo em manutenção não é marcado |
| A inscrição tem de estar ativa para marcar aulas e exames | Aluno com a inscrição cancelada não é marcado; Inscrição cancelada não marca exames |
| A carteira profissional do instrutor tem de ser válida na data da aula | Instrutor com a carteira profissional caducada não dá aulas |
| Uma aula cancelada fica fechada | Uma aula cancelada não aceita alunos; Não se regista presença numa aula cancelada; Uma aula só se cancela uma vez |
| Uma aula já realizada não se desfaz | Aula com presenças não pode ser cancelada nem perder esse aluno |

## 2. Testes à base de dados

Ficheiro: `SQL/escola_conducao_testes.sql`.

Como correr: numa base de dados acabada de criar, correr `escola_conducao_ddl.sql`, depois `escola_conducao_dados.sql` e depois este ficheiro, instrução a instrução.

Resultado esperado:

- **Testes 1 a 9 (têm de passar)**: todas as instruções correm sem erro. No fim ficam 8 agendamentos, um deles cancelado, e o teste 9 mostra a validade de cada licença (data da licença + 2 anos).
- **Testes 10 a 28 (têm de falhar)**: cada instrução dá erro e a mensagem do SQL Server refere a restrição escrita no comentário desse teste.

| Teste | O que tenta fazer | Restrição que recusa |
|---|---|---|
| 10 | dar à Joana uma categoria que o pacote dela não tem | `FK_Inscricao_Categoria_Pacote` |
| 11 | o mesmo, indicando outro pacote | `FK_Inscricao_Categoria_Inscricao` |
| 12 | segunda aula do Carlos no mesmo dia e bloco | `UX_Agendamento_instrutor` |
| 13 | segunda aula do Clio no mesmo dia e bloco | `UX_Agendamento_veiculo` |
| 14 | aula prática sem veículo | `CK_Agendamento_veiculo` |
| 15 | aula teórica com veículo | `CK_Agendamento_veiculo` |
| 16 | carro de categoria B numa aula de A1 | `FK_Agendamento_Veiculo` |
| 17 | aluna só de B numa aula de mota | `FK_Agend_Insc_Inscricao` |
| 18 | alocar um aluno com uma categoria que não é a da aula | `FK_Agend_Insc_Agendamento` |
| 19 | segunda efetivação do mesmo aluno na mesma aula | `PK_Aula_Realizada` |
| 20 | presença de um aluno que não está na aula | `FK_Aula_Realizada_Agend_Insc` |
| 21 | nota 6 | `CK_Aula_Realizada_nota` |
| 22 | resultado de exame «Passou» | `CK_Exame_resultado` |
| 23 | exame de A1 para uma inscrição só de B | `FK_Exame_Inscricao_Categoria` |
| 24 | NIF com uma letra | `CK_Aluno_nif` |
| 25 | NIF repetido | `UQ_Aluno_nif` |
| 26 | pagamento de 0 € | `CK_Pagamento_valor` |
| 27 | método de pagamento «Cheque» | `CK_Pagamento_metodo` |
| 28 | categoria com limite de 0 alunos | `CK_Categoria_Carta_max_alunos` |

## 3. Testes automáticos às regras da aplicação

Projeto: `EscolaConducao.Testes` (aplicação de consola, sem pacotes externos).

Como correr:

1. No `App.config` do projeto de testes, pôr a mesma ligação da aplicação, mas com a base de dados `AgendamentoEC_Testes`.
2. Botão direito no projeto, «Definir como Projeto de Arranque», e Ctrl+F5.

O que acontece:

- o programa cria a base de dados `AgendamentoEC_Testes` se ela não existir e corre lá o `escola_conducao_ddl.sql` (sem a linha `USE`);
- antes de cada teste apaga tudo e volta a inserir os mesmos dados de base (`DadosBase.cs`), por isso os testes não dependem uns dos outros;
- recusa-se a correr se o nome da base de dados não acabar em `_Testes`, para nunca apagar a base de dados verdadeira.

Resultado esperado: uma linha `[OK]` por teste e, no fim, `63 testes: 63 passaram, 0 falharam.`

| Grupo | Testes | Ficheiro |
|---|---|---|
| Alunos | 6 | `TestesAlunos.cs` |
| Inscrições | 7 | `TestesInscricoes.cs` |
| Marcação de aulas | 13 | `TestesAgendamentos.cs` |
| Alunos nas aulas | 11 | `TestesAgendamentos.cs` |
| Realização de aulas | 8 | `TestesAulas.cs` |
| Pagamentos | 10 | `TestesPagamentos.cs` |
| Exames | 8 | `TestesExames.cs` |

Dados de base usados pelos testes:

- categorias B (1 aluno por aula prática) e A1 (2 alunos);
- instrutores: Carlos, disponível de segunda a sexta; Ana, disponível só à terça e com a carteira válida até 30/06/2027;
- veículos: um carro de B ativo, uma mota de A1 ativa e um carro de B em manutenção;
- pacotes: B (850 €), A1, B + A1 e um pacote pequeno de B com 2 aulas práticas;
- inscrições: Joana e Bruno em B; Rui, Tiago e Inês em A1; Marta em B + A1; Sara no pacote pequeno; Pedro com a inscrição cancelada;
- todas as licenças são de 10/01/2026 (válidas até 10/01/2028) e a Joana já pagou 300 € dos 850 €.

## 4. Roteiro manual nos ecrãs

Para mostrar as regras ao vivo, com a base de dados só com o `escola_conducao_ddl.sql` e o `escola_conducao_dados.sql`.

**Alunos e inscrições**

| Passo | Resultado esperado |
|---|---|
| Novo; nome Sofia Antunes, NIF 267890123, email sofia@mail.pt; Guardar | a aluna aparece na lista |
| Novo; outro aluno com o NIF 234567890; Guardar | «Já existe um aluno com esse NIF.» |
| Com a Sofia selecionada: pacote Carta A1, licença LA-2026-0004, valor 0; Inscrever | «O valor do pagamento tem de ser maior do que zero.» e a inscrição não é criada |
| O mesmo com valor 150; Inscrever | a inscrição aparece, válida até 2 anos depois da data da licença |

**Agendamento de aulas** (dia 17/11/2026, uma terça-feira)

| Passo | Resultado esperado |
|---|---|
| Pratica, B, Carlos Gomes, AA-12-BB, 09:00, Joana; Marcar aula | a aula aparece com 1 aluno |
| O mesmo, com a aluna Marta | «O instrutor já tem uma aula marcada nesse dia e bloco.» |
| O mesmo, com a instrutora Ana Lopes | «O veículo já está ocupado nesse dia e bloco.» |
| Selecionar a aula das 09:00, escolher a Marta, Adicionar à aula | «A aula já tem o máximo de alunos desta categoria (1).» |
| Pratica, B, Carlos Gomes, EE-56-FF, 11:00, Joana | «O veículo não está ativo.» |
| Pratica, A1, Ana Lopes, CC-34-DD, 10:00, Rui | a aula de mota fica marcada |
| Selecionar a aula de mota, Adicionar a Marta e depois a Sofia | a Marta entra; a Sofia é recusada: «... máximo de alunos desta categoria (2).» |
| Teorica, B, Ana Lopes, 09:00, Marta; depois Adicionar a Joana | «O aluno já tem outra aula marcada nesse dia e bloco.» |
| Mudar o dia para 16/11/2026 (segunda) e marcar com a Ana Lopes | «O instrutor não tem disponibilidade nesse dia da semana e bloco.» |

**Realização de aulas** (dia 17/11/2026)

| Passo | Resultado esperado |
|---|---|
| Aula de mota; Rui: Presente, nota 4; Registar | a presença e a nota aparecem na linha do Rui |
| Marta: Faltou, sem nota; Registar | fica «Faltou» só na linha da Marta |
| Registar outra vez a presença do Rui | «A presença deste aluno nesta aula já foi registada.» |
| No ecrã de agendamento, cancelar a aula de mota | «A aula já tem presenças registadas, não pode ser cancelada.» |

**Pagamentos e exames** (inscrição da Joana: pacote de 850 €, 300 € pagos)

| Passo | Resultado esperado |
|---|---|
| Valor 600, Pago; Registar pagamento | «O pagamento ultrapassa o preço do pacote. Faltam pagar 550,00 €.» |
| Valor 550, Pendente; Registar pagamento | fica registado e o «Pago» continua em 300 € |
| Selecionar esse pagamento; Marcar o selecionado como pago | «Pago» passa a 850 € e «Em falta» a 0 € |
| Separador Exames: B, Teorico, 11/01/2028; Marcar exame | «A licença de aprendizagem expira em 10/01/2028. ...» |
| O mesmo para 10/01/2028 | o exame fica marcado, com o resultado Pendente |
| Resultado Aprovado, Guardar resultado; Registar a taxa do IMT como paga | o exame fica Aprovado e com a taxa paga |
