using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record AccountGetUsageRequest
{
    /// <summary>
    /// The number of data points to return (max 168).
    /// </summary>
    [JsonIgnore]
    public int? Limit { get; set; }

    /// <summary>
    /// The time interval for the usage statistics.
    /// </summary>
    [JsonIgnore]
    public AccountUsageStatisticsInterval? Interval { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
