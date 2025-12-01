namespace Tradewatch;

public partial interface IAccountClient
{
    /// <summary>
    /// Get the usage statistics of your API account
    /// </summary>
    WithRawResponseTask<Dictionary<string, object?>> GetUsageAsync(
        AccountGetUsageRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
