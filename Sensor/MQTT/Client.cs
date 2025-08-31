using Edges.Atuador;
using Edges.Sensors;
using MQTTnet;

using System.Text.Json;


namespace Edges.MQTT
{
    internal class Client
    {
        MqttClientFactory factory;
        IMqttClient mqttnet;
        MqttClientOptions options;
        Dictionary<string, Func<string,Task>> topics = new();
        public Client(string server, int port, string user,string password)
        {
            factory = new MqttClientFactory();
            mqttnet = factory.CreateMqttClient();
            
            options = new MqttClientOptionsBuilder().WithTcpServer(server, port)
             .WithTlsOptions(
               o =>
               {
                   // The used public broker sometimes has invalid certificates. This sample accepts all
                   // certificates. This should not be used in live environments.
                   o.WithCertificateValidationHandler(_ => true);

               })
             .WithCredentials(user,password)
             .Build();

            mqttnet.DisconnectedAsync += Mqttnet_DisconnectedAsync;
            mqttnet.ConnectedAsync += Mqttnet_ConnectedAsync;
            mqttnet.ApplicationMessageReceivedAsync += Mqttnet_ApplicationMessageReceivedAsync;
        }

        private Task Mqttnet_ConnectedAsync(MqttClientConnectedEventArgs arg)
        {
            foreach (var topic in topics.Keys)
            {
                mqttnet.SubscribeAsync(topic);
            }
            return Task.CompletedTask;
        }

        private async Task Mqttnet_ApplicationMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs args)
        {
            try
            {
                var appmsg = args.ApplicationMessage;
                var topic = appmsg.Topic;
                var message = appmsg.ConvertPayloadToString();
                if (topics.TryGetValue(topic, out var callback))
                {
                    await callback.Invoke(message);
                }
            }
            catch
            {
            }
           
        }

        public async Task Start()
        {
            try
            {
                var response = await mqttnet.ConnectAsync(options);
                Console.WriteLine(response);
            }
            catch (Exception)
            {
            }

        }

        private async Task Mqttnet_DisconnectedAsync(MqttClientDisconnectedEventArgs arg)
        {
            try
            {
                await Task.Delay(5000);

                await mqttnet.ConnectAsync(options);

            }
            catch (Exception)
            {

            }

        }

        public async Task Subcribe(string topic, Func<string, Task> Onpayload)
        {
            try
            {
                topics[topic] = Onpayload;
            }
            catch { }
        }
        public async Task Subcribe(IAtuador atuador)
        {
            try
            {
                var func = new Func<string, Task>((e) => {
                    var value = JsonSerializer.Deserialize<Entrega7.Shared.AtuadorData>(e);
                    atuador.Value = value?.value!;
                    return Task.CompletedTask;
                });

                await Subcribe($"estufa-atuador/{atuador.AtuadorType}/{atuador.Name}/set", func);
            }
            catch { }
        }

        public async Task Send(string topic, string payload)
        {
            try
            {
                if (mqttnet.IsConnected)
                {
                    await mqttnet.PublishStringAsync(topic, payload);
                }
            } catch { }
        }
        public async Task Send(ISensor sensor)
        {
            try
            {

               
                var value = sensor.Value;
                var element = JsonSerializer.SerializeToElement(value, value.GetType());
                Entrega7.Shared.SensorData data = new(sensor.Name, element, DateTime.UtcNow);
                await Send($"estufa-sensor/{sensor.SensorType}/{sensor.Name}", JsonSerializer.Serialize(data));
                
                
            }
            catch { }
        }
        public async Task Send(IAtuador atuador)
        {
            try
            {
                var value = atuador.Value;
                var element = JsonSerializer.SerializeToElement(value, value.GetType());
                Entrega7.Shared.SensorData data = new(atuador.Name, element, DateTime.UtcNow);
                await Send($"estufa-atuador/{atuador.AtuadorType}/{atuador.Name}/get", JsonSerializer.Serialize(data));
            }
            catch { }
        }

        
        public async Task SendSet(IAtuador atuador,object Value)
        {
            try
            {
                var element = JsonSerializer.SerializeToElement(Value, Value.GetType());
                Entrega7.Shared.SensorData data = new(atuador.Name, element, DateTime.UtcNow);
                await Send($"estufa-atuador/{atuador.AtuadorType}/{atuador.Name}/set", JsonSerializer.Serialize(data));
            }
            catch { }
        }

        public async Task SendAlert(string name, string message)
        {
            try
            {
                await Send($"estufa-alerta/{name}", JsonSerializer.Serialize(new Entrega7.Shared.AlertaData(name,message,DateTime.UtcNow)));
            }
            catch { }
        }
    }
}
