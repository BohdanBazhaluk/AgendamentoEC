# Escola de Condução — Grupo P1G6

Sistema de Gestão e Agendamento para Escolas de Condução: base de dados em SQL Server e aplicação em C# (Windows Forms, .NET Framework 4.8).

## Pôr a funcionar

1. No SQL Server, criar a base de dados `AgendamentoEC` (se ainda não existir).
2. Correr, por esta ordem, `SQL/escola_conducao_ddl.sql`, `SQL/escola_conducao_dados.sql`, `SQL/escola_conducao_udf.sql`, `SQL/escola_conducao_triggers.sql` e `SQL/escola_conducao_sp.sql` (o `SQL/escola_conducao_seguranca.sql` é opcional e fica para o fim). Se voltarem a correr o DDL, corram outra vez o script dos triggers: apagar as tabelas apaga os triggers delas.
3. Abrir `EscolaConducao.sln` no Visual Studio 2022.
4. Em `EscolaConducao/App.config`, pôr a connection string do vosso SQL Server (o ficheiro tem três exemplos).
5. Correr com F5 e entrar com uma das contas de teste.

| Utilizador | Palavra-passe | Perfil |
|---|---|---|
| `funcionario` | `Escola#2026` | Funcionário |
| `joana` | `Joana#2026` | Cliente (aluna Joana Silva) |
| `rui` | `Rui#2026` | Cliente (aluno Rui Costa) |

Se a ligação falhar, a janela de entrada diz que não há ligação e o botão Entrar fica desativado: é sinal de que a connection string não está certa.

## Estrutura

```
SQL/                          scripts da base de dados
  escola_conducao_ddl.sql           tabelas, restrições e índices
  escola_conducao_dados.sql         dados iniciais (categorias, instrutores, veículos, pacotes, alunos, contas...)
  escola_conducao_udf.sql           funções escalares (fn_...) usadas pelos triggers e pelas stored procedures
  escola_conducao_triggers.sql      triggers das regras que têm de ser sempre verdadeiras
  escola_conducao_sp.sql            stored procedures: uma por operação que altera dados
  escola_conducao_seguranca.sql     opcional: role app_escola, que lê as tabelas e só escreve pelas stored procedures
  escola_conducao_testes.sql        testes às restrições (o que tem de passar e o que tem de falhar)
  escola_conducao_testes_programacao.sql  testes às funções, aos triggers e às stored procedures (escreve OK ou FALHOU)
  escola_conducao_manuseamento.sql  consultas e alterações sobre os dados

EscolaConducao/               aplicação
  Formularios/                      os ecrãs; só chamam os Servicos
  Servicos/                         um método por operação: abre a ligação e chama os Dados
  Dados/                            um método por stored procedure; as consultas são SELECT com parâmetros
  Modelos/                          classes simples e as listas de valores aceites

EscolaConducao.Testes/        testes automáticos às regras (consola)
```

O caminho de uma operação é sempre o mesmo:

```
Formulário  ->  Serviço  ->  Dados  ->  Stored procedure  ->  tabelas (com CHECK, UNIQUE, FK e triggers)
 (botão)       (ligação)   (chamada)    (regras, transação e auditoria)
```

- **Formulários**: leem os campos, chamam um serviço e mostram o resultado. Não têm SQL nem regras. O aspeto (cores, tipo de letra, botões e grelhas) está todo em `Tema.cs` e o desenho do calendário em `Calendario.cs`.
- **Serviços**: não têm regras de negócio. Cada operação que altera dados abre uma `Ligacao` e chama o método de `Dados` correspondente. Nas consultas verificam ainda o perfil (`Sessao`), porque as consultas não passam por stored procedures.
- **Dados**: uma classe por assunto (`AlunoDados`, `AgendamentoDados`...). Cada operação que altera dados é uma chamada a uma stored procedure, com parâmetros; não há `INSERT`, `UPDATE` nem `DELETE` no C#. As consultas são `SELECT` com parâmetros.
- **Ligacao**: é a única classe que usa `SqlConnection` e `SqlCommand`. Em cada ligação aberta diz à base de dados quem está a usar a aplicação (`SESSION_CONTEXT`: `id_utilizador`, `perfil` e `agora`, só de leitura). O método `ChamarSP` chama uma stored procedure e transforma os erros 50000 a 50999 em `RegraNegocioException`, com a mensagem que vem da base de dados.
- **Base de dados**: cada stored procedure segue os mesmos passos — verificar o perfil, validar as regras, `BEGIN TRAN`, alterar os dados, escrever na auditoria, `COMMIT` — dentro de `TRY/CATCH`, com `ROLLBACK` e `THROW` se alguma coisa falhar. As regras que têm de ser sempre verdadeiras estão em três triggers, e as contas repetidas em funções escalares (`fn_...`).

