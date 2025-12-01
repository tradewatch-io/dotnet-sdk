using global::System.Net.Http;

namespace Tradewatch.Core;

internal static class HttpMethodExtensions
{
    public static readonly HttpMethod Patch = new("PATCH");
}
