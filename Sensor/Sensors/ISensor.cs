using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edges.Sensors
{
    internal interface ISensor
    {
        string Name { get; }
        object Value { get; }
        string SensorType { get; }
        void Update();
    }
}
