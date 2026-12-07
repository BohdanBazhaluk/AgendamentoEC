# Escola de Condução — Grupo P1G6

Sistema de Gestão e Agendamento para Escolas de Condução: base de dados em SQL Server e aplicação em C# (Windows Forms, .NET Framework 4.8).

## Pôr a funcionar

1. No SQL Server, criar a base de dados `AgendamentoEC` (se ainda não existir).
2. Correr, por esta ordem, `SQL/escola_conducao_ddl.sql` e `SQL/escola_conducao_dados.sql`.
3. Abrir `EscolaConducao.sln` no Visual Studio 2022.
4. Em `EscolaConducao/App.config`, pôr a connection string do vosso SQL Server (o ficheiro tem três exemplos).
5. Correr com F5.

Se a ligação falhar, a janela inicial diz que não há ligação e os botões ficam desativados: é sinal de que a connection string não está certa.

## Estrutura

```
SQL/                          scripts da base de dados
  escola_conducao_ddl.sql           tabelas, restrições e índices
  escola_conducao_dados.sql         dados iniciais (categorias, instrutores, veículos, pacotes, alunos...)
  escola_conducao_testes.sql        testes às restrições (o que tem de passar e o que tem de falhar)
  escola_conducao_manuseamento.sql  consultas e alterações sobre os dados

EscolaConducao/               aplicação
  Formularios/                      os ecrãs; só chamam os Servicos
  Servicos/                         as regras de negócio
  Dados/                            o SQL, sempre com parâmetros
  Modelos/                          classes simples e as listas de valores aceites

EscolaConducao.Testes/        testes automáticos às regras (consola)
```

O caminho de uma operação é sempre o mesmo:

```
Formulário  ->  Serviço  ->  Dados  ->  SQL Server
 (botão)       (regras)     (SQL)
```

- **Formulários**: leem os campos, chamam um serviço e mostram o resultado. Não têm SQL nem regras.
- **Serviços**: validam as regras e, se alguma falhar, lançam `RegraNegocioException` com a mensagem para o utilizador. Cada operação corre dentro de uma transação, por isso ou fica tudo gravado ou não fica nada.
- **Dados**: uma classe por assunto (`AlunoDados`, `AgendamentoDados`...) com o SQL. A classe `Ligacao` é a única que usa `SqlConnection`, `SqlCommand` e `SqlTransaction`.

Os quatro ecrãs:

| Ecrã | O que faz |
|---|---|
| Alunos e inscrições | criar e alterar alunos; inscrever num pacote (com o primeiro pagamento); mudar o estado da inscrição |
| Agendamento de aulas | marcar aulas num dia, juntar e retirar alunos, cancelar |
| Realização de aulas | registar presença, nota e observações de cada aluno |
| Pagamentos e exames | registar, confirmar e anular pagamentos; marcar exames, registar resultado e taxa do IMT |

## Onde está cada regra

A base de dados guarda tudo o que se consegue garantir com chaves, `CHECK`, `UNIQUE` e índices, sem triggers. O que obriga a contar linhas ou a olhar para várias tabelas é validado nos serviços, dentro de uma transação.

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
| Presença e nota por aluno, uma vez por aula | chave de `Aula_Realizada`, `CK_Aula_Realizada_nota` | `AulaServico` |
| Licença de aprendizagem vale 2 anos | coluna calculada `validade_licenca` | — |
| Com a licença expirada não se marcam exames | — | `ExameServico.Marcar` |
| Exame de uma categoria da inscrição | `FK_Exame_Inscricao_Categoria` | `ExameServico` |
| Resultado do exame e taxa do IMT | `CK_Exame_resultado`, `taxa_imt_paga` | `ExameServico` |
| Inscrição nasce com um pagamento | — | `InscricaoServico.Inscrever` |
| Pagamentos pagos não passam do preço do pacote | — | `PagamentoServico` |
| NIF com 9 algarismos, NIF, email e licença únicos | `CK_Aluno_nif`, `UQ_...` | `AlunoServico`, `InscricaoServico` |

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

No DER e no esquema relacional isto corresponde a: um atributo novo em `Categoria_Carta`; a relação `Efetiva` passa de 1:1 para 1:N; e `Aula_Realizada` fica identificada pelo agendamento e pela inscrição.

## Testes

- **Base de dados**: correr `escola_conducao_ddl.sql`, `escola_conducao_dados.sql` e `escola_conducao_testes.sql`, por esta ordem, numa base de dados acabada de criar. A primeira parte tem de passar toda; na segunda, cada instrução tem de falhar com a restrição indicada no comentário.
- **Regras da aplicação**: no Visual Studio, pôr o projeto `EscolaConducao.Testes` como projeto de arranque e correr (Ctrl+F5). Ele cria sozinho a base de dados `AgendamentoEC_Testes`, repõe os dados antes de cada teste e escreve `[OK]` ou `[FALHOU]` por cada regra. A connection string dos testes está no `App.config` desse projeto.

O plano completo está em `PLANO_DE_TESTES.md`.
