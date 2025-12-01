using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record StocksGetTradingHoursRequest
{
    /// <summary>
    /// Optional list of comma separated MIC codes for which market to show data for. All market will be included if MIC code is not specified.
    /// </summary>
    [JsonIgnore]
    public string? Mic { get; set; }

    /// <summary>
    /// Show holidays starting at this date.
    /// </summary>
    [JsonIgnore]
    public required DateOnly Start { get; set; }

    /// <summary>
    /// Show holidays until this date.
    /// </summary>
    [JsonIgnore]
    public required DateOnly End { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
