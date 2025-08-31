

namespace Fog.MQTT
{
    internal class AtuadorCollectionData
    {
        
        public Dictionary<string, Dictionary<string, Entrega7.Shared.AtuadorData>> atuadorData;
        public AtuadorCollectionData()
        {
            atuadorData = [];
        }
        public void Set(string SensorType, string Name, Entrega7.Shared.AtuadorData data)
        {
            if (atuadorData.TryGetValue(SensorType, out var SensorTypeData))
            {
                SensorTypeData[Name] = data;
            }
            else
            {
                atuadorData.Add(SensorType, new Dictionary<string, Entrega7.Shared.AtuadorData>()
                {
                    { Name, data }
                });
            }
        }
        public Entrega7.Shared.AtuadorData? Get(string SensorType, string Name)
        {
            if (atuadorData.TryGetValue(SensorType, out var SensorTypeData))
            {
                return SensorTypeData[Name];
            }
            return null;
        }

    }
}
