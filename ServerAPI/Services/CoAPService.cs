using CoAP;

namespace ServerAPI.Services
{
    public class CoAPService
    {
        public string Host { get; set; }
        public string Port { get; set; }
        SafeJSON safeJSON { get; set; }
        public CoAPService(IConfiguration configurationManager, SafeJSON safeJSON)
        {
            Host = configurationManager["CoAP:Host"];
            Port = configurationManager["CoAP:Port"];
            this.safeJSON = safeJSON;
        }
        public (string?,bool) GetSensorData()
        {
            Request request = new(Method.GET)
            {
                URI = new Uri($"coap://{Host}:{Port}/estufa/Sensor")
            };
            request.Send();

            var response = request.WaitForResponse(1000);
            if (response != null && response.IsResponse)
            {
                return (safeJSON.Decrypt(response.PayloadString),true);
            }
            return (null,false);
        }

        public (string?, bool) GetAtuadorData()
        {
            Request request = new(Method.GET)
            {
                URI = new Uri($"coap://{Host}:{Port}/estufa/Atuador")
            };
            request.Send();

            var response = request.WaitForResponse(1000);
            if (response != null && response.IsResponse)
            {
                return (safeJSON.Decrypt(response.PayloadString), true);
            }
            return (null, false);
        }

        public (string?, bool) GetAlertaData()
        {
            Request request = new(Method.GET)
            {
                URI = new Uri($"coap://{Host}:{Port}/estufa/Alerta")
            };
            request.Send();

            var response = request.WaitForResponse(1000);
            if (response != null && response.IsResponse)
            {
                return (safeJSON.Decrypt(response.PayloadString), true);
            }
            return (null, false);
        }
    }
}
