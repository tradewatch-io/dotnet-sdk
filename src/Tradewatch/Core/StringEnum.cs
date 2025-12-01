using global::System.Text.Json.Serialization;

namespace Tradewatch.Core;

public interface IStringEnum : IEquatable<string>
{
    public string Value { get; }
}
