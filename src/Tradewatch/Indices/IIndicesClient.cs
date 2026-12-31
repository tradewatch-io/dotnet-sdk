namespace Tradewatch;

public partial interface IIndicesClient
{
    /// <summary>
    /// Get the last quote tick for the provided symbols.
    /// </summary>
    WithRawResponseTask<LastQuotes> GetQuotesAsync(
        IndicesGetQuotesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the last quote tick for the provided symbol.
    /// </summary>
    WithRawResponseTask<LastQuote> GetQuoteAsync(
        IndicesGetQuoteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get list of available symbols
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedSymbolsOutFull> GetSymbolsAsync(
        IndicesGetSymbolsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get recent indices insights.
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedNewsOut> GetInsightsAsync(
        IndicesGetInsightsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get historical OHLC candles for a symbol in a selected resolution and time range.
    /// </summary>
    WithRawResponseTask<HistoricalOhlcResponse> GetHistoricalOhlcAsync(
        IndicesGetHistoricalOhlcRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get raw historical ticks for a symbol in a selected time range using cursor pagination.
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedHistoricalRawTick> GetHistoricalTicksAsync(
        IndicesGetHistoricalTicksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
