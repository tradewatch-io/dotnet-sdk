using System.Text.Json;
using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record LastQuote : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Symbol name
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; set; }

    /// <summary>
    /// The ask price.
    /// </summary>
    [JsonPropertyName("ask")]
    public required double Ask { get; set; }

    /// <summary>
    /// The bid price.
    /// </summary>
    [JsonPropertyName("bid")]
    public required double Bid { get; set; }

    /// <summary>
    /// The mid price.
    /// </summary>
    [JsonPropertyName("mid")]
    public required double Mid { get; set; }

    [JsonPropertyName("timestamp")]
    public required int Timestamp { get; set; }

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
