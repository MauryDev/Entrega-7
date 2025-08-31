using System.Text.Json;

namespace Edges.Atuador;

public static class AtuadoresFile
{
    public record AtuadorInfo(string Name,string AtuadorType);
   

    internal static IEnumerable<IAtuador?>? GetAtuadores()
    {
        var fileTxt = File.ReadAllText("Atuador/atuadores.json");
        var objJson = JsonSerializer.Deserialize<AtuadorInfo[]>(fileTxt);


        return objJson?.Select<AtuadorInfo, IAtuador?>((atuadorInfo) => {
            var name = atuadorInfo.Name;
            return atuadorInfo.AtuadorType switch
            {
                "Alarme" => new Alarme(name),
                "Refrigerador" => new Refrigerador(name),
                "Aquecedor" => new Aquecedor(name),
                _ => null,
            };
        });
    }
}