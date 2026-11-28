using System.Text.Json;
using System.Text.Json.Serialization;
using DetNyeLand.Campaign;

namespace DetNyeLand.Core;

/// <summary>Gemmer og indlæser kampagnens tilstand som JSON-tekst (en gemmefil).</summary>
public static class SaveGame
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public static string ToJson(CampaignState state) => JsonSerializer.Serialize(state, Options);

    public static CampaignState FromJson(string json)
        => JsonSerializer.Deserialize<CampaignState>(json, Options)
           ?? throw new JsonException("Gemmefilen er tom.");
}
