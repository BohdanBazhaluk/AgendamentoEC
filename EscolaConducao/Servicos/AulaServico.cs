using EscolaConducao.Dados;
using EscolaConducao.Modelos;

namespace EscolaConducao.Servicos
{
    public static class AulaServico
    {
        public static void RegistarPresenca(int idAgendamento, int idInscricao, string presenca, int? nota, string observacoes)
        {
            Sessao.ExigirFuncionario();

            if (presenca != Presenca.Presente && presenca != Presenca.Faltou)
                throw new RegraNegocioException("A presença tem de ser Presente ou Faltou.");
            if (nota != null && (nota < 1 || nota > 5))
                throw new RegraNegocioException("A nota do instrutor vai de 1 a 5.");
            if (presenca == Presenca.Faltou && nota != null)
                throw new RegraNegocioException("Um aluno que faltou não tem nota.");

            observacoes = (observacoes ?? "").Trim();
            if (observacoes == "")
                observacoes = null;

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Agendamento aula = AgendamentoDados.Obter(bd, idAgendamento);
                if (aula == null)
                    throw new RegraNegocioException("A aula não existe.");
                if (aula.Estado != EstadoAgendamento.Marcado)
                    throw new RegraNegocioException("Não se regista presença numa aula cancelada.");
                if (aula.Data > Relogio.Hoje)
                    throw new RegraNegocioException("A aula ainda não aconteceu.");
                if (!AgendamentoDados.EstaNaAula(bd, idAgendamento, idInscricao))
                    throw new RegraNegocioException("O aluno não está nesta aula.");
                if (AulaDados.ExistePresenca(bd, idAgendamento, idInscricao))
                    throw new RegraNegocioException("A presença deste aluno nesta aula já foi registada.");

                AulaDados.Inserir(bd, idAgendamento, idInscricao, presenca, nota, observacoes);
                AuditoriaServico.Registar(bd, "Registar presença", "Aula_Realizada", idAgendamento,
                    "inscrição " + idInscricao + ": " + presenca);

                bd.Confirmar();
            }
        }
    }
}
