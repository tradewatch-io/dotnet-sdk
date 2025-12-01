using System.Text.Json;
using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

/// <summary>
/// A cryptocurrency exchange
/// </summary>
[Serializable]
public record CryptoExchangeItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Exchange identifier (e.g. binance, coinbase-pro).
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Exchange name (e.g. Binance, Coinbase Pro).
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The year the exchange was established
    /// </summary>
    [JsonPropertyName("year_established")]
    public int? YearEstablished { get; set; }

    /// <summary>
    /// The country where the exchange is based.
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    /// <summary>
    /// The exchange's official website URL.
    /// </summary>
    [JsonPropertyName("website")]
    public required string Website { get; set; }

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
