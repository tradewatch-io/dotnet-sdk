namespace Tradewatch;

public partial interface ICryptoClient
{
    /// <summary>
    /// Convert one symbol to another
    /// </summary>
    WithRawResponseTask<CryptoConversion> ConvertAsync(
        CryptoConvertRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get list of available cryptocurrency exchanges
    /// </summary>
    WithRawResponseTask<CryptoExchangesList> GetExchangesAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the last quote tick for the provided symbols.
    /// </summary>
    WithRawResponseTask<LastQuotes> GetQuotesAsync(
        CryptoGetQuotesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the last quote tick for the provided symbol.
    /// </summary>
    WithRawResponseTask<LastQuote> GetQuoteAsync(
        CryptoGetQuoteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get list of available symbols
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedSymbolsOutFull> GetSymbolsAsync(
        CryptoGetSymbolsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get recent crypto insights.
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedNewsOut> GetInsightsAsync(
        CryptoGetInsightsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
