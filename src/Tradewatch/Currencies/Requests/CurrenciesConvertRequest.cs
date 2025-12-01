using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record CurrenciesConvertRequest
{
    /// <summary>
    /// The symbol you want to convert from.
    /// </summary>
    [JsonIgnore]
    public required string From { get; set; }

    /// <summary>
    /// The symbol you want to convert to.
    /// </summary>
    [JsonIgnore]
    public required string To { get; set; }

    /// <summary>
    /// The amount to be converted.
    /// </summary>
    [JsonIgnore]
    public double? Amount { get; set; }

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
