using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record CommoditiesGetHistoricalTicksRequest
{
    [JsonIgnore]
    public required string Symbol { get; set; }

    /// <summary>
    /// Unix timestamp (inclusive).
    /// </summary>
    [JsonIgnore]
    public required int Start { get; set; }

    /// <summary>
    /// Unix timestamp (exclusive).
    /// </summary>
    [JsonIgnore]
    public required int End { get; set; }

    /// <summary>
    /// Cursor for the next page
    /// </summary>
    [JsonIgnore]
    public string? Cursor { get; set; }

    /// <summary>
    /// The number of ticks per page.
    /// </summary>
    [JsonIgnore]
    public int? Limit { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
