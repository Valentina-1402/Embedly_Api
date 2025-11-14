using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace VirtualAccountPortal.Shared.Helpers
{
    public class HashHelper
    {
        private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public static string ComputeSha256Hash(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static string GenerateRandomAlphanumericString(int length)
        {
            char[] result = new char[length];

            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] randomBytes = new byte[length];
                rng.GetBytes(randomBytes);

                for (int i = 0; i < length; i++)
                {
                    int index = randomBytes[i] % Characters.Length;
                    result[i] = Characters[index];
                }
            }

            return new string(result);
        }

        public static bool ValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            if (sslPolicyErrors != SslPolicyErrors.None)
            {
                return false;
            }

            if (chain.ChainPolicy.VerificationFlags == 0 &&
                chain.ChainPolicy.RevocationMode == X509RevocationMode.Online)
            {
                return true;
            }

            X509Chain newChain = new X509Chain();
            X509ChainElementCollection chainElements = chain.ChainElements;

            for (int i = 1; i < chainElements.Count - 1; i++)
            {
                newChain.ChainPolicy.ExtraStore.Add(chainElements[i].Certificate);
            }

            return newChain.Build(chainElements[0].Certificate);
        }
    }
}