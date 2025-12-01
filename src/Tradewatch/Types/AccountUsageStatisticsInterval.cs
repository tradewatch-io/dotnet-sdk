using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[JsonConverter(typeof(StringEnumSerializer<AccountUsageStatisticsInterval>))]
[Serializable]
public readonly record struct AccountUsageStatisticsInterval : IStringEnum
{
    public static readonly AccountUsageStatisticsInterval Value1H = new(Values.Value1H);

    public static readonly AccountUsageStatisticsInterval Value1D = new(Values.Value1D);

    public AccountUsageStatisticsInterval(string value)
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
    public static AccountUsageStatisticsInterval FromCustom(string value)
    {
        return new AccountUsageStatisticsInterval(value);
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

    public static bool operator ==(AccountUsageStatisticsInterval value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AccountUsageStatisticsInterval value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AccountUsageStatisticsInterval value) => value.Value;

    public static explicit operator AccountUsageStatisticsInterval(string value) => new(value);

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Value1H = "1h";

        public const string Value1D = "1d";
    }
}
