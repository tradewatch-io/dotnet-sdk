using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record CommoditiesGetQuoteRequest
{
    /// <summary>
    /// The symbol to get the quote for.
    /// </summary>
    [JsonIgnore]
    public required string Symbol { get; set; }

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
