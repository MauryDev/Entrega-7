using System.Security.Cryptography;
using System.Text;


namespace Fog.CoAP
{
    internal static class SafeJSON
    {
        static ICryptoTransform enc, dec;
        public static string EncryptJSON(this string json)
        {
            return Encrypt(json);
        }
        public static string DecryptJSON(this string json)
        {
            return Decrypt(json);
        }

        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return string.Empty;
            using var msEncrypt = new MemoryStream();
            using (var csEncrypt = new CryptoStream(msEncrypt, enc, CryptoStreamMode.Write))
            {
                using var swEncrypt = new StreamWriter(csEncrypt);
                swEncrypt.Write(plainText);
            }
            return Convert.ToBase64String(msEncrypt.ToArray());
        }

        public static string Decrypt(string encryptedText)
        {
            if (string.IsNullOrEmpty(encryptedText))
                return string.Empty;
            try
            {
                var cipherText = Convert.FromBase64String(encryptedText);


                using var msDecrypt = new MemoryStream(cipherText);
                using var csDecrypt = new CryptoStream(msDecrypt, dec, CryptoStreamMode.Read);
                using var srDecrypt = new StreamReader(csDecrypt);
                return srDecrypt.ReadToEnd();
            } catch
            {
                return string.Empty;

            }


        }


        public static void FromConfig(CoAPConfig config)
        {
            var Iv = Encoding.UTF8.GetBytes(config.IV);
            var Key = Encoding.UTF8.GetBytes(config.Key);
            using var aesAlg = Aes.Create();
            aesAlg.Key = Key;
            aesAlg.IV = Iv;
            enc = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
            dec = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

        }
    }
}
