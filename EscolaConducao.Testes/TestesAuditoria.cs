using System;
using EscolaConducao.Dados;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;
using static EscolaConducao.Testes.DadosBase;

namespace EscolaConducao.Testes
{
    static class TestesAuditoria
    {
        public static void Correr()
        {
            Program.Grupo("Auditoria");
            Program.Teste("A operação fica registada com o utilizador que a fez", QuemFezOQue);
            Program.Teste("Uma operação recusada não deixa registo", RecusadaNaoFicaRegistada);
            Program.Teste("As entradas ficam registadas, com e sem sucesso", EntradasRegistadas);
            Program.Teste("Cada operação crítica deixa um registo", OperacoesCriticas);
            Program.Teste("A consulta da auditoria respeita o intervalo de datas", ConsultaPorDatas);
        }

        private static int Registos(string operacao)
        {
            return Contar(
                "SELECT COUNT(*) FROM Auditoria WHERE operacao = @operacao", Ligacao.Parametro("@operacao", operacao));
        }

        private static void QuemFezOQue()
        {
            EntrarComo("joana");
            int aula = AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Carlos, Clio, Bloco9h, Terca, Joana);

            Verificar.Igual(1, Contar(@"
                SELECT COUNT(*) FROM Auditoria
                WHERE utilizador = 'joana' AND perfil = 'Cliente' AND operacao = 'Marcar aula'
                  AND entidade = 'Agendamento_Aula' AND id_registo = @aula",
                Ligacao.Parametro("@aula", aula)));
        }

        private static void RecusadaNaoFicaRegistada()
        {
            Verificar.Recusa("não é da categoria", () =>
                AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Carlos, Mota, Bloco9h, Terca, Joana));
            Verificar.Recusa("ultrapassa o preço", () => PagamentoServico.Registar(Joana, 5000m, "MBWay", "Pago"));

            Verificar.Igual(0, Contar("SELECT COUNT(*) FROM Auditoria"));
        }

        private static void EntradasRegistadas()
        {
            EntrarComo("joana");
            Verificar.Recusa("palavra-passe errados", () => UtilizadorServico.Entrar("joana", "errada"));
            Verificar.Recusa("palavra-passe errados", () => UtilizadorServico.Entrar("intruso", "errada"));

            Verificar.Igual(1, Contar("SELECT COUNT(*) FROM Auditoria WHERE operacao = 'Entrar' AND utilizador = 'joana'"));
            Verificar.Igual(1, Contar("SELECT COUNT(*) FROM Auditoria WHERE operacao = 'Entrada recusada' AND utilizador = 'joana'"));
            Verificar.Igual(1, Contar("SELECT COUNT(*) FROM Auditoria WHERE operacao = 'Entrada recusada' AND utilizador = 'intruso'"));
        }

        private static void OperacoesCriticas()
        {
            int idAluno = AlunoServico.Criar("Nuno Faria", "299999999", "nuno@mail.pt", null, new DateTime(2004, 5, 20));
            AlunoServico.Atualizar(idAluno, "Nuno Faria", "299999999", "nuno@mail.pt", "919999999", new DateTime(2004, 5, 20));
            UtilizadorServico.DefinirAcessoDoAluno(idAluno, "nuno", "Nuno#2026");
            int inscricao = InscricaoServico.Inscrever(idAluno, PacoteA1, "LA-2026-0100", DataDasLicencas, 50m, "MBWay", "Pendente");

            int pagamento = Contar(
                "SELECT id_pagamento FROM Pagamento WHERE id_inscricao = @id", Ligacao.Parametro("@id", inscricao));
            PagamentoServico.MarcarComoPago(pagamento);
            PagamentoServico.Anular(pagamento);

            int exame = ExameServico.Marcar(inscricao, CategoriaA1, "Teorico", new DateTime(2027, 3, 1, 10, 0, 0), "IMT Aveiro", false);
            ExameServico.RegistarTaxaPaga(exame);
            ExameServico.RegistarResultado(exame, "Aprovado");

            int aula = AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaA1, Carlos, Mota, Bloco9h, Terca, inscricao);
            AgendamentoServico.AdicionarAluno(aula, Rui);
            AgendamentoServico.RemoverAluno(aula, Rui);
            AulaServico.RegistarPresenca(aula, inscricao, Presenca.Presente, 4, null);

            int outraAula = AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaA1, Carlos, Mota, Bloco10h, Terca, Rui);
            AgendamentoServico.CancelarAula(outraAula);
            int terceiraAula = AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaA1, Carlos, Mota, Bloco11h, Terca, Rui);
            AgendamentoServico.DesmarcarAluno(terceiraAula, Rui);

            InscricaoServico.AlterarEstado(inscricao, "Concluida");

            string[] umaVez =
            {
                "Criar aluno", "Alterar aluno", "Definir acesso do aluno", "Inscrever", "Registar pagamento",
                "Confirmar pagamento", "Anular pagamento", "Marcar exame", "Registar taxa do IMT",
                "Registar resultado do exame", "Juntar aluno à aula", "Retirar aluno da aula", "Registar presença",
                "Cancelar aula", "Desmarcar aula", "Alterar estado da inscrição"
            };
            foreach (string operacao in umaVez)
                Verificar.Igual(1, Registos(operacao));
            Verificar.Igual(3, Registos("Marcar aula"));
            Verificar.Igual(0, Contar("SELECT COUNT(*) FROM Auditoria WHERE utilizador <> 'funcionario'"));
        }

        private static void ConsultaPorDatas()
        {
            AlunoServico.Criar("Nuno Faria", "299999999", "nuno@mail.pt", null, new DateTime(2004, 5, 20));

            Verificar.Igual(1, AuditoriaServico.Listar(DateTime.Today, DateTime.Today).Rows.Count);
            Verificar.Igual(0, AuditoriaServico.Listar(DateTime.Today.AddDays(-7), DateTime.Today.AddDays(-1)).Rows.Count);
        }
    }
}
