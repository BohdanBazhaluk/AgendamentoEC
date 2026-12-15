# Plano de testes

Cada requisito é testado em dois níveis:

1. **Base de dados** — `SQL/escola_conducao_testes.sql` mostra que as restrições aceitam o que é válido e recusam o que não é, mesmo que alguém escreva diretamente nas tabelas.
2. **Aplicação** — o projeto `EscolaConducao.Testes` chama os serviços que os ecrãs usam e confirma que cada regra é recusada com a mensagem certa.

No fim há um roteiro manual para mostrar as regras nos ecrãs, com uma parte para cada perfil.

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
| 22 | Não se marcam aulas nem se juntam alunos em datas passadas | Aplicação | — | Não se marcam aulas em datas passadas; Não se junta um aluno a uma aula que já passou |
| 23 | A presença só se regista a partir do dia da aula | Aplicação | — | Não se regista presença antes do dia da aula |
| 24 | O exame é marcado para uma data futura | Aplicação | — | Não se marcam exames em datas passadas |
| 25 | Só há um exame pendente por inscrição, categoria e tipo | BD: `UX_Exame_pendente`; aplicação | 29, 32 | Não há dois exames pendentes do mesmo tipo e categoria |
| 26 | O aluno só tem uma inscrição ativa em cada pacote | BD: `UX_Inscricao_ativa`; aplicação | 30, 33 | O aluno não tem duas inscrições ativas no mesmo pacote |
| 27 | Não se inscreve num pacote sem categorias | Aplicação | — | Não se inscreve num pacote sem categorias |
| 28 | Inscrição com aulas por dar não é fechada nem cancelada | Aplicação | — | Inscrição com aulas por dar não é fechada nem cancelada |
| 29 | Entra-se com utilizador e palavra-passe; a palavra-passe fica em hash com salt | BD: tabela `Utilizador`; aplicação | 31, 37 | os 5 testes de «Entrada na aplicação» |
| 30 | A conta de Cliente pertence a um aluno, a de Funcionário não; uma conta por aluno | BD: `CK_Utilizador_aluno`, `UX_Utilizador_aluno` | 31, 34, 35, 36, 38 | O funcionário define o acesso de um aluno e o aluno entra |
| 31 | O Cliente só lê o que é da sua inscrição | Aplicação: `Sessao` e filtro por `id_aluno` nas consultas | — | O cliente consulta as suas inscrições, pagamentos e exames; O cliente não lê dados de outro aluno; O cliente não vê as listagens do funcionário; No calendário o cliente só recebe as suas aulas |
| 32 | O Cliente não altera alunos, inscrições, pagamentos, exames nem presenças | Aplicação: `Sessao` | — | O cliente não altera alunos, inscrições, pagamentos, exames nem presenças |
| 33 | O Cliente marca e desmarca só as suas aulas, e só as que ainda não passaram | Aplicação | — | O cliente marca e desmarca as suas próprias aulas; O cliente não marca nem desmarca aulas de outro aluno; Desmarcar tira só o aluno quando há outro na aula; Não se desmarca uma aula que já passou ou com presença registada |
| 34 | O calendário só mostra como livres os instrutores e veículos sem aula nesse bloco | Aplicação | — | Instrutores e veículos ocupados não aparecem como livres |
| 35 | As operações críticas ficam na auditoria, com o utilizador da aplicação | BD: tabela `Auditoria`; aplicação | — | os 5 testes de «Auditoria» |

Regras acrescentadas por coerência com o modelo (não estavam nos requisitos):

| Regra | Testes da aplicação |
|---|---|
| O veículo tem de estar ativo | Veículo em manutenção não é marcado |
| A inscrição tem de estar ativa para marcar aulas e exames | Aluno com a inscrição cancelada não é marcado; Inscrição cancelada não marca exames |
| A carteira profissional do instrutor tem de ser válida na data da aula | Instrutor com a carteira profissional caducada não dá aulas |
| Uma aula cancelada fica fechada | Uma aula cancelada não aceita alunos; Não se regista presença numa aula cancelada; Uma aula só se cancela uma vez |
| Uma aula já realizada não se desfaz | Aula com presenças não pode ser cancelada nem perder esse aluno |

> **Depois da passagem das regras para a base de dados:** onde a tabela acima diz «aplicação», a regra está agora numa stored procedure ou num trigger (ver «Onde está cada regra» no `README.md`). Os testes automáticos da secção 3 são os mesmos e continuam a passar: chamam os serviços, que chamam as stored procedures.

## 2. Testes à base de dados

Ficheiro: `SQL/escola_conducao_testes.sql`.

Como correr: numa base de dados acabada de criar, correr `escola_conducao_ddl.sql`, depois `escola_conducao_dados.sql` e depois este ficheiro, instrução a instrução.

