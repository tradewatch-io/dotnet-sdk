using System.Text.Json;
using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record HistoricalOhlcCandle : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("time")]
    public required int Time { get; set; }

    [JsonPropertyName("open_ask")]
    public required double OpenAsk { get; set; }

    [JsonPropertyName("high_ask")]
    public required double HighAsk { get; set; }

    [JsonPropertyName("low_ask")]
    public required double LowAsk { get; set; }

    [JsonPropertyName("close_ask")]
    public required double CloseAsk { get; set; }

    [JsonPropertyName("open_bid")]
    public required double OpenBid { get; set; }

    [JsonPropertyName("high_bid")]
    public required double HighBid { get; set; }

    [JsonPropertyName("low_bid")]
    public required double LowBid { get; set; }

    [JsonPropertyName("close_bid")]
    public required double CloseBid { get; set; }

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
