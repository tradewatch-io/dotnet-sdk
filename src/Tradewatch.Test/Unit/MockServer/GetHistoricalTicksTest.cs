using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetHistoricalTicksTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "time": "2024-01-15T09:30:00.000Z",
                  "ask": 1.1,
                  "bid": 1.1,
                  "mid": 1.1
                },
                {
                  "time": "2024-01-15T09:30:00.000Z",
                  "ask": 1.1,
                  "bid": 1.1,
                  "mid": 1.1
                }
              ],
              "total": 1,
              "current_page": "current_page",
              "current_page_backwards": "current_page_backwards",
              "previous_page": "previous_page",
              "next_page": "next_page"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/stocks/symbol/ticks")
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

        var response = await Client.Stocks.GetHistoricalTicksAsync(
            new StocksGetHistoricalTicksRequest
            {
                Symbol = "symbol",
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
              "items": [
                {
                  "time": "2024-01-15T09:30:00.000Z",
                  "ask": 1.1,
                  "bid": 1.1,
                  "mid": 1.1
                }
              ],
              "total": 1,
              "current_page": "current_page",
              "current_page_backwards": "current_page_backwards",
              "previous_page": "previous_page",
              "next_page": "next_page"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/stocks/symbol/ticks")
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

        var response = await Client.Stocks.GetHistoricalTicksAsync(
            new StocksGetHistoricalTicksRequest
            {
                Symbol = "symbol",
                Start = 1,
                End = 1,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
