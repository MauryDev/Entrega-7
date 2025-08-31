using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fog.CoAP
{
    internal class CoAPConfig
    {
        public string IV { get; set; }
        public string Key { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
    }
}
