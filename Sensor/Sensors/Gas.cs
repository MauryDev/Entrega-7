using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edges.Sensors
{
    internal class Gas : AtuadorBase, ISensor
    {
        public int Value { get; set; }

        object ISensor.Value => Value;

        public string SensorType => nameof(Gas);

        public Gas(string name) : base(name) {}

        public void Update()
        {
            Value += _random.Next(-5, 6);
            // Limita o valor para mantê-lo realista
            Value = Math.Clamp(Value, 200, 1400);
        }
    }
}
