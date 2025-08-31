using System.Security.Cryptography;
using System.Text;


namespace ServerAPI.Services;

public class SafeJSON
{
    private readonly ICryptoTransform enc;
    private ICryptoTransform dec;

    public SafeJSON(IConfiguration configurationManager)
    {
        var key = configurationManager["CoAP:Key"];
        var iv = configurationManager["CoAP:IV"];

        var Iv = Encoding.UTF8.GetBytes(iv);
        var Key = Encoding.UTF8.GetBytes(key);
        using var aesAlg = Aes.Create();
        aesAlg.Key = Key;
        aesAlg.IV = Iv;
        enc = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
        dec = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
    }
  

    public string Encrypt(string plainText)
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

    public string Decrypt(string encryptedText)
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


}