Os ecrãs:

| Ecrã | Quem usa | O que faz |
|---|---|---|
| Entrada | todos | pede o utilizador e a palavra-passe e abre o ecrã do perfil |
| Alunos e inscrições | Funcionário | criar, alterar e pesquisar alunos; dar acesso à aplicação; inscrever num pacote (com o primeiro pagamento); mudar o estado da inscrição |
| Agendamento de aulas | Funcionário | calendário da semana; marcar aulas, juntar e retirar alunos, cancelar; lista de aulas com filtros |
| Realização de aulas | Funcionário | registar presença, nota e observações de cada aluno |
| Pagamentos e exames | Funcionário | registar, confirmar e anular pagamentos; marcar exames, registar resultado e taxa do IMT; filtros |
| Instrutores | Funcionário | consulta dos instrutores, com pesquisa |
| Auditoria | Funcionário | quem fez o quê e quando, por datas e com pesquisa |
| A minha área | Cliente | calendário com os blocos livres e as suas aulas; marcar e desmarcar as suas aulas; consultar os seus pagamentos e exames |

## Perfis: Funcionário e Cliente

As contas ficam na tabela `Utilizador`. Uma conta de Cliente pertence sempre a um aluno e uma conta de Funcionário nunca (`CK_Utilizador_aluno`). A palavra-passe não é guardada: fica o hash PBKDF2 (SHA-256, 100 000 iterações) e o salt de cada conta, calculados em `PalavraPasse.cs` com o `Rfc2898DeriveBytes` do .NET.

Depois de entrar, o utilizador fica em `Sessao.Atual`. A separação dos perfis existe em três sítios:

1. **Navegação**: `Program.cs` abre o menu do Funcionário ou «A minha área» do Cliente. O Cliente nunca chega aos outros ecrãs.
2. **Stored procedures**: cada operação que altera dados começa por `sp_ExigirFuncionario` ou `sp_ExigirInscricao`, que leem o utilizador e o perfil do `SESSION_CONTEXT`. A segunda confirma na base de dados (`fn_PodeUsarInscricao`) que a inscrição é do aluno que entrou. Se o perfil não puder, a operação é recusada com o erro 50020. Nas consultas, o serviço continua a chamar `Sessao.ExigirFuncionario()`, `Sessao.ExigirAluno(...)` ou `Sessao.ExigirInscricao(...)`. Esconder botões não chegava.
3. **Consultas**: as listagens que o Cliente usa (aulas, pagamentos e exames) levam o `id_aluno` dele na própria query.

O Cliente marca aulas para as suas inscrições e desmarca as suas aulas que ainda não passaram. Se estiver sozinho na aula, ela fica cancelada; se houver outro aluno, sai só ele. Juntar-se a uma aula que já existe continua a ser feito pelo Funcionário.

Para dar acesso a um aluno, o Funcionário escolhe-o em «Alunos e inscrições», escreve o utilizador e a palavra-passe (8 caracteres ou mais) e carrega em «Dar acesso». Contas de Funcionário criam-se por script, como no `escola_conducao_dados.sql`.

Limite a ter em conta: o `SESSION_CONTEXT` é definido pela aplicação, por isso quem tiver acesso direto ao SQL Server com a mesma ligação pode dizer que é outro utilizador. Num sistema real o Cliente falaria com um servidor e nunca com a base de dados. O script opcional `escola_conducao_seguranca.sql` reduz o problema: cria a role `app_escola`, que pode ler as tabelas e executar as stored procedures das operações, mas não pode fazer `INSERT`, `UPDATE` nem `DELETE` diretamente (as stored procedures conseguem escrever porque têm o mesmo dono das tabelas — ownership chaining — e por isso não usam SQL dinâmico). O login fica em comentário no script, porque precisa de uma palavra-passe.

## Calendário de marcações

