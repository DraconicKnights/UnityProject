using System;
using System.IO;
using System.Security.Cryptography;

namespace Utils.Core
{
    public static class PemKeyUtils
    {
        // <summary>
        /// Loads an RSA public key from a PEM-formatted file that looks like:
        /// -----BEGIN PUBLIC KEY-----
        /// MIIBIjANBgkq…IDAQAB
        /// -----END PUBLIC KEY-----
        /// </summary>
        public static RSA LoadRsaPublicKey(string pemFilePath)
        {
            // 1) Read text and strip header/footer
            var pem = File.ReadAllText(pemFilePath)
                .Replace("-----BEGIN PUBLIC KEY-----", string.Empty)
                .Replace("-----END PUBLIC KEY-----", string.Empty)
                .Replace("\r", string.Empty)
                .Replace("\n", string.Empty)
                .Trim();

            // 2) Base64-decode the body
            byte[] keyBytes = Convert.FromBase64String(pem);

            // 3) Import the SubjectPublicKeyInfo (X.509) blob
            RSA rsa = RSA.Create();
            rsa.ImportSubjectPublicKeyInfo(keyBytes, out _);
            return rsa;
        }

    }
}