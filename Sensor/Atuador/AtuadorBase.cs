

namespace Edges.Sensors
{
    internal class AtuadorBase
    {
        public string Name { get; set; }
        protected readonly Random _random = new();
        public AtuadorBase(string name)
        {
            this.Name = name;
        }

    }
}
