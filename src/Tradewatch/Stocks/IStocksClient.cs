namespace Tradewatch;

public partial interface IStocksClient
{
    /// <summary>
    /// Get the last quote tick for the provided symbols.
    /// </summary>
    WithRawResponseTask<LastQuotes> GetQuotesAsync(
        StocksGetQuotesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the last quote tick for the provided symbol.
    /// </summary>
    WithRawResponseTask<LastQuote> GetQuoteAsync(
        StocksGetQuoteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get list of available symbols
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedSymbolsOutFullStocks> GetSymbolsAsync(
        StocksGetSymbolsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get recent stocks insights.
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedNewsOut> GetInsightsAsync(
        StocksGetInsightsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get list of available countries
    /// </summary>
    WithRawResponseTask<CountriesList> StockGetCountriesAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get details about the markets available in this API.
    /// </summary>
    WithRawResponseTask<IEnumerable<MarketResponse>> GetMarketsAsync(
        StocksGetMarketsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the current status (open or closed) of a market. It takes holidays and half-days into account but does not factor in circuit breakers or halts.
    /// </summary>
    WithRawResponseTask<IEnumerable<MarketStatusResponse>> GetMarketStatusAsync(
        StocksGetMarketStatusRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get trading hours. It takes half-days into account.
    /// </summary>
    WithRawResponseTask<IEnumerable<TradingHoursResponse>> GetTradingHoursAsync(
        StocksGetTradingHoursRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get market holidays. It takes half-days into account.
    /// </summary>
    WithRawResponseTask<IEnumerable<MarketHolidayResponse>> GetMarketHolidaysAsync(
        StocksGetMarketHolidaysRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<StockDataFlatResponse> GetStockDataAsync(
        StocksGetStockDataRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get historical OHLC candles for a symbol in a selected resolution and time range.
    /// </summary>
    WithRawResponseTask<HistoricalOhlcResponse> GetHistoricalOhlcAsync(
        StocksGetHistoricalOhlcRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get raw historical ticks for a symbol in a selected time range using cursor pagination.
    /// </summary>
    WithRawResponseTask<CursorPageTCustomizedHistoricalRawTick> GetHistoricalTicksAsync(
        StocksGetHistoricalTicksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