O ecrã de agendamento e «A minha área» mostram a semana com os blocos de `Bloco_Horario` nas linhas e os dias nas colunas:

- **verde**: há pelo menos um instrutor disponível e sem aula nesse bloco;
- **azul**: aulas marcadas (o Funcionário vê todas; o Cliente só vê as suas);
- **cinzento**: ninguém disponível, ou o dia já passou.

Clicar num bloco escolhe o dia e a hora. As listas de instrutores e de veículos passam a mostrar só os que estão livres nesse bloco, e fica a faltar escolher a categoria e o aluno. A marcação continua a ser feita por `AgendamentoServico.MarcarAula`, que chama a `sp_MarcarAula`, com todas as regras: o calendário é só outra forma de lá chegar.

## Auditoria e erros

As operações que mudam dados ficam na tabela `Auditoria`: utilizador, perfil, operação, tabela, registo, data e hora e um detalhe curto. Ficam registadas as marcações (marcar, juntar, retirar, cancelar, desmarcar), os alunos, as inscrições e mudanças de estado, os pagamentos, os exames, as presenças, os acessos dados a alunos e as entradas na aplicação, com e sem sucesso.

É a própria stored procedure que escreve na auditoria (`sp_RegistarAuditoria`), dentro da mesma transação da operação: ou ficam os dados e o registo, ou não fica nada. Todos usam a mesma ligação ao SQL Server, por isso a base de dados sabe quem é o utilizador da aplicação pelo `SESSION_CONTEXT` que a `Ligacao` define. As entradas na aplicação são registadas pela `sp_RegistarEntrada`.

Os erros inesperados (os que não são regras de negócio) são apanhados em `Program.cs` e em `Controlos.Executar` e ficam no ficheiro `erros.log`, na pasta do executável. Se não for possível escrever no ficheiro, a aplicação continua.

## Onde está cada regra

As regras estão todas na base de dados. O que se consegue garantir com chaves, `CHECK`, `UNIQUE` e índices está no DDL. O que obriga a contar linhas ou a olhar para outra tabela, e tem de ser sempre verdade, está num trigger. O resto (o que depende de quem está a usar a aplicação ou do dia de hoje, e as mensagens para o utilizador) está na stored procedure da operação.

