using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record CommoditiesGetHistoricalOhlcRequest
{
    [JsonIgnore]
    public required string Symbol { get; set; }

    /// <summary>
    /// Resolution in seconds.
    /// </summary>
    [JsonIgnore]
    public required HistoricalDataResolution Resolution { get; set; }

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

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