Resultado esperado:

- **Testes 1 a 9 (têm de passar)**: todas as instruções correm sem erro. No fim ficam 8 agendamentos, um deles cancelado, e o teste 9 mostra a validade de cada licença (data da licença + 2 anos).
- **Testes 10 a 28 (têm de falhar)**: cada instrução dá erro e a mensagem do SQL Server refere a restrição escrita no comentário desse teste.
- **Testes 29 a 31 (regras acrescentadas, têm de passar)**: correm sem erro. Ficam um segundo exame prático da Marta, uma inscrição cancelada do Rui e duas contas novas.
- **Testes 32 a 38 (regras acrescentadas, têm de falhar)**: como os testes 10 a 28.

Os testes novos estão no fim do ficheiro para os números dos agendamentos e dos testes antigos não mudarem.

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
| 32 | segundo exame prático de A1 da Marta ainda pendente | `UX_Exame_pendente` |
| 33 | segunda inscrição ativa do Rui no pacote da carta A1 | `UX_Inscricao_ativa` |
| 34 | conta de Cliente sem aluno | `CK_Utilizador_aluno` |
| 35 | conta de Funcionário ligada a um aluno | `CK_Utilizador_aluno` |
| 36 | segunda conta para a Joana | `UX_Utilizador_aluno` |
| 37 | nome de utilizador repetido | `UQ_Utilizador_nome` |
| 38 | perfil «Gerente» | `CK_Utilizador_aluno` |

### Testes às funções, aos triggers e às stored procedures

Ficheiro: `SQL/escola_conducao_testes_programacao.sql`. Corre-se no fim, depois de `ddl`, `dados`, `udf`, `triggers`, `sp` e, se quiserem, do `escola_conducao_testes.sql` (nunca antes deste, porque os números dos agendamentos mudavam).

- Cada teste escreve uma linha `OK` ou `FALHOU`. Resultado esperado: 144 linhas `OK` e nenhuma `FALHOU`.
- Os testes fixam o dia em terça-feira, 17/11/2026, às 8h, e o utilizador, pondo os valores no `SESSION_CONTEXT`.
- Cada teste corre dentro de uma transação que é desfeita no fim: o script pode repetir-se e não deixa dados.
- Testes U (funções), T (triggers: 50001, 50002, 50003), P/C/A (pagamentos), E/R/I (exames), M/J/RT/CA/D (aulas), PR (presenças), N/AE (inscrições), AL/AT (alunos), UA/EN (utilizadores), X/S (perfil Cliente e ligação sem sessão).
- Cada stored procedure e cada trigger tem pelo menos um caso que passa e um que é recusado; nos recusados o teste confirma o número do erro.
- As stored procedures que devolvem o número do registo novo mostram uma linha de resultados por chamada: é normal.

O `SQL/escola_conducao_seguranca.sql` (opcional) traz no fim quatro testes (G1 a G4): com a role `app_escola` lê-se uma tabela, a escrita direta é recusada (erro 229), a mesma escrita passa pela stored procedure e as stored procedures auxiliares não podem ser chamadas.

## 3. Testes automáticos às regras da aplicação

Projeto: `EscolaConducao.Testes` (aplicação de consola, sem pacotes externos).

Como correr:

1. No `App.config` do projeto de testes, pôr a mesma ligação da aplicação, mas com a base de dados `AgendamentoEC_Testes`.
2. Botão direito no projeto, «Definir como Projeto de Arranque», e Ctrl+F5.

O que acontece:

- o programa cria a base de dados `AgendamentoEC_Testes` se ela não existir e corre lá o `escola_conducao_ddl.sql` (sem a linha `USE`);
- antes de cada teste apaga tudo e volta a inserir os mesmos dados de base (`DadosBase.cs`), por isso os testes não dependem uns dos outros;
- antes de cada teste a sessão fica com o utilizador `funcionario` e o relógio da aplicação fica parado em terça-feira, 17/11/2026, às 8h (`Relogio.Agora`). Os testes do perfil Cliente entram com `joana` ou `rui`, e os que precisam de outro dia mudam o relógio;
- recusa-se a correr se o nome da base de dados não acabar em `_Testes`, para nunca apagar a base de dados verdadeira.

Resultado esperado: uma linha `[OK]` por teste e, no fim, `91 testes: 91 passaram, 0 falharam.`

| Grupo | Testes | Ficheiro |
|---|---|---|
| Alunos | 6 | `TestesAlunos.cs` |
| Inscrições | 10 | `TestesInscricoes.cs` |
| Marcação de aulas | 15 | `TestesAgendamentos.cs` |
| Alunos nas aulas | 12 | `TestesAgendamentos.cs` |
| Realização de aulas | 9 | `TestesAulas.cs` |
| Pagamentos | 10 | `TestesPagamentos.cs` |
| Exames | 10 | `TestesExames.cs` |
| Entrada na aplicação | 5 | `TestesPerfis.cs` |
| Perfil Cliente | 9 | `TestesPerfis.cs` |
| Auditoria | 5 | `TestesAuditoria.cs` |

