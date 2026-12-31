using System.Text.Json;
using Tradewatch.Core;

namespace Tradewatch;

public partial class CommoditiesClient : ICommoditiesClient
{
    private RawClient _client;

    internal CommoditiesClient(RawClient client)
    {
        _client = client;
    }

    private async Task<WithRawResponse<LastQuotes>> GetQuotesAsyncCore(
        CommoditiesGetQuotesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new Tradewatch.Core.QueryStringBuilder.Builder(capacity: 2)
            .Add("symbols", request.Symbols)
            .Add("precision", request.Precision)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new Tradewatch.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.BaseUrl,
                    Method = HttpMethod.Get,
                    Path = "commodities/quotes",
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                var responseData = JsonUtils.Deserialize<LastQuotes>(responseBody)!;
                return new WithRawResponse<LastQuotes>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new TradewatchApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                switch (response.StatusCode)
                {
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new TradewatchApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    private async Task<WithRawResponse<LastQuote>> GetQuoteAsyncCore(
        CommoditiesGetQuoteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new Tradewatch.Core.QueryStringBuilder.Builder(capacity: 2)
            .Add("symbol", request.Symbol)
            .Add("precision", request.Precision)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new Tradewatch.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.BaseUrl,
                    Method = HttpMethod.Get,
                    Path = "commodities/quote",
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                var responseData = JsonUtils.Deserialize<LastQuote>(responseBody)!;
                return new WithRawResponse<LastQuote>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new TradewatchApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                switch (response.StatusCode)
                {
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new TradewatchApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    private async Task<WithRawResponse<CursorPageTCustomizedSymbolsOutFull>> GetSymbolsAsyncCore(
        CommoditiesGetSymbolsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new Tradewatch.Core.QueryStringBuilder.Builder(capacity: 5)
            .Add("size", request.Size)
            .Add("mode", request.Mode)
            .Add("type", request.Type)
            .Add("country", request.Country)
            .Add("cursor", request.Cursor)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new Tradewatch.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.BaseUrl,
                    Method = HttpMethod.Get,
                    Path = "commodities/symbols",
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                var responseData = JsonUtils.Deserialize<CursorPageTCustomizedSymbolsOutFull>(
                    responseBody
                )!;
                return new WithRawResponse<CursorPageTCustomizedSymbolsOutFull>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new TradewatchApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                switch (response.StatusCode)
                {
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new TradewatchApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    private async Task<WithRawResponse<CursorPageTCustomizedNewsOut>> GetInsightsAsyncCore(
        CommoditiesGetInsightsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new Tradewatch.Core.QueryStringBuilder.Builder(capacity: 2)
            .Add("cursor", request.Cursor)
            .Add("size", request.Size)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new Tradewatch.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.BaseUrl,
                    Method = HttpMethod.Get,
                    Path = "commodities/insights",
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                var responseData = JsonUtils.Deserialize<CursorPageTCustomizedNewsOut>(
                    responseBody
                )!;
                return new WithRawResponse<CursorPageTCustomizedNewsOut>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new TradewatchApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                switch (response.StatusCode)
                {
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new TradewatchApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    private async Task<WithRawResponse<CommodityTypesList>> GetTypesAsyncCore(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new Tradewatch.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.BaseUrl,
                    Method = HttpMethod.Get,
                    Path = "commodities/types",
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                var responseData = JsonUtils.Deserialize<CommodityTypesList>(responseBody)!;
                return new WithRawResponse<CommodityTypesList>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new TradewatchApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            throw new TradewatchApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    private async Task<WithRawResponse<HistoricalOhlcResponse>> GetHistoricalOhlcAsyncCore(
        CommoditiesGetHistoricalOhlcRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new Tradewatch.Core.QueryStringBuilder.Builder(capacity: 3)
            .Add("resolution", request.Resolution)
            .Add("start", request.Start)
            .Add("end", request.End)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new Tradewatch.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.BaseUrl,
                    Method = HttpMethod.Get,
                    Path = string.Format(
                        "commodities/{0}/ohlc",
                        ValueConvert.ToPathParameterString(request.Symbol)
                    ),
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                var responseData = JsonUtils.Deserialize<HistoricalOhlcResponse>(responseBody)!;
                return new WithRawResponse<HistoricalOhlcResponse>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new TradewatchApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                switch (response.StatusCode)
                {
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new TradewatchApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    private async Task<
        WithRawResponse<CursorPageTCustomizedHistoricalRawTick>
    > GetHistoricalTicksAsyncCore(
        CommoditiesGetHistoricalTicksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new Tradewatch.Core.QueryStringBuilder.Builder(capacity: 4)
            .Add("start", request.Start)
            .Add("end", request.End)
            .Add("cursor", request.Cursor)
            .Add("limit", request.Limit)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new Tradewatch.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.BaseUrl,
                    Method = HttpMethod.Get,
                    Path = string.Format(
                        "commodities/{0}/ticks",
                        ValueConvert.ToPathParameterString(request.Symbol)
                    ),
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                var responseData = JsonUtils.Deserialize<CursorPageTCustomizedHistoricalRawTick>(
                    responseBody
                )!;
                return new WithRawResponse<CursorPageTCustomizedHistoricalRawTick>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new TradewatchApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response.Raw.Content.ReadAsStringAsync();
            try
            {
                switch (response.StatusCode)
                {
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new TradewatchApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    /// <summary>
    /// Get the last quote tick for the provided symbols.
    /// </summary>
    /// <example><code>
    /// await client.Commodities.GetQuotesAsync(
    ///     new CommoditiesGetQuotesRequest { Symbols = "GOLD,BRENT", Precision = 2 }
    /// );
    /// </code></example>
    public WithRawResponseTask<LastQuotes> GetQuotesAsync(
        CommoditiesGetQuotesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<LastQuotes>(
            GetQuotesAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Get the last quote tick for the provided symbol.
    /// </summary>
    /// <example><code>
    /// await client.Commodities.GetQuoteAsync(
    ///     new CommoditiesGetQuoteRequest { Symbol = "GOLD", Precision = 2 }
    /// );
    /// </code></example>
    public WithRawResponseTask<LastQuote> GetQuoteAsync(
        CommoditiesGetQuoteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<LastQuote>(
            GetQuoteAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Get list of available symbols
    /// </summary>
    /// <example><code>
    /// await client.Commodities.GetSymbolsAsync(new CommoditiesGetSymbolsRequest());
    /// </code></example>
    public WithRawResponseTask<CursorPageTCustomizedSymbolsOutFull> GetSymbolsAsync(
        CommoditiesGetSymbolsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<CursorPageTCustomizedSymbolsOutFull>(
            GetSymbolsAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Get recent commodities insights.
    /// </summary>
    /// <example><code>
    /// await client.Commodities.GetInsightsAsync(new CommoditiesGetInsightsRequest());
    /// </code></example>
    public WithRawResponseTask<CursorPageTCustomizedNewsOut> GetInsightsAsync(
        CommoditiesGetInsightsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<CursorPageTCustomizedNewsOut>(
            GetInsightsAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Get list of available commodity types
    /// </summary>
    /// <example><code>
    /// await client.Commodities.GetTypesAsync();
    /// </code></example>
    public WithRawResponseTask<CommodityTypesList> GetTypesAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<CommodityTypesList>(
            GetTypesAsyncCore(options, cancellationToken)
        );
    }

    /// <summary>
    /// Get historical OHLC candles for a symbol in a selected resolution and time range.
    /// </summary>
    /// <example><code>
    /// await client.Commodities.GetHistoricalOhlcAsync(
    ///     new CommoditiesGetHistoricalOhlcRequest
    ///     {
    ///         Symbol = "GOLD",
    ///         Resolution = HistoricalDataResolution.Value86400,
    ///         Start = 1797206400,
    ///         End = 1797552000,
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<HistoricalOhlcResponse> GetHistoricalOhlcAsync(
        CommoditiesGetHistoricalOhlcRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<HistoricalOhlcResponse>(
            GetHistoricalOhlcAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Get raw historical ticks for a symbol in a selected time range using cursor pagination.
    /// </summary>
    /// <example><code>
    /// await client.Commodities.GetHistoricalTicksAsync(
    ///     new CommoditiesGetHistoricalTicksRequest
    ///     {
    ///         Symbol = "GOLD",
    ///         Start = 1797345000,
    ///         End = 1797345060,
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<CursorPageTCustomizedHistoricalRawTick> GetHistoricalTicksAsync(
        CommoditiesGetHistoricalTicksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<CursorPageTCustomizedHistoricalRawTick>(
            GetHistoricalTicksAsyncCore(request, options, cancellationToken)
        );
    }
}