| Regra | DDL | Stored procedure / trigger |
|---|---|---|
| Aula teórica sem veículo, prática com veículo | `CK_Agendamento_veiculo` | `sp_MarcarAula` |
| Veículo da categoria da aula | `FK_Agendamento_Veiculo` | `sp_ValidarVeiculo` |
| Instrutor e veículo com uma só aula por dia e bloco | `UX_Agendamento_instrutor`, `UX_Agendamento_veiculo` | `sp_ValidarInstrutor`, `sp_ValidarVeiculo` |
| Aluno inscrito na categoria da aula | `FK_Agend_Insc_Agendamento`, `FK_Agend_Insc_Inscricao` | `sp_ValidarAlunoNaAula` |
| Limite de alunos por aula prática (B = 1, A1 = 2) | `Categoria_Carta.max_alunos_pratica` guarda o limite | trigger `trg_AgendamentoInscricao_LimiteAlunos` |
| Aluno sem duas aulas no mesmo dia e bloco | — | `sp_ValidarAlunoNaAula` (`fn_AlunoOcupado`) |
| Instrutor só dá aulas quando tem disponibilidade | — | `sp_ValidarInstrutor` (`fn_DiaSemana`) |
| Aulas a que o pacote dá direito | — | `sp_ValidarAlunoNaAula` (`fn_ContarAulasInscricao`) |
| Uma aula tem pelo menos um aluno | — | `sp_MarcarAula` (a aula nasce com o primeiro aluno), `sp_RetirarAluno`, `sp_DesmarcarAula` |
| Não se marcam aulas nem se juntam alunos em datas passadas | — | `sp_MarcarAula`, `sp_JuntarAluno` (`fn_Hoje`) |
| Presença e nota por aluno, uma vez por aula | chave de `Aula_Realizada`, `CK_Aula_Realizada_nota` | `sp_RegistarPresenca`, `sp_ValidarPresenca` |
| A presença só se regista a partir do dia da aula | — | `sp_RegistarPresenca` |
| Aula com presenças não é cancelada nem perde esse aluno | — | `sp_CancelarAula`, `sp_RetirarAluno`, `sp_DesmarcarAula` |
| Licença de aprendizagem vale 2 anos | coluna calculada `validade_licenca` | — |
| Com a licença expirada não se marcam exames | — | trigger `trg_Exame_LicencaValida` |
| O exame é marcado para uma data futura | — | `sp_MarcarExame` (`fn_Agora`) |
| Exame de uma categoria da inscrição | `FK_Exame_Inscricao_Categoria` | `sp_ValidarExame` |
| Um só exame pendente por inscrição, categoria e tipo | `UX_Exame_pendente` | `sp_ValidarExame`, `sp_RegistarResultadoExame` |
| Resultado do exame e taxa do IMT | `CK_Exame_resultado`, `taxa_imt_paga` | `sp_RegistarResultadoExame`, `sp_RegistarTaxaImt` |
| Inscrição nasce com as categorias do pacote e com um pagamento | — | `sp_Inscrever` (tudo na mesma transação) |
| Uma só inscrição ativa por aluno e pacote | `UX_Inscricao_ativa` | `sp_ValidarInscricaoNova`, `sp_AlterarEstadoInscricao` |
| Não se inscreve num pacote sem categorias | — | `sp_ValidarInscricaoNova` |
| Inscrição com aulas por dar não é fechada nem cancelada | — | `sp_AlterarEstadoInscricao` (`fn_ContarAulasPorDar`) |
| Pagamentos pagos não passam do preço do pacote | — | trigger `trg_Pagamento_TotalPago` (`fn_TotalPago`) |
| Pagamento novo fica Pago ou Pendente; só um pendente passa a pago; anula-se uma vez | `CK_Pagamento_valor`, `CK_Pagamento_estado` | `sp_ValidarPagamentoNovo`, `sp_ConfirmarPagamento`, `sp_AnularPagamento` |
| NIF com 9 algarismos, NIF, email e licença únicos | `CK_Aluno_nif`, `UQ_...` | `sp_ValidarAluno`, `sp_ValidarInscricaoNova` |
| Conta de Cliente ligada a um aluno; uma conta por aluno; nome único | `CK_Utilizador_aluno`, `UX_Utilizador_aluno`, `UQ_Utilizador_nome` | `sp_DefinirAcessoAluno` |
| Cada perfil só faz o que é seu | — | `sp_ExigirFuncionario`, `sp_ExigirInscricao` (`fn_EFuncionario`, `fn_PodeUsarInscricao`) |
| Quem fez o quê e quando | tabela `Auditoria` | `sp_RegistarAuditoria`, na transação de cada operação; `sp_RegistarEntrada` |

Só duas coisas ficam no C# por não poderem estar na base de dados: a verificação da palavra-passe ao entrar e o tamanho mínimo da palavra-passe (8 caracteres), em `UtilizadorServico`. A palavra-passe nunca chega à base de dados; só o hash e o salt.

As regras que dependem da data usam `fn_Hoje()` e `fn_Agora()` em vez de `GETDATE()`: estas funções leem a data que a `Ligacao` põe no `SESSION_CONTEXT` (vinda de `Relogio.Agora`), e só usam o relógio do servidor se ela não estiver definida. Assim os testes fixam o dia e os scripts de teste, que têm datas fixas, continuam a correr.

Três regras não estavam nos vossos requisitos e foram acrescentadas por coerência com o modelo; cada uma é um `IF` numa stored procedure e sai sem mexer no resto:

- o veículo tem de estar `Ativo` (`sp_ValidarVeiculo`);
- a inscrição tem de estar `Ativa` para marcar aulas e exames (`sp_ValidarAlunoNaAula`, `sp_ValidarExame`);
- a carteira profissional do instrutor tem de ser válida na data da aula (`sp_ValidarInstrutor`).

## Erros de regra da base de dados

Os triggers e as stored procedures recusam uma operação com `THROW`. Cada número só tem um significado: 50001 a 50003 são dos triggers e 50010 a 50099 das stored procedures.

