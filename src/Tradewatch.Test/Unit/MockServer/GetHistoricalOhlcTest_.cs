using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetHistoricalOhlcTest_ : BaseMockServerTest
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
                    .WithPath("/commodities/symbol/ohlc")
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

        var response = await Client.Commodities.GetHistoricalOhlcAsync(
            new CommoditiesGetHistoricalOhlcRequest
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
              "symbol": "string",
              "resolution": "string",
              "items": [
                {
                  "time": 0,
                  "open_ask": 0,
                  "high_ask": 0,
                  "low_ask": 0,
                  "close_ask": 0,
                  "open_bid": 0,
                  "high_bid": 0,
                  "low_bid": 0,
                  "close_bid": 0
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/commodities/GOLD/ohlc")
                    .WithParam("resolution", "86400")
                    .WithParam("start", "1797206400")
                    .WithParam("end", "1797552000")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Commodities.GetHistoricalOhlcAsync(
            new CommoditiesGetHistoricalOhlcRequest
            {
                Symbol = "GOLD",
                Resolution = HistoricalDataResolution.Value86400,
                Start = 1797206400,
                End = 1797552000,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
