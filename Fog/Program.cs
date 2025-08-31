using Fog.MQTT;
using System.Text.Json;

var configJson = File.ReadAllText("FogAppSettings.json");
var configData = JsonSerializer
    .Deserialize<JsonDocument>(configJson)
    .RootElement;
var configMQTT = configData
    .GetProperty("MQTT")
    .Deserialize<MqttServerConfig>();
var configCoAP = configData
    .GetProperty("CoAP")
    .Deserialize<Fog.CoAP.CoAPConfig>();

Fog.CoAP.SafeJSON.FromConfig(configCoAP);

var serverMQTT = new Server(configMQTT);
var serverCoAP = new Fog.CoAP.Server(serverMQTT, configCoAP);

await serverMQTT.Start();
serverCoAP.Start();

while (true)
{
    await Task.Delay(1000);
}