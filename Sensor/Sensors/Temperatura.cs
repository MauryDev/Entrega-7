using Edges.MQTT;

using System.Text.Json;

namespace Edges.Sensors
{
    internal class Temperatura: AtuadorBase, ISensor
    {
        public double Value { get; set; }

        object ISensor.Value => Value;

        public string SensorType => nameof(Temperatura);


        public Temperatura(string name) : base(name) {
            Value = 25;
        }


        public void Update()
        {

            Value += (_random.NextDouble() * 1.0) - 0.5;
            Value = Math.Clamp(Value, 5.0, 40.0);
        }
    }
}
