using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[JsonConverter(typeof(StringEnumSerializer<HistoricalDataResolution>))]
[Serializable]
public readonly record struct HistoricalDataResolution : IStringEnum
{
    public static readonly HistoricalDataResolution Value5 = new(Values.Value5);

    public static readonly HistoricalDataResolution Value10 = new(Values.Value10);

    public static readonly HistoricalDataResolution Value30 = new(Values.Value30);

    public static readonly HistoricalDataResolution Value60 = new(Values.Value60);

    public static readonly HistoricalDataResolution Value600 = new(Values.Value600);

    public static readonly HistoricalDataResolution Value1800 = new(Values.Value1800);

    public static readonly HistoricalDataResolution Value3600 = new(Values.Value3600);

    public static readonly HistoricalDataResolution Value14400 = new(Values.Value14400);

    public static readonly HistoricalDataResolution Value43200 = new(Values.Value43200);

    public static readonly HistoricalDataResolution Value86400 = new(Values.Value86400);

    public HistoricalDataResolution(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static HistoricalDataResolution FromCustom(string value)
    {
        return new HistoricalDataResolution(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(HistoricalDataResolution value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(HistoricalDataResolution value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(HistoricalDataResolution value) => value.Value;

    public static explicit operator HistoricalDataResolution(string value) => new(value);

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Value5 = "5";

        public const string Value10 = "10";

        public const string Value30 = "30";

        public const string Value60 = "60";

        public const string Value600 = "600";

        public const string Value1800 = "1800";

        public const string Value3600 = "3600";

        public const string Value14400 = "14400";

        public const string Value43200 = "43200";

        public const string Value86400 = "86400";
    }
}
