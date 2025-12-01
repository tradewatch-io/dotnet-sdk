using System.Text.Json;
using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[Serializable]
public record MarketResponse : IJsonOnDeserialized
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
    /// Full name of the exchange
    /// </summary>
    [JsonPropertyName("exchange")]
    public required string Exchange { get; set; }

    /// <summary>
    /// Exchange acronym
    /// </summary>
    [JsonPropertyName("acronym")]
    public string? Acronym { get; set; }

    /// <summary>
    /// Legal Entity Identifier
    /// </summary>
    [JsonPropertyName("lei")]
    public required string Lei { get; set; }

    /// <summary>
    /// Exchange website URL
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <summary>
    /// City where the exchange is located
    /// </summary>
    [JsonPropertyName("city")]
    public required string City { get; set; }

    /// <summary>
    /// Country where the exchange is located
    /// </summary>
    [JsonPropertyName("country")]
    public required string Country { get; set; }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code
    /// </summary>
    [JsonPropertyName("country_code")]
    public required string CountryCode { get; set; }

    /// <summary>
    /// Country flag emoji
    /// </summary>
    [JsonPropertyName("flag")]
    public required string Flag { get; set; }

    /// <summary>
    /// Name of the primary currency used
    /// </summary>
    [JsonPropertyName("currency_name")]
    public required string CurrencyName { get; set; }

    /// <summary>
    /// ISO 4217 currency code
    /// </summary>
    [JsonPropertyName("currency_code")]
    public required string CurrencyCode { get; set; }

    /// <summary>
    /// Symbol of the currency
    /// </summary>
    [JsonPropertyName("currency_symbol")]
    public required string CurrencySymbol { get; set; }

    /// <summary>
    /// Geographical region
    /// </summary>
    [JsonPropertyName("region")]
    public required string Region { get; set; }

    /// <summary>
    /// Timezone identifier (IANA database)
    /// </summary>
    [JsonPropertyName("timezone")]
    public required string Timezone { get; set; }

    /// <summary>
    /// Timezone abbreviation
    /// </summary>
    [JsonPropertyName("timezone_abbr")]
    public required string TimezoneAbbr { get; set; }

    /// <summary>
    /// UTC offset in hours
    /// </summary>
    [JsonPropertyName("utc_offset")]
    public required string UtcOffset { get; set; }

    /// <summary>
    /// Whether Daylight Saving Time is currently observed
    /// </summary>
    [JsonPropertyName("dst")]
    public required bool Dst { get; set; }

    /// <summary>
    /// Date of the previous DST transition
    /// </summary>
    [JsonPropertyName("previous_dst_transition")]
    public DateOnly? PreviousDstTransition { get; set; }

    /// <summary>
    /// Date of the next DST transition
    /// </summary>
    [JsonPropertyName("next_dst_transition")]
    public DateOnly? NextDstTransition { get; set; }

    /// <summary>
    /// List of working days
    /// </summary>
    [JsonPropertyName("working_days")]
    public IEnumerable<Weekday> WorkingDays { get; set; } = new List<Weekday>();

    /// <summary>
    /// Regular trading session opening time
    /// </summary>
    [JsonPropertyName("open_time")]
    public required string OpenTime { get; set; }

    /// <summary>
    /// Regular trading session closing time
    /// </summary>
    [JsonPropertyName("close_time")]
    public required string CloseTime { get; set; }

    /// <summary>
    /// Trading session closing time on early close days
    /// </summary>
    [JsonPropertyName("early_close_time")]
    public string? EarlyCloseTime { get; set; }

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
