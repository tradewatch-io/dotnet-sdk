namespace Tradewatch;

public partial interface ICommoditiesClient
{
    /// <summary>
    /// Get the last quote tick for the provided symbols.
    /// </summary>
    WithRawResponseTask<LastQuotes> GetQuotesAsync(
        CommoditiesGetQuotesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the last quote tick for the provided symbol.
    /// </summary>
    WithRawResponseTask<LastQuote> GetQuoteAsync(
        CommoditiesGetQuoteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get list of available symbols
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedSymbolsOutFull> GetSymbolsAsync(
        CommoditiesGetSymbolsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get recent commodities insights.
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedNewsOut> GetInsightsAsync(
        CommoditiesGetInsightsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get list of available commodity types
    /// </summary>
    WithRawResponseTask<CommodityTypesList> GetTypesAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get historical OHLC candles for a symbol in a selected resolution and time range.
    /// </summary>
    WithRawResponseTask<HistoricalOhlcResponse> GetHistoricalOhlcAsync(
        CommoditiesGetHistoricalOhlcRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get raw historical ticks for a symbol in a selected time range using cursor pagination.
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedHistoricalRawTick> GetHistoricalTicksAsync(
        CommoditiesGetHistoricalTicksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
