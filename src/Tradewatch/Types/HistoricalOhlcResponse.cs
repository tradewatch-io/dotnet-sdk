using System.Text.Json;
using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record HistoricalOhlcResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("symbol")]
    public required string Symbol { get; set; }

    [JsonPropertyName("resolution")]
    public required string Resolution { get; set; }

    [JsonPropertyName("items")]
    public IEnumerable<HistoricalOhlcCandle> Items { get; set; } = new List<HistoricalOhlcCandle>();

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
