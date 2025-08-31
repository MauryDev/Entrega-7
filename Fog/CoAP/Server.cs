using CoAP;
using CoAP.Net;
using CoAP.Server;
using CoAP.Server.Resources;
using System.Net;

namespace Fog.CoAP
{
    internal class Server
    {
        public CoapServer server { get; set; }
        public MQTT.Server ServerMQTT { get; set; }
        public class EstufaResource : Resource
        {
            Action<CoapExchange> onGet;
            public EstufaResource(string Name, Action<CoapExchange> onGet) : base(Name)
            {
                this.onGet = onGet;

                Attributes.Title = "GET a friendly greeting!";
            }
            protected override void DoGet(CoapExchange exchange)
            {
                onGet(exchange);
                
            }
            protected override void DoPost(CoapExchange exchange)
            {
                
                exchange.Respond(StatusCode.Unauthorized ,"Invalid Request".EncryptJSON());
            }
            

        }
        public Server(MQTT.Server mqttServer, CoAPConfig config) {

            this.ServerMQTT = mqttServer;
            server = new();
            var iPAddress = Dns.GetHostEntry(config.Host).AddressList.FirstOrDefault();
            if (iPAddress != null)
            {
                server.AddEndPoint(iPAddress, config.Port);
            }
            var estufa = new Resource("estufa");
            estufa.Add(new EstufaResource("Sensor", OnSensorGet));
            estufa.Add(new EstufaResource("Atuador", OnAtuadorGet));
            estufa.Add(new EstufaResource("Alerta", OnAlertaGet));

            server.Add(estufa);
        }
        public void OnSensorGet(CoapExchange exchange)
        {
            var sensorData = ServerMQTT.sensorCollectionData;
            var json = System.Text.Json.JsonSerializer.Serialize(sensorData.sensorsData);
            exchange.Respond(StatusCode.Content, json.EncryptJSON());
        }

        public void OnAtuadorGet(CoapExchange exchange)
        {
            var sensorData = ServerMQTT.atuadorCollectionData;
            var json = System.Text.Json.JsonSerializer.Serialize(sensorData.atuadorData);
            exchange.Respond(StatusCode.Content, json.EncryptJSON());
        }
        public void OnAlertaGet(CoapExchange exchange)
        {
            var sensorData = ServerMQTT.alertaCollectionData;
            var json = System.Text.Json.JsonSerializer.Serialize(sensorData.alertaData);
            exchange.Respond(StatusCode.Content, json.EncryptJSON());
        }
        public void Start()
        {
            server.Start();

        }


    }
}
