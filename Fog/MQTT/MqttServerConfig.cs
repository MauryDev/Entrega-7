
namespace Fog.MQTT;

public class MqttServerConfig
{
    public int DefaultPort { get; set; }
    public int TlsPort { get; set; }
    public string CertificateFile { get; set; } = "";
    public string CertificatePassword { get; set; } = "";
    public Dictionary<string, string> Users { get; set; } = [];
}
