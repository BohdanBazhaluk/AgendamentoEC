using System;
using EscolaConducao.Dados;
using EscolaConducao.Servicos;
using static EscolaConducao.Testes.DadosBase;

namespace EscolaConducao.Testes
{
    static class TestesAlunos
    {
        private static readonly DateTime Nascimento = new DateTime(2004, 5, 20);

        public static void Correr()
        {
            Program.Grupo("Alunos");
            Program.Teste("Aluno válido fica gravado", AlunoValido);
            Program.Teste("O nome, o email e a data de nascimento têm de ser válidos", DadosInvalidos);
            Program.Teste("O NIF tem de ter 9 algarismos", NifInvalido);
            Program.Teste("Não há dois alunos com o mesmo NIF", NifRepetido);
            Program.Teste("Não há dois alunos com o mesmo email", EmailRepetido);
            Program.Teste("Um aluno pode ser alterado mantendo o seu NIF e email", AlterarAluno);
        }

        private static void AlunoValido()
        {
            AlunoServico.Criar("Nuno Faria", "299999999", "nuno@mail.pt", "910000000", Nascimento);

            Verificar.Igual(1, Contar("SELECT COUNT(*) FROM Aluno WHERE nif = '299999999'"));
        }

        private static void DadosInvalidos()
        {
            Verificar.Recusa("nome do aluno", () =>
                AlunoServico.Criar("  ", "299999999", "nuno@mail.pt", null, Nascimento));
            Verificar.Recusa("email válido", () =>
                AlunoServico.Criar("Nuno Faria", "299999999", "nuno.mail.pt", null, Nascimento));
            Verificar.Recusa("anterior a hoje", () =>
                AlunoServico.Criar("Nuno Faria", "299999999", "nuno@mail.pt", null, DateTime.Today));
        }

        private static void NifInvalido()
        {
            Verificar.Recusa("9 algarismos", () =>
                AlunoServico.Criar("Nuno Faria", "29999999", "nuno@mail.pt", null, Nascimento));
            Verificar.Recusa("9 algarismos", () =>
                AlunoServico.Criar("Nuno Faria", "29999999A", "nuno@mail.pt", null, Nascimento));
        }

        private static void NifRepetido()
        {
            Verificar.Recusa("esse NIF", () =>
                AlunoServico.Criar("Nuno Faria", NifDaJoana, "nuno@mail.pt", null, Nascimento));
        }

        private static void EmailRepetido()
        {
            Verificar.Recusa("esse email", () =>
                AlunoServico.Criar("Nuno Faria", "299999999", EmailDaJoana, null, Nascimento));
        }

        private static void AlterarAluno()
        {
            AlunoServico.Atualizar(AlunaJoana, "Joana Silva Matos", NifDaJoana, EmailDaJoana, "919999999", Nascimento);

            Verificar.Igual(1, Contar(
                "SELECT COUNT(*) FROM Aluno WHERE id_aluno = @id AND nome = 'Joana Silva Matos' AND telefone = '919999999'",
                Ligacao.Parametro("@id", AlunaJoana)));
        }
    }
}
