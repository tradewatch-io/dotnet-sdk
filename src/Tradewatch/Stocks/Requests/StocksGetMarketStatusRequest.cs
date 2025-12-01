using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record StocksGetMarketStatusRequest
{
    /// <summary>
    /// Optional list of comma separated MIC codes for which market to show data for. All market will be included if MIC code is not specified.
    /// </summary>
    [JsonIgnore]
    public string? Mic { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
