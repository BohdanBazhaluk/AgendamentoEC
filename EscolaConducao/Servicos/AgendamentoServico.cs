using System;
using System.Data;
using EscolaConducao.Dados;
using EscolaConducao.Modelos;

namespace EscolaConducao.Servicos
{
    public static class AgendamentoServico
    {
        private const string Entidade = "Agendamento_Aula";

        public static DataTable ListarDoDia(DateTime data)
        {
            return ListarEntre(data, data);
        }

        public static DataTable ListarEntre(DateTime inicio, DateTime fim)
        {
            int? idAluno = Sessao.IdAlunoDoCliente;

            using (Ligacao bd = new Ligacao())
            {
                return AgendamentoDados.ListarEntre(bd, inicio.Date, fim.Date, idAluno);
            }
        }

        public static DataTable ListarAlunos(int idAgendamento)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                return AgendamentoDados.ListarAlunos(bd, idAgendamento);
            }
        }

        public static int MarcarAula(string tipoAula, int idCategoria, int idInstrutor, int? idVeiculo,
            int idBloco, DateTime data, int idInscricao)
        {
            data = data.Date;

            if (tipoAula == TipoAula.Teorica && idVeiculo != null)
                throw new RegraNegocioException("Uma aula teórica não usa veículo.");
            if (tipoAula == TipoAula.Pratica && idVeiculo == null)
                throw new RegraNegocioException("Uma aula prática precisa de um veículo.");
            if (data < Relogio.Hoje)
                throw new RegraNegocioException("Não se marcam aulas em datas passadas.");

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Sessao.ExigirInscricao(bd, idInscricao);
                ValidarInstrutor(bd, idInstrutor, data, idBloco);
                if (idVeiculo != null)
                    ValidarVeiculo(bd, idVeiculo.Value, idCategoria, data, idBloco);

                int idAgendamento = AgendamentoDados.Inserir(bd, idCategoria, idInstrutor, idVeiculo, idBloco, data, tipoAula);
                ColocarAluno(bd, AgendamentoDados.Obter(bd, idAgendamento), idInscricao);
                AuditoriaServico.Registar(bd, "Marcar aula", Entidade, idAgendamento,
                    tipoAula + " em " + data.ToString("dd/MM/yyyy") + ", inscrição " + idInscricao);

                bd.Confirmar();
                return idAgendamento;
            }
        }

        public static void AdicionarAluno(int idAgendamento, int idInscricao)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                ColocarAluno(bd, ObterAula(bd, idAgendamento), idInscricao);
                AuditoriaServico.Registar(bd, "Juntar aluno à aula", Entidade, idAgendamento, "inscrição " + idInscricao);

                bd.Confirmar();
            }
        }

        public static void RemoverAluno(int idAgendamento, int idInscricao)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                ValidarSaidaDoAluno(bd, idAgendamento, idInscricao);
                if (AgendamentoDados.ContarAlunos(bd, idAgendamento) == 1)
                    throw new RegraNegocioException("A aula tem de ficar com pelo menos um aluno. Cancele a aula.");

                AgendamentoDados.RemoverAluno(bd, idAgendamento, idInscricao);
                AuditoriaServico.Registar(bd, "Retirar aluno da aula", Entidade, idAgendamento, "inscrição " + idInscricao);

                bd.Confirmar();
            }
        }

        public static void CancelarAula(int idAgendamento)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Agendamento aula = ObterAula(bd, idAgendamento);
                if (aula.Estado == EstadoAgendamento.Cancelado)
                    throw new RegraNegocioException("A aula já está cancelada.");
                if (AulaDados.ContarPresencas(bd, idAgendamento) > 0)
                    throw new RegraNegocioException("A aula já tem presenças registadas, não pode ser cancelada.");

                AgendamentoDados.Cancelar(bd, idAgendamento);
                AuditoriaServico.Registar(bd, "Cancelar aula", Entidade, idAgendamento, null);

                bd.Confirmar();
            }
        }

        public static void DesmarcarAluno(int idAgendamento, int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Sessao.ExigirInscricao(bd, idInscricao);
                Agendamento aula = ObterAula(bd, idAgendamento);
                ValidarSaidaDoAluno(bd, idAgendamento, idInscricao);
                if (aula.Estado == EstadoAgendamento.Cancelado)
                    throw new RegraNegocioException("A aula já está cancelada.");
                if (aula.Data < Relogio.Hoje)
                    throw new RegraNegocioException("A aula já passou.");

                bool eOUnicoAluno = AgendamentoDados.ContarAlunos(bd, idAgendamento) == 1;
                if (eOUnicoAluno)
                    AgendamentoDados.Cancelar(bd, idAgendamento);
                else
                    AgendamentoDados.RemoverAluno(bd, idAgendamento, idInscricao);
                AuditoriaServico.Registar(bd, "Desmarcar aula", Entidade, idAgendamento,
                    "inscrição " + idInscricao + (eOUnicoAluno ? ", aula cancelada" : ", aluno retirado"));

                bd.Confirmar();
            }
        }

        private static Agendamento ObterAula(Ligacao bd, int idAgendamento)
        {
            Agendamento aula = AgendamentoDados.Obter(bd, idAgendamento);
            if (aula == null)
                throw new RegraNegocioException("A aula não existe.");
            return aula;
        }

        private static void ValidarSaidaDoAluno(Ligacao bd, int idAgendamento, int idInscricao)
        {
            if (!AgendamentoDados.EstaNaAula(bd, idAgendamento, idInscricao))
                throw new RegraNegocioException("O aluno não está nesta aula.");
            if (AulaDados.ExistePresenca(bd, idAgendamento, idInscricao))
                throw new RegraNegocioException("A presença deste aluno já foi registada, não pode ser retirado da aula.");
        }

        private static void ValidarInstrutor(Ligacao bd, int idInstrutor, DateTime data, int idBloco)
        {
            if (!CatalogoDados.CarteiraValida(bd, idInstrutor, data))
                throw new RegraNegocioException("A carteira profissional do instrutor não é válida nessa data.");
            if (!CatalogoDados.InstrutorDisponivel(bd, idInstrutor, Relogio.DiaDaSemana(data), idBloco))
                throw new RegraNegocioException("O instrutor não tem disponibilidade nesse dia da semana e bloco.");
            if (AgendamentoDados.InstrutorOcupado(bd, idInstrutor, data, idBloco))
                throw new RegraNegocioException("O instrutor já tem uma aula marcada nesse dia e bloco.");
        }

        private static void ValidarVeiculo(Ligacao bd, int idVeiculo, int idCategoria, DateTime data, int idBloco)
        {
            Veiculo veiculo = CatalogoDados.ObterVeiculo(bd, idVeiculo);
            if (veiculo == null)
                throw new RegraNegocioException("O veículo não existe.");
            if (veiculo.IdCategoria != idCategoria)
                throw new RegraNegocioException("O veículo não é da categoria da aula.");
            if (veiculo.Estado != EstadoVeiculo.Ativo)
                throw new RegraNegocioException("O veículo não está ativo.");
            if (AgendamentoDados.VeiculoOcupado(bd, idVeiculo, data, idBloco))
                throw new RegraNegocioException("O veículo já está ocupado nesse dia e bloco.");
        }

        private static void ColocarAluno(Ligacao bd, Agendamento aula, int idInscricao)
        {
            if (aula.Estado != EstadoAgendamento.Marcado)
                throw new RegraNegocioException("A aula está cancelada.");
            if (aula.Data < Relogio.Hoje)
                throw new RegraNegocioException("A aula já passou.");

            Inscricao inscricao = InscricaoDados.Obter(bd, idInscricao);
            if (inscricao == null)
                throw new RegraNegocioException("A inscrição não existe.");
            if (inscricao.Estado != EstadoInscricao.Ativa)
                throw new RegraNegocioException("A inscrição do aluno não está ativa.");
            if (!InscricaoDados.TemCategoria(bd, idInscricao, aula.IdCategoria))
                throw new RegraNegocioException("O aluno não está inscrito na categoria desta aula.");
            if (AgendamentoDados.EstaNaAula(bd, aula.Id, idInscricao))
                throw new RegraNegocioException("O aluno já está nesta aula.");

            if (aula.TipoAula == TipoAula.Pratica)
            {
                int maximo = CatalogoDados.MaxAlunosPratica(bd, aula.IdCategoria);
                if (AgendamentoDados.ContarAlunos(bd, aula.Id) >= maximo)
                    throw new RegraNegocioException("A aula já tem o máximo de alunos desta categoria (" + maximo + ").");
            }

            if (AgendamentoDados.AlunoOcupado(bd, inscricao.IdAluno, aula.Data, aula.IdBloco))
                throw new RegraNegocioException("O aluno já tem outra aula marcada nesse dia e bloco.");

            int aulasDoPacote = aula.TipoAula == TipoAula.Teorica
                ? inscricao.AulasTeoricasPacote
                : inscricao.AulasPraticasPacote;
            if (AgendamentoDados.ContarAulasDaInscricao(bd, idInscricao, aula.TipoAula) >= aulasDoPacote)
                throw new RegraNegocioException(
                    "O aluno já tem marcadas todas as aulas deste tipo a que o pacote dá direito (" + aulasDoPacote + ").");

            AgendamentoDados.InserirAluno(bd, aula.Id, idInscricao, aula.IdCategoria);
        }
    }
}
