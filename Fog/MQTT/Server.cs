using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Server;

using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace Fog.MQTT
{
    internal class Server
    {
        
        Dictionary<string, string> Users;
        MqttServer mqttServer;
        public SensorCollectionData sensorCollectionData { get; set; }
        public AtuadorCollectionData atuadorCollectionData { get; set; }
        public AlertaCollectionData alertaCollectionData { get; set; }

        public Server(MqttServerConfig config)
        {
            Users = config.Users;
            sensorCollectionData = new();
            atuadorCollectionData = new();
            var mqttServerFactory = new MqttServerFactory();
            var mqttServerOptionsBuilder = new MqttServerOptionsBuilder()
                .WithDefaultEndpoint();

            
            ConfigureServerOptions(mqttServerOptionsBuilder, config);

            var optionServer = mqttServerOptionsBuilder.Build();
            mqttServer = mqttServerFactory.CreateMqttServer(optionServer);
            mqttServer.ValidatingConnectionAsync += MqttServer_ValidatingConnectionAsync;
            mqttServer.InterceptingPublishAsync += MqttServer_InterceptingPublishAsync;
            mqttServer.InterceptingSubscriptionAsync += MqttServer_InterceptingSubscriptionAsync;
        }

        private Task MqttServer_InterceptingSubscriptionAsync(InterceptingSubscriptionEventArgs arg)
        {
            var paths = arg.TopicFilter.Topic.Split("/");
            if (!(paths.Length == 4 && paths[0] == "estufa-atuador" && paths[3] == "set"))
            {
                arg.ProcessSubscription = false;
            }
            return Task.CompletedTask;
        }

        public async Task Start()
        {
            await mqttServer.StartAsync();
        }


        private static void ConfigureServerOptions(MqttServerOptionsBuilder builder, MqttServerConfig config)
        {
            var certificado = File.ReadAllBytes(config.CertificateFile);
            var certificado2 = X509CertificateLoader.LoadPkcs12(certificado, config.CertificatePassword);
            builder
                .WithEncryptedEndpoint()
                .WithEncryptedEndpointPort(config.TlsPort)
                .WithEncryptionCertificate(certificado2)
                .WithClientCertificate((obj, cert, chain, sllpolicy) => {

                    return true;
                })
                .WithEncryptionSslProtocol(SslProtocols.Tls12)
                .WithoutDefaultEndpoint();
        }

        private Task MqttServer_InterceptingPublishAsync(InterceptingPublishEventArgs arg)
        {
            var appmsg = arg.ApplicationMessage;
            var paths = arg.ApplicationMessage.Topic.Split("/");
            if (paths[0] == "estufa-sensor" && paths.Length == 3)
            {
                var sensorName = paths[1];
                var name = paths[2];
                var message = appmsg.ConvertPayloadToString();
                if (message != null)
                {
                    try
                    {
                        var json = JsonSerializer.Deserialize<Entrega7.Shared.SensorData>(message);
                        if (json != null && json.name == name && json.value.ValueKind != JsonValueKind.Null)
                        {
                            sensorCollectionData.Set(sensorName, name, json);
                            return Task.CompletedTask;
                        }

                    }
                    catch (Exception)
                    {


                    }


                }
            }
            else if (paths[0] == "estufa-alerta" && paths.Length == 2)
            {
                var alertaName = paths[1];
                var message = appmsg.ConvertPayloadToString();
                if (message != null)
                {
                    try
                    {
                        var json = JsonSerializer.Deserialize<Entrega7.Shared.AlertaData>(message);
                        if (json != null && json.name == alertaName && json.message != null)
                        {
                            alertaCollectionData.Add(alertaName, json);
                            return Task.CompletedTask;
                        }

                    }
                    catch (Exception)
                    {


                    }


                }
            }
            else if (paths[0] == "estufa-atuador" && paths.Length == 4 &&
                paths[3] == "set" || paths[3] == "get")
            {

                var atuadorNome = paths[1];
                var name = paths[2];
                var message = appmsg.ConvertPayloadToString();
                if (message != null)
                {
                    try
                    {
                        var json = JsonSerializer.Deserialize<Entrega7.Shared.AtuadorData>(message);
                        if (json != null && json.name == name && json.value.ValueKind != JsonValueKind.Null)
                        {
                            if (paths[3] == "get")
                            {
                                atuadorCollectionData.Set(atuadorNome, name, json);
                            }

                            return Task.CompletedTask;
                        }

                    }
                    catch (Exception)
                    {


                    }


                }
                return Task.CompletedTask;
            }

            arg.ProcessPublish = false;
            
            return Task.CompletedTask;
        }

        private Task MqttServer_ValidatingConnectionAsync(ValidatingConnectionEventArgs arg)
        {
            if (!Users.TryGetValue(arg.UserName, out string? password) || password != arg.Password)
            {
                arg.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
            }

            return Task.CompletedTask;
        }
    }
}
