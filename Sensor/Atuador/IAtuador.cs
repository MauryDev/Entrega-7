
using System.Text.Json;

namespace Edges.Atuador;

internal interface IAtuador
{
    string Name { get; }
    object Value { get; set; }
    string AtuadorType { get; }
}
