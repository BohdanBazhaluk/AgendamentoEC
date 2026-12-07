# Escola de Condução — Grupo P1G6

Sistema de Gestão e Agendamento para Escolas de Condução: base de dados em SQL Server e aplicação em C# (Windows Forms, .NET Framework 4.8).

## Pôr a funcionar

1. No SQL Server, criar a base de dados `AgendamentoEC` (se ainda não existir).
2. Correr, por esta ordem, `SQL/escola_conducao_ddl.sql` e `SQL/escola_conducao_dados.sql`.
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
  escola_conducao_testes.sql        testes às restrições (o que tem de passar e o que tem de falhar)
  escola_conducao_manuseamento.sql  consultas e alterações sobre os dados

EscolaConducao/               aplicação
  Formularios/                      os ecrãs; só chamam os Servicos
  Servicos/                         as regras de negócio, os perfis e a auditoria
  Dados/                            o SQL, sempre com parâmetros
  Modelos/                          classes simples e as listas de valores aceites

EscolaConducao.Testes/        testes automáticos às regras (consola)
```

O caminho de uma operação é sempre o mesmo:

```
Formulário  ->  Serviço  ->  Dados  ->  SQL Server
 (botão)       (regras)     (SQL)
```

- **Formulários**: leem os campos, chamam um serviço e mostram o resultado. Não têm SQL nem regras. O aspeto (cores, tipo de letra, botões e grelhas) está todo em `Tema.cs` e o desenho do calendário em `Calendario.cs`.
- **Serviços**: verificam o perfil de quem está a usar a aplicação, validam as regras e, se alguma falhar, lançam `RegraNegocioException` com a mensagem para o utilizador. Cada operação corre dentro de uma transação, por isso ou fica tudo gravado (incluindo o registo de auditoria) ou não fica nada.
- **Dados**: uma classe por assunto (`AlunoDados`, `AgendamentoDados`...) com o SQL. A classe `Ligacao` é a única que usa `SqlConnection`, `SqlCommand` e `SqlTransaction`.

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
2. **Serviços**: cada operação começa por `Sessao.ExigirFuncionario()`, `Sessao.ExigirAluno(...)` ou `Sessao.ExigirInscricao(...)`. A última confirma na base de dados que a inscrição é do aluno que entrou. Esconder botões não chegava.
3. **Consultas**: as listagens que o Cliente usa (aulas, pagamentos e exames) levam o `id_aluno` dele na própria query.

O Cliente marca aulas para as suas inscrições e desmarca as suas aulas que ainda não passaram. Se estiver sozinho na aula, ela fica cancelada; se houver outro aluno, sai só ele. Juntar-se a uma aula que já existe continua a ser feito pelo Funcionário.

Para dar acesso a um aluno, o Funcionário escolhe-o em «Alunos e inscrições», escreve o utilizador e a palavra-passe (8 caracteres ou mais) e carrega em «Dar acesso». Contas de Funcionário criam-se por script, como no `escola_conducao_dados.sql`.

Limite a ter em conta: a aplicação liga-se à base de dados com uma única connection string. Estas verificações protegem quem usa a aplicação, mas não quem tenha acesso direto ao SQL Server. Num sistema real o Cliente falaria com um servidor e nunca com a base de dados. Por isso não criámos vistas nem logins SQL por perfil: obrigavam a configurar utilizadores no SQL Server de quem instala o projeto e não acrescentavam proteção com uma só ligação.

## Calendário de marcações

O ecrã de agendamento e «A minha área» mostram a semana com os blocos de `Bloco_Horario` nas linhas e os dias nas colunas:

- **verde**: há pelo menos um instrutor disponível e sem aula nesse bloco;
- **azul**: aulas marcadas (o Funcionário vê todas; o Cliente só vê as suas);
- **cinzento**: ninguém disponível, ou o dia já passou.

Clicar num bloco escolhe o dia e a hora. As listas de instrutores e de veículos passam a mostrar só os que estão livres nesse bloco, e fica a faltar escolher a categoria e o aluno. A marcação continua a ser feita por `AgendamentoServico.MarcarAula`, com todas as regras: o calendário é só outra forma de lá chegar.

## Auditoria e erros

As operações que mudam dados ficam na tabela `Auditoria`: utilizador, perfil, operação, tabela, registo, data e hora e um detalhe curto. Ficam registadas as marcações (marcar, juntar, retirar, cancelar, desmarcar), os alunos, as inscrições e mudanças de estado, os pagamentos, os exames, as presenças, os acessos dados a alunos e as entradas na aplicação, com e sem sucesso.

É o serviço que escreve na auditoria, com a mesma ligação e dentro da mesma transação da operação. Um trigger não servia: todos usam a mesma ligação ao SQL Server, por isso a base de dados não sabe qual é o utilizador da aplicação.

Os erros inesperados (os que não são regras de negócio) são apanhados em `Program.cs` e em `Controlos.Executar` e ficam no ficheiro `erros.log`, na pasta do executável. Se não for possível escrever no ficheiro, a aplicação continua.

## Onde está cada regra

A base de dados guarda tudo o que se consegue garantir com chaves, `CHECK`, `UNIQUE` e índices, sem triggers. O que obriga a contar linhas, a olhar para várias tabelas ou a saber que dia é hoje é validado nos serviços, dentro de uma transação.

| Regra | Base de dados | Aplicação |
|---|---|---|
| Aula teórica sem veículo, prática com veículo | `CK_Agendamento_veiculo` | `AgendamentoServico.MarcarAula` |
| Veículo da categoria da aula | `FK_Agendamento_Veiculo` | `AgendamentoServico` |
| Instrutor e veículo com uma só aula por dia e bloco | `UX_Agendamento_instrutor`, `UX_Agendamento_veiculo` | `AgendamentoServico` |
| Aluno inscrito na categoria da aula | `FK_Agend_Insc_Agendamento`, `FK_Agend_Insc_Inscricao` | `AgendamentoServico` |
| Limite de alunos por aula prática (B = 1, A1 = 2) | `Categoria_Carta.max_alunos_pratica` guarda o limite | `AgendamentoServico` conta os alunos |
| Aluno sem duas aulas no mesmo dia e bloco | — | `AgendamentoServico` |
| Instrutor só dá aulas quando tem disponibilidade | — | `AgendamentoServico` |
| Aulas a que o pacote dá direito | — | `AgendamentoServico` |
| Uma aula tem pelo menos um aluno | — | `AgendamentoServico` (a aula é marcada já com o primeiro aluno) |
| Não se marcam aulas nem se juntam alunos em datas passadas | — | `AgendamentoServico` |
| Presença e nota por aluno, uma vez por aula | chave de `Aula_Realizada`, `CK_Aula_Realizada_nota` | `AulaServico` |
| A presença só se regista a partir do dia da aula | — | `AulaServico` |
| Licença de aprendizagem vale 2 anos | coluna calculada `validade_licenca` | — |
| Com a licença expirada não se marcam exames | — | `ExameServico.Marcar` |
| O exame é marcado para uma data futura | — | `ExameServico.Marcar` |
| Exame de uma categoria da inscrição | `FK_Exame_Inscricao_Categoria` | `ExameServico` |
| Um só exame pendente por inscrição, categoria e tipo | `UX_Exame_pendente` | `ExameServico` |
| Resultado do exame e taxa do IMT | `CK_Exame_resultado`, `taxa_imt_paga` | `ExameServico` |
| Inscrição nasce com um pagamento | — | `InscricaoServico.Inscrever` |
| Uma só inscrição ativa por aluno e pacote | `UX_Inscricao_ativa` | `InscricaoServico` |
| Não se inscreve num pacote sem categorias | — | `InscricaoServico.Inscrever` |
| Inscrição com aulas por dar não é fechada nem cancelada | — | `InscricaoServico.AlterarEstado` |
| Pagamentos pagos não passam do preço do pacote | — | `PagamentoServico` |
| NIF com 9 algarismos, NIF, email e licença únicos | `CK_Aluno_nif`, `UQ_...` | `AlunoServico`, `InscricaoServico` |
| Conta de Cliente ligada a um aluno; uma conta por aluno; nome único | `CK_Utilizador_aluno`, `UX_Utilizador_aluno`, `UQ_Utilizador_nome` | `UtilizadorServico` |
| Cada perfil só faz o que é seu | — | `Sessao`, chamada em todos os serviços |
| Quem fez o quê e quando | tabela `Auditoria` | `AuditoriaServico`, na transação de cada operação |

As regras que dependem da data usam `Relogio.Hoje` em vez de `GETDATE()` num `CHECK`: assim os testes fixam o dia e os scripts de teste, que têm datas fixas, continuam a correr.

Três regras não estavam nos vossos requisitos e foram acrescentadas por coerência com o modelo; cada uma é um `if` no `AgendamentoServico` ou no `ExameServico` e sai sem mexer no resto:

- o veículo tem de estar `Ativo`;
- a inscrição tem de estar `Ativa` para marcar aulas e exames;
- a carteira profissional do instrutor tem de ser válida na data da aula.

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

Continua a não haver triggers, funções nem procedimentos, e o script corre num só lote, várias vezes seguidas.

No DER e no esquema relacional isto corresponde a: um atributo novo em `Categoria_Carta`; a relação `Efetiva` passa de 1:1 para 1:N; `Aula_Realizada` fica identificada pelo agendamento e pela inscrição; e duas entidades novas, `Utilizador` (ligada a `Aluno` por uma relação 0..1 para 1) e `Auditoria` (sem relações).

## Testes

- **Base de dados**: correr `escola_conducao_ddl.sql`, `escola_conducao_dados.sql` e `escola_conducao_testes.sql`, por esta ordem, numa base de dados acabada de criar. As partes «têm de passar» correm sem erros; nas partes «têm de falhar», cada instrução tem de falhar com a restrição indicada no comentário.
- **Regras da aplicação**: no Visual Studio, pôr o projeto `EscolaConducao.Testes` como projeto de arranque e correr (Ctrl+F5). Ele cria sozinho a base de dados `AgendamentoEC_Testes`, repõe os dados antes de cada teste e escreve `[OK]` ou `[FALHOU]` por cada regra. A connection string dos testes está no `App.config` desse projeto.

O plano completo está em `PLANO_DE_TESTES.md`.
