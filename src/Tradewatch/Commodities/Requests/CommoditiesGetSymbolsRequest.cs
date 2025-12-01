using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record CommoditiesGetSymbolsRequest
{
    /// <summary>
    /// The number of items per page.
    /// </summary>
    [JsonIgnore]
    public int? Size { get; set; }

    /// <summary>
    /// The mode of the response.
    /// </summary>
    [JsonIgnore]
    public string? Mode { get; set; }

    /// <summary>
    /// Type of the instrument.
    /// </summary>
    [JsonIgnore]
    public string? Type { get; set; }

    /// <summary>
    /// Country of the instrument.
    /// </summary>
    [JsonIgnore]
    public string? Country { get; set; }

    /// <summary>
    /// Cursor for the next page
    /// </summary>
    [JsonIgnore]
    public string? Cursor { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