| Número | Mensagem | Onde |
|---|---|---|
| 50001 | O pagamento ultrapassa o preço do pacote. | `trg_Pagamento_TotalPago` |
| 50002 | A aula já tem o máximo de alunos desta categoria. | `trg_AgendamentoInscricao_LimiteAlunos` |
| 50003 | A licença de aprendizagem expira antes da data do exame. | `trg_Exame_LicencaValida` |
| 50010 | A inscrição não existe. | `sp_RegistarPagamento`, `sp_ValidarExame`, `sp_ValidarAlunoNaAula`, `sp_AlterarEstadoInscricao` |
| 50011 | O pagamento não existe. | `sp_ConfirmarPagamento`, `sp_AnularPagamento` |
| 50012 | O valor do pagamento tem de ser maior do que zero. | `sp_ValidarPagamentoNovo` |
| 50013 | Um pagamento novo fica Pago ou Pendente. | `sp_ValidarPagamentoNovo` |
| 50014 | Só um pagamento pendente pode passar a pago. | `sp_ConfirmarPagamento` |
| 50015 | O pagamento já está anulado. | `sp_AnularPagamento` |
| 50020 | Não tem permissão para esta operação. | `sp_ExigirFuncionario`, `sp_ExigirInscricao` |
| 50021 | Inicie sessão para continuar. | `sp_ExigirFuncionario`, `sp_ExigirInscricao` |
| 50030 | Indique o centro de exame. | `sp_MarcarExame` |
| 50031 | O tipo de exame não é válido. | `sp_MarcarExame` |
| 50032 | O exame tem de ser marcado para uma data futura. | `sp_MarcarExame` |
| 50033 | A inscrição do aluno não está ativa. | `sp_ValidarExame`, `sp_ValidarAlunoNaAula` |
| 50034 | O exame tem de ser de uma categoria da inscrição. | `sp_ValidarExame` |
| 50035 | Já existe um exame deste tipo e categoria ainda pendente. | `sp_ValidarExame`, `sp_RegistarResultadoExame` |
| 50036 | O exame não existe. | `sp_RegistarResultadoExame`, `sp_RegistarTaxaImt` |
| 50037 | O resultado tem de ser Pendente, Aprovado, Reprovado ou Faltou. | `sp_RegistarResultadoExame` |
| 50040 | Uma aula teórica não usa veículo. | `sp_MarcarAula` |
| 50041 | Uma aula prática precisa de um veículo. | `sp_MarcarAula` |
| 50042 | Não se marcam aulas em datas passadas. | `sp_MarcarAula` |
| 50043 | A carteira profissional do instrutor não é válida nessa data. | `sp_ValidarInstrutor` |
| 50044 | O instrutor não tem disponibilidade nesse dia da semana e bloco. | `sp_ValidarInstrutor` |
| 50045 | O instrutor já tem uma aula marcada nesse dia e bloco. | `sp_ValidarInstrutor` |
| 50046 | O veículo não existe. | `sp_ValidarVeiculo` |
| 50047 | O veículo não é da categoria da aula. | `sp_ValidarVeiculo` |
| 50048 | O veículo não está ativo. | `sp_ValidarVeiculo` |
| 50049 | O veículo já está ocupado nesse dia e bloco. | `sp_ValidarVeiculo` |
| 50050 | O aluno não está inscrito na categoria desta aula. | `sp_ValidarAlunoNaAula` |
| 50051 | O aluno já está nesta aula. | `sp_JuntarAluno` |
| 50052 | O aluno já tem outra aula marcada nesse dia e bloco. | `sp_ValidarAlunoNaAula` |
| 50053 | O aluno já tem marcadas todas as aulas deste tipo a que o pacote dá direito. | `sp_ValidarAlunoNaAula` |
| 50054 | A aula não existe. | `sp_JuntarAluno`, `sp_CancelarAula`, `sp_DesmarcarAula`, `sp_RegistarPresenca` |
| 50055 | A aula já está cancelada. | `sp_JuntarAluno`, `sp_CancelarAula`, `sp_DesmarcarAula` |
| 50056 | A aula já passou. | `sp_JuntarAluno`, `sp_DesmarcarAula` |
| 50058 | O aluno não está nesta aula. | `sp_RetirarAluno`, `sp_DesmarcarAula`, `sp_RegistarPresenca` |
| 50059 | A presença deste aluno já foi registada, não pode ser retirado da aula. | `sp_RetirarAluno`, `sp_DesmarcarAula` |
| 50060 | A aula tem de ficar com pelo menos um aluno. Cancele a aula. | `sp_RetirarAluno` |
| 50061 | A aula já tem presenças registadas, não pode ser cancelada. | `sp_CancelarAula` |
| 50070 | Indique o número da licença de aprendizagem. | `sp_ValidarInscricaoNova` |
| 50071 | Já existe uma inscrição com esse número de licença. | `sp_ValidarInscricaoNova` |
| 50072 | O aluno já tem uma inscrição ativa neste pacote. | `sp_ValidarInscricaoNova`, `sp_AlterarEstadoInscricao` |
| 50073 | O pacote não tem categorias. | `sp_ValidarInscricaoNova` |
| 50074 | O estado da inscrição não é válido. | `sp_AlterarEstadoInscricao` |
| 50075 | A inscrição tem aulas marcadas. Cancele as aulas ou retire o aluno primeiro. | `sp_AlterarEstadoInscricao` |
| 50080 | Indique o nome do aluno. | `sp_ValidarAluno` |
| 50081 | O NIF tem de ter 9 algarismos. | `sp_ValidarAluno` |
| 50082 | Indique um email válido. | `sp_ValidarAluno` |
| 50083 | A data de nascimento tem de ser anterior a hoje. | `sp_ValidarAluno` |
| 50084 | Já existe um aluno com esse NIF. | `sp_ValidarAluno` |
| 50085 | Já existe um aluno com esse email. | `sp_ValidarAluno` |
| 50086 | O aluno não existe. | `sp_AlterarAluno` |
| 50090 | A presença tem de ser Presente ou Faltou. | `sp_ValidarPresenca` |
| 50091 | A nota do instrutor vai de 1 a 5. | `sp_ValidarPresenca` |
| 50092 | Um aluno que faltou não tem nota. | `sp_ValidarPresenca` |
| 50093 | Não se regista presença numa aula cancelada. | `sp_RegistarPresenca` |
| 50094 | A aula ainda não aconteceu. | `sp_RegistarPresenca` |
| 50095 | A presença deste aluno nesta aula já foi registada. | `sp_RegistarPresenca` |
| 50096 | Indique o nome de utilizador. | `sp_DefinirAcessoAluno` |
| 50097 | Já existe um utilizador com esse nome. | `sp_DefinirAcessoAluno` |

