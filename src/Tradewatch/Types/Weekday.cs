using System.Text.Json.Serialization;
using Tradewatch.Core;

namespace Tradewatch;

[JsonConverter(typeof(StringEnumSerializer<Weekday>))]
[Serializable]
public readonly record struct Weekday : IStringEnum
{
    public static readonly Weekday Monday = new(Values.Monday);

    public static readonly Weekday Tuesday = new(Values.Tuesday);

    public static readonly Weekday Wednesday = new(Values.Wednesday);

    public static readonly Weekday Thursday = new(Values.Thursday);

    public static readonly Weekday Friday = new(Values.Friday);

    public static readonly Weekday Saturday = new(Values.Saturday);

    public static readonly Weekday Sunday = new(Values.Sunday);

    public Weekday(string value)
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
    public static Weekday FromCustom(string value)
    {
        return new Weekday(value);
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

    public static bool operator ==(Weekday value1, string value2) => value1.Value.Equals(value2);

    public static bool operator !=(Weekday value1, string value2) => !value1.Value.Equals(value2);

    public static explicit operator string(Weekday value) => value.Value;

    public static explicit operator Weekday(string value) => new(value);

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Monday = "Monday";

        public const string Tuesday = "Tuesday";

        public const string Wednesday = "Wednesday";

        public const string Thursday = "Thursday";

        public const string Friday = "Friday";

        public const string Saturday = "Saturday";

        public const string Sunday = "Sunday";
    }
}
