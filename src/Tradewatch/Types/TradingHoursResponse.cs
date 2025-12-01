using System.Text.Json;
using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record TradingHoursResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Market Identifier Code (ISO 10383)
    /// </summary>
    [JsonPropertyName("mic")]
    public required string Mic { get; set; }

    /// <summary>
    /// Date of the trading session (YYYY-MM-DD)
    /// </summary>
    [JsonPropertyName("date")]
    public required string Date { get; set; }

    /// <summary>
    /// Day of the week
    /// </summary>
    [JsonPropertyName("day_of_week")]
    public required string DayOfWeek { get; set; }

    /// <summary>
    /// Whether the market closes early on this day
    /// </summary>
    [JsonPropertyName("is_early_close")]
    public required bool IsEarlyClose { get; set; }

    /// <summary>
    /// Opening time for the day
    /// </summary>
    [JsonPropertyName("open_time")]
    public required DateTime OpenTime { get; set; }

    /// <summary>
    /// Closing time for the day
    /// </summary>
    [JsonPropertyName("close_time")]
    public required DateTime CloseTime { get; set; }

    /// <summary>
    /// Name of the holiday if applicable
    /// </summary>
    [JsonPropertyName("holiday_name")]
    public string? HolidayName { get; set; }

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
