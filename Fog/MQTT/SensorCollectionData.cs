

namespace Fog.MQTT
{
    internal class SensorCollectionData
    {
        
        public Dictionary<string, Dictionary<string, Entrega7.Shared.SensorData>> sensorsData;
        public SensorCollectionData()
        {
            sensorsData = [];
        }
        public void Set(string SensorType, string Name, Entrega7.Shared.SensorData data)
        {
            if (sensorsData.TryGetValue(SensorType, out var SensorTypeData))
            {
                SensorTypeData[Name] = data;
            }
            else
            {
                sensorsData.Add(SensorType, new Dictionary<string, Entrega7.Shared.SensorData>()
                {
                    { Name, data }
                });
            }
        }
        public Entrega7.Shared.SensorData? Get(string SensorType, string Name)
        {
            if (sensorsData.TryGetValue(SensorType, out var SensorTypeData))
            {
                return SensorTypeData[Name];
            }
            return null;
        }

    }
}