Os 63 testes que já existiam não mudaram. Mudou só uma data em `DadosBase.cs`: a `Segunda` passou de 16/11 para 23/11/2026, porque o hoje dos testes é terça 17/11 e, com a regra nova, já não se marcam aulas no dia 16.

Dados de base usados pelos testes:

- categorias B (1 aluno por aula prática) e A1 (2 alunos);
- instrutores: Carlos, disponível de segunda a sexta; Ana, disponível só à terça e com a carteira válida até 30/06/2027;
- veículos: um carro de B ativo, uma mota de A1 ativa e um carro de B em manutenção;
- pacotes: B (850 €), A1, B + A1, um pacote pequeno de B com 2 aulas práticas e um pacote sem categorias;
- inscrições: Joana e Bruno em B; Rui, Tiago e Inês em A1; Marta em B + A1; Sara no pacote pequeno; Pedro com a inscrição cancelada;
- todas as licenças são de 10/01/2026 (válidas até 10/01/2028) e a Joana já pagou 300 € dos 850 €;
- contas: `funcionario` (Funcionário), `joana` e `rui` (Clientes), todas com a palavra-passe `Teste#2026`.

## 4. Roteiro manual nos ecrãs

Para mostrar as regras ao vivo, com a base de dados só com o `escola_conducao_ddl.sql` e o `escola_conducao_dados.sql`.

As regras novas dependem do dia de hoje, por isso o roteiro não tem datas fixas. Onde diz «terça-feira», é a próxima terça-feira no calendário (a Ana Lopes só dá aulas de terça a quinta). Para mostrar as presenças é preciso uma aula marcada para o próprio dia, por isso essa parte só se faz num dia útil.

### Perfil Funcionário

**Entrada**

| Passo | Resultado esperado |
|---|---|
| Utilizador `funcionario`, palavra-passe errada; Entrar | «Utilizador ou palavra-passe errados.» |
| Utilizador `funcionario`, palavra-passe `Escola#2026`; Entrar | abre o menu com os seis ecrãs do Funcionário |

**Alunos e inscrições**

| Passo | Resultado esperado |
|---|---|
| Escrever «mar» em Pesquisar | a lista fica só com a Marta Pires; apagar repõe os três alunos |
| Novo; nome Sofia Antunes, NIF 267890123, email sofia@mail.pt; Guardar | a aluna aparece na lista |
| Novo; outro aluno com o NIF 234567890; Guardar | «Já existe um aluno com esse NIF.» |
| Com a Sofia selecionada: pacote Carta A1, licença LA-2026-0004, valor 0; Inscrever | «O valor do pagamento tem de ser maior do que zero.» e a inscrição não é criada |
| O mesmo com valor 150; Inscrever | a inscrição aparece, válida até 2 anos depois da data da licença |
| Outra vez Carta A1, licença LA-2026-0005, valor 50; Inscrever | «O aluno já tem uma inscrição ativa neste pacote.» |
| Utilizador `sofia`, palavra-passe `curta`; Dar acesso | «A palavra-passe tem de ter pelo menos 8 caracteres.» |
| Utilizador `sofia`, palavra-passe `Sofia#2026`; Dar acesso | a Sofia passa a poder entrar na aplicação |

**Agendamento de aulas** (no calendário, avançar até à semana da próxima terça-feira)

| Passo | Resultado esperado |
|---|---|
| Olhar para o calendário | de segunda a sexta os blocos estão a verde («Livre»); sábado e domingo a cinzento |
| Clicar no bloco das 09:00 de terça; categoria B | o painel mostra o dia e a hora; os instrutores são o Carlos e a Ana e o veículo é o AA-12-BB (o EE-56-FF está em manutenção e não aparece) |
| Pratica, B, Carlos Gomes, AA-12-BB, Joana; Marcar aula | o bloco fica azul, com a aula e «+ livre»; a aula aparece na lista de baixo com 1 aluno |
| Com o mesmo bloco escolhido, olhar para as listas | o Carlos e o AA-12-BB já não aparecem: estão ocupados nesse bloco |
| Selecionar a aula das 09:00 na lista, escolher a Marta, Juntar à aula | «A aula já tem o máximo de alunos desta categoria (1).» |
| Bloco das 10:00 de terça: Pratica, A1, Ana Lopes, CC-34-DD, Rui; Marcar aula | a aula de mota fica marcada |
| Selecionar a aula de mota, Juntar a Marta e depois a Sofia | a Marta entra; a Sofia é recusada: «... máximo de alunos desta categoria (2).» |
| Bloco das 09:00 de terça: Teorica, B, Ana Lopes, Marta; Marcar aula; depois Juntar a Joana | «O aluno já tem outra aula marcada nesse dia e bloco.» |
| Clicar num bloco de segunda-feira | a Ana Lopes não aparece nos instrutores: só dá aulas de terça a quinta |
| Recuar uma semana, clicar num bloco de um dia útil que já passou e Marcar aula | «Não se marcam aulas em datas passadas.» |
| Na lista de baixo, filtrar por Instrutor = Ana Lopes e depois por Estado = Cancelado | a lista mostra só as aulas que cumprem os filtros |
| Em «Alunos e inscrições», passar a inscrição da Joana a Cancelada | «A inscrição tem aulas marcadas. Cancele as aulas ou retire o aluno primeiro.» |

