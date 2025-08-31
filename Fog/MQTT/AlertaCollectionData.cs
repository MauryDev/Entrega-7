

namespace Fog.MQTT;

internal class AlertaCollectionData
{
    private const int MaxItemsPerSensor = 100;
    private readonly Dictionary<string, Queue<Entrega7.Shared.AlertaData>> _alertaData;

    public AlertaCollectionData()
    {
        _alertaData = new();
    }

    public void Add(string name, Entrega7.Shared.AlertaData data)
    {
        if (!_alertaData.TryGetValue(name, out var queue))
        {
            queue = new Queue<Entrega7.Shared.AlertaData>();
            _alertaData[name] = queue;
        }

        if (queue.Count >= MaxItemsPerSensor)
        {
            queue.Dequeue(); // Remove o mais antigo
        }

        queue.Enqueue(data); // Adiciona o novo
    }

    public IReadOnlyCollection<Entrega7.Shared.AlertaData>? Get(string name)
    {
        return _alertaData.TryGetValue(name, out var queue) ? queue.ToList() : null;
    }
}
