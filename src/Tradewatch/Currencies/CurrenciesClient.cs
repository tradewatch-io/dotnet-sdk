using System.Text.Json;
using Tradewatch.Core;

namespace Tradewatch;

public partial class CurrenciesClient : ICurrenciesClient
{
    private RawClient _client;

    internal CurrenciesClient(RawClient client)
    {
        _client = client;
    }

    private async Task<WithRawResponse<Conversion>> ConvertAsyncCore(
        CurrenciesConvertRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new Tradewatch.Core.QueryStringBuilder.Builder(capacity: 2)
            .Add("amount", request.Amount)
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
                    Path = string.Format(
                        "currencies/convert/{0}/{1}",
                        ValueConvert.ToPathParameterString(request.From),
                        ValueConvert.ToPathParameterString(request.To)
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
                var responseData = JsonUtils.Deserialize<Conversion>(responseBody)!;
                return new WithRawResponse<Conversion>()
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

    private async Task<WithRawResponse<LastQuotes>> GetQuotesAsyncCore(
        CurrenciesGetQuotesRequest request,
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
                    Path = "currencies/quotes",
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
        CurrenciesGetQuoteRequest request,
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
                    Path = "currencies/quote",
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
        CurrenciesGetSymbolsRequest request,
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
                    Path = "currencies/symbols",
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
        CurrenciesGetInsightsRequest request,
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
                    Path = "currencies/insights",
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

    /// <summary>
    /// Convert one symbol to another
    /// </summary>
    /// <example><code>
    /// await client.Currencies.ConvertAsync(
    ///     new CurrenciesConvertRequest
    ///     {
    ///         From = "EUR",
    ///         To = "USD",
    ///         Amount = 1000,
    ///         Precision = 2,
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<Conversion> ConvertAsync(
        CurrenciesConvertRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<Conversion>(
            ConvertAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Get the last quote tick for the provided symbols.
    /// </summary>
    /// <example><code>
    /// await client.Currencies.GetQuotesAsync(new CurrenciesGetQuotesRequest { Symbols = "symbols" });
    /// </code></example>
    public WithRawResponseTask<LastQuotes> GetQuotesAsync(
        CurrenciesGetQuotesRequest request,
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
    /// await client.Currencies.GetQuoteAsync(
    ///     new CurrenciesGetQuoteRequest { Symbol = "EUR-USD", Precision = 4 }
    /// );
    /// </code></example>
    public WithRawResponseTask<LastQuote> GetQuoteAsync(
        CurrenciesGetQuoteRequest request,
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
    /// await client.Currencies.GetSymbolsAsync(new CurrenciesGetSymbolsRequest());
    /// </code></example>
    public WithRawResponseTask<CursorPageTCustomizedSymbolsOutFull> GetSymbolsAsync(
        CurrenciesGetSymbolsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<CursorPageTCustomizedSymbolsOutFull>(
            GetSymbolsAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Get recent currencies insights.
    /// </summary>
    /// <example><code>
    /// await client.Currencies.GetInsightsAsync(new CurrenciesGetInsightsRequest());
    /// </code></example>
    public WithRawResponseTask<CursorPageTCustomizedNewsOut> GetInsightsAsync(
        CurrenciesGetInsightsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<CursorPageTCustomizedNewsOut>(
            GetInsightsAsyncCore(request, options, cancellationToken)
        );
    }
}
