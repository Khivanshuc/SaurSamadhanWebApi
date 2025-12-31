using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CredaData.Common
{
    public class SymmetricEncryptionHelper
    {
        private static readonly byte[] key = { 22, 202, 44, 20, 160, 201, 143, 66, 53, 19, 82, 89, 79, 178, 125, 203, 172, 71, 184, 209, 127, 173, 43, 103, 23, 116, 200, 206, 244, 235, 235, 185 };
        private static readonly byte[] iv = { 55, 129, 216, 23, 125, 201, 141, 55, 120, 91, 15, 224, 30, 128, 92, 39 };

        public static string Encrypt(string plainText)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var encryptor = aes.CreateEncryptor())
                using (var memoryStream = new MemoryStream())
                using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                {
                    byte[] plaintextBytes = Encoding.UTF8.GetBytes(plainText);
                    cryptoStream.Write(plaintextBytes, 0, plaintextBytes.Length);
                    cryptoStream.FlushFinalBlock();
                    return Convert.ToBase64String(memoryStream.ToArray());
                }
            }
        }

        internal static string Decrypt(string cipherText)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var decryptor = aes.CreateDecryptor())
                using (var memoryStream = new MemoryStream(Convert.FromBase64String(cipherText)))
                using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                using (var cryptoStreamReader = new StreamReader(cryptoStream, Encoding.UTF8))
                {
                    return cryptoStreamReader.ReadToEnd();
                }
            }
        }
    }
}
