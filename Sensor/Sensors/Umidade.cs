using Edges.MQTT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edges.Sensors
{
    internal class Umidade : AtuadorBase, ISensor
    {
        public double Value { get; set; }

        object ISensor.Value => Value;

        public string SensorType => nameof(Umidade);

        public Umidade(string name) : base(name) { }


        public void Update()
        {
            Value += (_random.NextDouble() * 2.0) - 1.0;
            Value = Math.Clamp(Value, 20.0, 95.0);
        }
    }
}
