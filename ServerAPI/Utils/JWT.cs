using System.Text;

namespace ServerAPI.Utils
{
    public static class JWT
    {
        public static byte[] Key { get; set; } 
        public static void FromConfiguration(ConfigurationManager configurationManager)
        {
            var jwtKey = configurationManager["Jwt:Key"] ?? "UmaChaveSecretaMuitoLongaESeguraParaTestes";
            Key = Encoding.ASCII.GetBytes(jwtKey);

        }
    }
}
