using System;
using System.Security.Cryptography;

namespace EscolaConducao.Servicos
{
    public static class PalavraPasse
    {
        private const int Iteracoes = 100000;

        public static string NovoSalt()
        {
            byte[] salt = new byte[16];
            using (RandomNumberGenerator gerador = RandomNumberGenerator.Create())
            {
                gerador.GetBytes(salt);
            }
            return Convert.ToBase64String(salt);
        }

        public static string Hash(string palavraPasse, string salt)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                palavraPasse, Convert.FromBase64String(salt), Iteracoes, HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(pbkdf2.GetBytes(32));
            }
        }
    }
}
