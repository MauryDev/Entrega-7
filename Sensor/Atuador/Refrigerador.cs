

using System.Text.Json;

namespace Edges.Atuador;

internal class Refrigerador : AtuadorBase, IAtuador
{
    public Refrigerador(string name) : base(name) {}
    public string AtuadorType => "Refrigerador";
    private bool _value = false;
    object IAtuador.Value
    {
        get => _value;
        set
        {
            if (value is bool b)
            {
                _value = b;
            }
            else if (value is JsonElement je &&
                (je.ValueKind == JsonValueKind.True || je.ValueKind == JsonValueKind.False))
            {
                
                _value = je.GetBoolean();
            }
            
            
        }
    }
    public bool Value
    {
        get => _value;
        set
        {
            _value = value;
        }
    }

}
