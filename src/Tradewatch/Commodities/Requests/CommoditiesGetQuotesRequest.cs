using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record CommoditiesGetQuotesRequest
{
    /// <summary>
    /// Comma separated list of symbols.
    /// </summary>
    [JsonIgnore]
    public required string Symbols { get; set; }

    /// <summary>
    /// The decimal precision of the result.
    /// </summary>
    [JsonIgnore]
    public int? Precision { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
