

using System.Text.Json;

namespace Edges.Sensors;

public static class SensorsFile
{
    public class SensorInfo
    {
        public string Name { get; set; }
        public string SensorType { get; set; }
    }

    internal static IEnumerable<ISensor?>? GetSensors()
    {
        var fileTxt = File.ReadAllText("Sensors/sensors.json");
        var objJson = JsonSerializer.Deserialize<SensorInfo[]>(fileTxt);


        return objJson?.Select<SensorInfo,ISensor?>((sensorifo) => {
            var name = sensorifo.Name;
            return sensorifo.SensorType switch
            {
                "Temperatura" => new Temperatura(name),
                "Umidade" => new Umidade(name),
                "Gas" => new Gas(name),
                _ => null,
            };
        });
    }
}