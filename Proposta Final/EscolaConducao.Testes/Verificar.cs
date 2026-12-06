using System;
using EscolaConducao.Servicos;

namespace EscolaConducao.Testes
{
    static class Verificar
    {
        public static void Recusa(string mensagemEsperada, Action operacao)
        {
            try
            {
                operacao();
            }
            catch (RegraNegocioException ex)
            {
                if (!ex.Message.Contains(mensagemEsperada))
                    throw new Exception("Foi recusada por outra regra: " + ex.Message);
                return;
            }
            throw new Exception("Devia ter sido recusada (" + mensagemEsperada + ") e foi aceite.");
        }

        public static void Igual(object esperado, object obtido)
        {
            if (!Equals(esperado, obtido))
                throw new Exception("Esperava " + esperado + " e obteve " + obtido + ".");
        }
    }
}
