using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetHistoricalOhlcTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "symbol": "symbol",
              "resolution": "resolution",
              "items": [
                {
                  "time": 1,
                  "open_ask": 1.1,
                  "high_ask": 1.1,
                  "low_ask": 1.1,
                  "close_ask": 1.1,
                  "open_bid": 1.1,
                  "high_bid": 1.1,
                  "low_bid": 1.1,
                  "close_bid": 1.1
                },
                {
                  "time": 1,
                  "open_ask": 1.1,
                  "high_ask": 1.1,
                  "low_ask": 1.1,
                  "close_ask": 1.1,
                  "open_bid": 1.1,
                  "high_bid": 1.1,
                  "low_bid": 1.1,
                  "close_bid": 1.1
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/stocks/symbol/ohlc")
                    .WithParam("resolution", "5")
                    .WithParam("start", "1")
                    .WithParam("end", "1")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Stocks.GetHistoricalOhlcAsync(
            new StocksGetHistoricalOhlcRequest
            {
                Symbol = "symbol",
                Resolution = HistoricalDataResolution.Value5,
                Start = 1,
                End = 1,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "symbol": "symbol",
              "resolution": "resolution",
              "items": [
                {
                  "time": 1,
                  "open_ask": 1.1,
                  "high_ask": 1.1,
                  "low_ask": 1.1,
                  "close_ask": 1.1,
                  "open_bid": 1.1,
                  "high_bid": 1.1,
                  "low_bid": 1.1,
                  "close_bid": 1.1
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/stocks/symbol/ohlc")
                    .WithParam("resolution", "5")
                    .WithParam("start", "1")
                    .WithParam("end", "1")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Stocks.GetHistoricalOhlcAsync(
            new StocksGetHistoricalOhlcRequest
            {
                Symbol = "symbol",
                Resolution = HistoricalDataResolution.Value5,
                Start = 1,
                End = 1,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
