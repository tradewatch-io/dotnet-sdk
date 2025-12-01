using System.Text.Json;
using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record CryptoConversion : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("info")]
    public required ConversionInfo Info { get; set; }

    [JsonPropertyName("query")]
    public required CryptoConversionQuery Query { get; set; }

    [JsonPropertyName("result")]
    public required double Result { get; set; }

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
