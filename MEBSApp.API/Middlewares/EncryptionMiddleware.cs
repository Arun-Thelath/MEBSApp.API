using System.Security.Cryptography;
using System.Text;

namespace MEBSApp.API.Middlewares
{
    public class EncryptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly byte[] _key;

        public EncryptionMiddleware(RequestDelegate next, byte[] key)
        {
            _next = next;
            _key = key;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Decrypt request body
            if (context.Request.Body.CanRead && context.Request.ContentLength > 0)
            {
                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                var requestBody = await reader.ReadToEndAsync();

                // Check for non-empty request content
                if (!string.IsNullOrEmpty(requestBody))
                {
                    var decryptedRequestBody = Decrypt(Convert.FromBase64String(requestBody));

                    // Re-assign the decrypted content to the request body
                    var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(decryptedRequestBody));
                    context.Request.Body = memoryStream;
                    context.Request.ContentLength = memoryStream.Length;
                    context.Request.Body.Seek(0, SeekOrigin.Begin);
                }
            }

            // Clone the original response body stream
            var originalResponseBodyStream = context.Response.Body;
            await using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            // Encrypt the response body
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseBodyText = await new StreamReader(context.Response.Body).ReadToEndAsync();
            var encryptedResponseBody = Encrypt(responseBodyText);

            // Write the encrypted content to the original response stream
            context.Response.Body = originalResponseBodyStream;
            context.Response.ContentLength = encryptedResponseBody.Length;
            await context.Response.WriteAsync(encryptedResponseBody);
        }

        private string Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.GenerateIV();

            using var ms = new MemoryStream();

            // Write IV to the beginning of the memory stream
            ms.Write(aes.IV, 0, aes.IV.Length);

            using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            using (var writer = new StreamWriter(cs))
            {
                writer.Write(plainText);
            }

            return Convert.ToBase64String(ms.ToArray());
        }

        private string Decrypt(byte[] cipherText)
        {
            using var memoryStream = new MemoryStream(cipherText);
            byte[] iv = new byte[16];
            memoryStream.Read(iv, 0, iv.Length);

            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = iv;

            using var cs = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using var reader = new StreamReader(cs);

            return reader.ReadToEnd();
        }
    }
}
