using System.IO;
using System.Security.Cryptography;

namespace FileStorageApp
{
    public static class FileEncryptor
    {
        private static readonly byte[] Key = new byte[32]
        {
            12,45,78,21,90,11,54,33,
            88,10,72,63,19,44,55,66,
            77,81,92,13,24,35,46,57,
            68,79,80,91,14,25,36,47
        };

        public static void Encrypt(Stream input, Stream output)
        {
            using var aes = Aes.Create();
            aes.Key = Key;
            aes.GenerateIV();

            // Write IV to file
            output.Write(aes.IV, 0, aes.IV.Length);

            using var crypto = new CryptoStream(output, aes.CreateEncryptor(), CryptoStreamMode.Write);
            input.CopyTo(crypto);
        }

        public static void Decrypt(Stream input, Stream output)
        {
            using var aes = Aes.Create();
            aes.Key = Key;

            // Read IV from file
            byte[] iv = new byte[16];
            input.Read(iv, 0, iv.Length);
            aes.IV = iv;

            using var crypto = new CryptoStream(input, aes.CreateDecryptor(), CryptoStreamMode.Read);
            crypto.CopyTo(output);
        }
    }
}