**Realização de aulas** (num dia útil: marcar primeiro uma aula de mota para hoje, com o Rui e a Marta)

| Passo | Resultado esperado |
|---|---|
| Escolher o dia da próxima terça-feira, a aula de mota e o Rui; Registar | «A aula ainda não aconteceu.» |
| Escolher o dia de hoje e a aula de mota; Rui: Presente, nota 4; Registar | a presença e a nota aparecem na linha do Rui |
| Marta: Faltou, sem nota; Registar | fica «Faltou» só na linha da Marta |
| Registar outra vez a presença do Rui | «A presença deste aluno nesta aula já foi registada.» |
| No ecrã de agendamento, cancelar essa aula | «A aula já tem presenças registadas, não pode ser cancelada.» |

**Pagamentos e exames** (inscrição da Joana: pacote de 850 €, 300 € pagos)

| Passo | Resultado esperado |
|---|---|
| Escrever «joa» em Pesquisar | a lista de inscrições fica só com a da Joana |
| Valor 600, Pago; Registar pagamento | «O pagamento ultrapassa o preço do pacote. Faltam pagar 550,00 €.» |
| Valor 550, Pendente; Registar pagamento | fica registado e o «Pago» continua em 300 € |
| Mostrar = Pendente | a lista fica só com esse pagamento |
| Selecionar esse pagamento; Marcar o selecionado como pago | «Pago» passa a 850 € e «Em falta» a 0 € |
| Separador Exames: B, Teorico, centro IMT Aveiro, 11/01/2028; Marcar exame | «A licença de aprendizagem expira em 10/01/2028. ...» |
| O mesmo para ontem | «O exame tem de ser marcado para uma data futura.» |
| O mesmo para 10/01/2028 | o exame fica marcado, com o resultado Pendente |
| Marcar outro exame igual para 09/01/2028 | «Já existe um exame deste tipo e categoria ainda pendente.» |
| Resultado Aprovado, Guardar resultado; Registar a taxa do IMT como paga | o exame fica Aprovado e com a taxa paga |

**Instrutores e auditoria**

| Passo | Resultado esperado |
|---|---|
| Instrutores; escrever «1002» em Pesquisar | fica só a Ana Lopes, pela carteira profissional |
| Auditoria | aparecem as operações feitas neste roteiro, com o utilizador `funcionario`, e a entrada recusada do início |
| Escrever «pagamento» em Pesquisar | ficam só os registos de pagamentos |
| Terminar sessão | volta ao ecrã de entrada |

### Perfil Cliente

Entrar com `joana` / `Joana#2026`.

| Passo | Resultado esperado |
|---|---|
| Olhar para o ecrã | abre «A minha área»; não há menu nem acesso aos ecrãs do Funcionário |
| Inscrição | a lista só tem a inscrição da Joana, com o preço, o que já pagou e a validade da licença |
| Calendário, na semana da próxima terça-feira | a azul só a aula da Joana (terça, 09:00); a aula de mota do Rui e da Marta não aparece e esse bloco mostra-se como outro qualquer |
| Clicar num bloco livre de quarta-feira; Pratica, B; Marcar aula | a aula fica marcada no calendário, com o instrutor e o veículo escolhidos |
| Clicar nessa aula; Desmarcar a aula selecionada; Sim | a aula desaparece do calendário (ficou cancelada, porque a Joana era a única aluna) |
| Clicar num bloco de um dia útil que já passou; Marcar aula | «Não se marcam aulas em datas passadas.» |
| Separadores Pagamentos e Exames | mostram os pagamentos e os exames da Joana, só para consulta |
| Terminar sessão; entrar como `funcionario`; Auditoria | as marcações da Joana estão registadas com o utilizador `joana` e o perfil Cliente |

Que um cliente não consegue chegar aos dados de outro aluno, mesmo chamando os serviços diretamente, é mostrado pelos testes de «Perfil Cliente» da secção 3.
