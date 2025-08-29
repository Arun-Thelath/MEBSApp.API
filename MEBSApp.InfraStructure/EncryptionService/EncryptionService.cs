using MEBSApp.Domain.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace MEBSApp.Infrastructure.EncryptionService
{
    public class EncryptionService : IEncryptionService
    {
        private readonly byte[] Key = Encoding.UTF8.GetBytes("Your32CharEncryptionKeyHere1234567890"); // Use a 32-byte key for AES-256
        private string? encryptionKey;

        public EncryptionService(string? encryptionKey)
        {
            this.encryptionKey = encryptionKey;
        }

        public string Encrypt(string plainText)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = Key;
                aes.GenerateIV(); // Generate a new IV for each encryption session

                using (var ms = new MemoryStream())
                {
                    // Write the IV at the beginning of the memory stream
                    ms.Write(aes.IV, 0, aes.IV.Length);

                    using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (var sw = new StreamWriter(cs))
                    {
                        sw.Write(plainText);
                    }

                    // Convert the memory stream to a Base64 string for easy storage/transmission
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }
        public string Decrypt(string cipherText)
        {
            var encryptedBytes = Convert.FromBase64String(cipherText);

            using (var aes = Aes.Create())
            {
                aes.Key = Key;

                // Extract the IV from the beginning of the encrypted data
                byte[] iv = new byte[aes.BlockSize / 8];
                Array.Copy(encryptedBytes, 0, iv, 0, iv.Length);
                aes.IV = iv;

                // Extract the encrypted content (after the IV)
                using (var ms = new MemoryStream(encryptedBytes, iv.Length, encryptedBytes.Length - iv.Length))
                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var reader = new StreamReader(cs))
                {
                    // Read and return the decrypted content
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
