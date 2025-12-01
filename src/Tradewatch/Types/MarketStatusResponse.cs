using System.Text.Json;
using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record MarketStatusResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("mic")]
    public required string Mic { get; set; }

    [JsonPropertyName("day_of_week")]
    public required string DayOfWeek { get; set; }

    [JsonPropertyName("is_weekend")]
    public required bool IsWeekend { get; set; }

    [JsonPropertyName("is_business_day")]
    public required bool IsBusinessDay { get; set; }

    [JsonPropertyName("status")]
    public required Status Status { get; set; }

    [JsonPropertyName("is_early_close")]
    public bool? IsEarlyClose { get; set; }

    [JsonPropertyName("local_time")]
    public required DateTime LocalTime { get; set; }

    [JsonPropertyName("open_time")]
    public DateTime? OpenTime { get; set; }

    [JsonPropertyName("close_time")]
    public DateTime? CloseTime { get; set; }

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
