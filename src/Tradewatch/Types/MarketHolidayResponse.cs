using System.Text.Json;
using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record MarketHolidayResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Full name of the exchange
    /// </summary>
    [JsonPropertyName("exchange")]
    public required string Exchange { get; set; }

    /// <summary>
    /// Country flag emoji
    /// </summary>
    [JsonPropertyName("flag")]
    public required string Flag { get; set; }

    /// <summary>
    /// Market Identifier Code (ISO 10383)
    /// </summary>
    [JsonPropertyName("mic")]
    public required string Mic { get; set; }

    /// <summary>
    /// Date of the holiday (YYYY-MM-DD)
    /// </summary>
    [JsonPropertyName("date")]
    public required string Date { get; set; }

    /// <summary>
    /// Day of the week
    /// </summary>
    [JsonPropertyName("day_of_week")]
    public required string DayOfWeek { get; set; }

    /// <summary>
    /// Whether the holiday falls on a weekend
    /// </summary>
    [JsonPropertyName("is_weekend")]
    public required bool IsWeekend { get; set; }

    /// <summary>
    /// Whether the day is a business day
    /// </summary>
    [JsonPropertyName("is_business_day")]
    public required bool IsBusinessDay { get; set; }

    /// <summary>
    /// Name of the holiday
    /// </summary>
    [JsonPropertyName("holiday_name")]
    public string? HolidayName { get; set; }

    /// <summary>
    /// Whether the market closes early on this day
    /// </summary>
    [JsonPropertyName("is_early_close")]
    public bool? IsEarlyClose { get; set; }

    /// <summary>
    /// Opening time for the day
    /// </summary>
    [JsonPropertyName("open_time")]
    public DateTime? OpenTime { get; set; }

    /// <summary>
    /// Closing time for the day
    /// </summary>
    [JsonPropertyName("close_time")]
    public DateTime? CloseTime { get; set; }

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