Os números que faltam na sequência estão livres.

## O que mudou no DDL

Em relação ao `escola_conducao_ddl.sql` que serviu de ponto de partida:

1. **`DROP TABLE`**: faltava `Agendamento_Inscricao`, por isso o script falhava à segunda vez que se corria.
2. **Índices únicos filtrados** em `Agendamento_Aula` (`UX_Agendamento_instrutor`, `UX_Agendamento_veiculo`): impedem a sobreposição só entre aulas marcadas, e uma aula cancelada liberta o bloco. Os testes já contavam com eles, mas não estavam no script.
3. **`Aula_Realizada` passa a ser por aluno**: a chave é `(id_agendamento, id_inscricao)` e aponta para `Agendamento_Inscricao`. Com a relação N:M uma aula pode ter vários alunos e é preciso saber quem esteve presente e a nota de cada um.
4. **`Agendamento_Inscricao` ganha `id_categoria`** com duas chaves estrangeiras compostas: é a própria base de dados a garantir que o aluno está inscrito na categoria da aula (o mesmo truque que já usavam em `Exame` e em `Veiculo`).
5. **`Categoria_Carta.max_alunos_pratica`**: o limite de alunos por aula prática fica guardado na categoria em vez de estar escrito no código.

Nesta ronda:

6. **`UX_Inscricao_ativa`**: índice único filtrado em `Inscricao (id_aluno, id_pacote)` só para as inscrições ativas. O aluno pode voltar a inscrever-se depois de concluir ou cancelar.
7. **`UX_Exame_pendente`**: índice único filtrado em `Exame (id_inscricao, id_categoria, tipo_exame)` só para os exames pendentes. Depois de ter resultado, pode marcar-se outro.
8. **Tabela `Utilizador`**, com `CK_Utilizador_aluno`, `UQ_Utilizador_nome` e o índice filtrado `UX_Utilizador_aluno` (uma conta por aluno; os funcionários, com `id_aluno` a `NULL`, ficam fora do índice).
9. **Tabela `Auditoria`**, sem chave estrangeira para `Utilizador`, porque também guarda as entradas recusadas de utilizadores que não existem.

