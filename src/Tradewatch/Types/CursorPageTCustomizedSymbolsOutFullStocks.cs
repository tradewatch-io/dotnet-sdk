using System.Text.Json;
using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record CursorPageTCustomizedSymbolsOutFullStocks : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("items")]
    public IEnumerable<SymbolsOutFullStocks> Items { get; set; } = new List<SymbolsOutFullStocks>();

    /// <summary>
    /// Total items
    /// </summary>
    [JsonPropertyName("total")]
    public int? Total { get; set; }

    /// <summary>
    /// Cursor to refetch the current page
    /// </summary>
    [JsonPropertyName("current_page")]
    public string? CurrentPage { get; set; }

    /// <summary>
    /// Cursor to refetch the current page starting from the last item
    /// </summary>
    [JsonPropertyName("current_page_backwards")]
    public string? CurrentPageBackwards { get; set; }

    /// <summary>
    /// Cursor for the previous page
    /// </summary>
    [JsonPropertyName("previous_page")]
    public string? PreviousPage { get; set; }

    /// <summary>
    /// Cursor for the next page
    /// </summary>
    [JsonPropertyName("next_page")]
    public string? NextPage { get; set; }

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
