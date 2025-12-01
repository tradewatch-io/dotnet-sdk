using System.Text.Json;
using Tradewatch.Core;

namespace Tradewatch;

public partial class IndicesClient : IIndicesClient
{
    private RawClient _client;

    internal IndicesClient(RawClient client)
    {
        _client = client;
    }

    private async Task<WithRawResponse<LastQuotes>> GetQuotesAsyncCore(
        IndicesGetQuotesRequest request,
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
                    Path = "indices/quotes",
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
        IndicesGetQuoteRequest request,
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
                    Path = "indices/quote",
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
        IndicesGetSymbolsRequest request,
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
                    Path = "indices/symbols",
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
        IndicesGetInsightsRequest request,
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
                    Path = "indices/insights",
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
    /// Get the last quote tick for the provided symbols.
    /// </summary>
    /// <example><code>
    /// await client.Indices.GetQuotesAsync(new IndicesGetQuotesRequest { Symbols = "symbols" });
    /// </code></example>
    public WithRawResponseTask<LastQuotes> GetQuotesAsync(
        IndicesGetQuotesRequest request,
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
    /// await client.Indices.GetQuoteAsync(new IndicesGetQuoteRequest { Symbol = "DJI", Precision = 2 });
    /// </code></example>
    public WithRawResponseTask<LastQuote> GetQuoteAsync(
        IndicesGetQuoteRequest request,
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
    /// await client.Indices.GetSymbolsAsync(new IndicesGetSymbolsRequest());
    /// </code></example>
    public WithRawResponseTask<CursorPageTCustomizedSymbolsOutFull> GetSymbolsAsync(
        IndicesGetSymbolsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<CursorPageTCustomizedSymbolsOutFull>(
            GetSymbolsAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Get recent indices insights.
    /// </summary>
    /// <example><code>
    /// await client.Indices.GetInsightsAsync(new IndicesGetInsightsRequest());
    /// </code></example>
    public WithRawResponseTask<CursorPageTCustomizedNewsOut> GetInsightsAsync(
        IndicesGetInsightsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<CursorPageTCustomizedNewsOut>(
            GetInsightsAsyncCore(request, options, cancellationToken)
        );
    }
}