O DDL não mudou com a passagem das regras para a base de dados: os triggers, as funções e as stored procedures estão em scripts à parte (`_triggers.sql`, `_udf.sql`, `_sp.sql`), que usam `CREATE OR ALTER` e podem correr várias vezes. O script do DDL continua a correr num só lote.

No DER e no esquema relacional isto corresponde a: um atributo novo em `Categoria_Carta`; a relação `Efetiva` passa de 1:1 para 1:N; `Aula_Realizada` fica identificada pelo agendamento e pela inscrição; e duas entidades novas, `Utilizador` (ligada a `Aluno` por uma relação 0..1 para 1) e `Auditoria` (sem relações).

## Testes

- **Restrições do DDL**: correr `escola_conducao_ddl.sql`, `escola_conducao_dados.sql`, `escola_conducao_udf.sql`, `escola_conducao_triggers.sql`, `escola_conducao_sp.sql` e `escola_conducao_testes.sql`, por esta ordem, numa base de dados acabada de criar. As partes «têm de passar» correm sem erros; nas partes «têm de falhar», cada instrução tem de falhar com a restrição indicada no comentário.
- **Funções, triggers e stored procedures**: correr a seguir `escola_conducao_testes_programacao.sql`. Cada teste escreve `OK` ou `FALHOU` (144 testes: cada stored procedure e cada trigger tem pelo menos um caso que passa e um que é recusado com o número de erro certo). Os testes correm dentro de transações que são desfeitas, por isso o script pode repetir-se e não deixa dados. O `escola_conducao_seguranca.sql` traz no fim quatro testes às permissões (G1 a G4).
- **Aplicação de ponta a ponta**: no Visual Studio, pôr o projeto `EscolaConducao.Testes` como projeto de arranque e correr (Ctrl+F5). Ele cria sozinho a base de dados `AgendamentoEC_Testes` (tabelas, funções, triggers e stored procedures), repõe os dados antes de cada teste e escreve `[OK]` ou `[FALHOU]` por cada regra. A connection string dos testes está no `App.config` desse projeto.

O plano completo está em `PLANO_DE_TESTES.md`.

## O que vai para o relatório

Sugestão de pontos a mostrar, com o sítio onde está cada um:

1. **Arquitetura em camadas** — o esquema Formulário → Serviço → Dados → stored procedure (secção «Estrutura») e um exemplo completo: `FormPagamentosExames` → `PagamentoServico.Registar` → `PagamentoDados.Registar` → `sp_RegistarPagamento` → trigger `trg_Pagamento_TotalPago`.
2. **Stored procedures** — o esqueleto comum (perfil, regras, `BEGIN TRAN`, dados, auditoria, `COMMIT`, `TRY/CATCH` com `ROLLBACK` e `THROW`), com a `sp_MarcarAula` ou a `sp_Inscrever` como exemplo de transação com várias tabelas.
3. **Triggers** — os três, e porque são triggers e não `CHECK`: precisam de somar ou contar várias linhas, ou de ler outra tabela.
4. **UDFs** — a lista das dez funções escalares e onde são usadas (`fn_TotalPago` no trigger dos pagamentos, `fn_Hoje` nas regras de datas...).
5. **Onde está cada regra** — a tabela desta página (DDL, trigger ou stored procedure) e a tabela dos números de erro.
6. **Perfis e auditoria na base de dados** — o `SESSION_CONTEXT` definido pela `Ligacao`, `sp_ExigirFuncionario` / `sp_ExigirInscricao`, e a auditoria escrita na mesma transação.
7. **Segurança** — a role `app_escola`: `GRANT SELECT`, `DENY INSERT/UPDATE/DELETE`, `GRANT EXECUTE` só nas stored procedures das operações; ownership chaining e ausência de SQL dinâmico; consultas com parâmetros (sem SQL injection); palavra-passe em hash com salt.
8. **Testes** — os três níveis (restrições do DDL, funções/triggers/stored procedures, aplicação) e os resultados esperados.
9. **Limitações** — o `SESSION_CONTEXT` vem da aplicação; as consultas continuam a ser `SELECT` no C# com o perfil verificado no serviço; as stored procedures correm em `READ COMMITTED`, por isso duas operações no mesmo instante sobre a mesma inscrição ou aula ficam protegidas pelos índices únicos mas não pelas contagens dos triggers.
