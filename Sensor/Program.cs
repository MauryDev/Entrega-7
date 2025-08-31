// See https://aka.ms/new-console-template for more information
using Edges.Atuador;
using Edges.Sensors;
using Microsoft.Extensions.Configuration;


var builder = new ConfigurationBuilder()
               .AddJsonFile("appsettings.json", false, true);



IConfiguration configuration = builder.Build();


var _brokerHost = configuration["MqttBroker:Host"];
var _brokerPort = int.Parse(configuration["MqttBroker:Port"]);
var _username = configuration["MqttBroker:Username"];
var _password = configuration["MqttBroker:Password"];

var sensorsEdge =  SensorsFile.GetSensors()?.ToDictionary((val) => val?.Name!);
var atuadoresEdge = AtuadoresFile.GetAtuadores()?.ToDictionary((val) => val?.Name!);

Edges.MQTT.Client client = new(_brokerHost, _brokerPort, _username, _password);
await client.Start();


foreach (var atuador in atuadoresEdge)
{
    var atuadorObj = atuador.Value!;
    await client.Subcribe(atuadorObj!);
}



while (true)
{
    if (sensorsEdge != null)
    {
        foreach (var sensorKeyValuePair in sensorsEdge)
        {
            var sensor = sensorKeyValuePair.Value!;
            sensor.Update();
            await client.Send(sensor);

        }
        foreach (var atuador in atuadoresEdge)
        {
            var atuadorObj = atuador.Value!;
            await client.Send(atuadorObj!);
        }
    }


    var temperatura = sensorsEdge?["temperatura1"] as Temperatura;
    var umidade = sensorsEdge?["umidade1"] as Umidade;
    var gas = sensorsEdge?["gas1"] as Gas;

    var aquecedor = atuadoresEdge?["aquecedor1"];
    var refrigerador = atuadoresEdge["refrigerador1"] as Refrigerador;
    var alarme = atuadoresEdge["alarme1"] as Alarme;

    var enableAquecedor = temperatura.Value < 15.0;
    var enableResfriador = temperatura.Value > 30.0;
    var enableAlarme = umidade.Value < 40 || umidade.Value > 80;


    await client.SendSet(aquecedor!, enableAquecedor);
    await client.SendSet(refrigerador!, enableResfriador);
    await client.SendSet(alarme!, enableAlarme);
    if (gas.Value > 1200)
    {
        await client.SendAlert("gas1","O nível de gás está acima do normal, verifique o sistema de gás.");
    }
    Console.WriteLine($"Temp: {temperatura.Value:0.0}C, Umid: {umidade.Value:0.0}%, Aquecedor: {enableAquecedor}, Resfriador: {enableResfriador}, Alarme: {enableAlarme}");
    await Task.Delay(5000);
}