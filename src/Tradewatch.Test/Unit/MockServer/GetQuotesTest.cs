using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetQuotesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "symbol": "symbol",
                  "ask": 1.1,
                  "bid": 1.1,
                  "mid": 1.1,
                  "timestamp": 1
                },
                {
                  "symbol": "symbol",
                  "ask": 1.1,
                  "bid": 1.1,
                  "mid": 1.1,
                  "timestamp": 1
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/currencies/quotes")
                    .WithParam("symbols", "symbols")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Currencies.GetQuotesAsync(
            new CurrenciesGetQuotesRequest { Symbols = "symbols" }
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
                  "symbol": "string",
                  "ask": 1.23456,
                  "bid": 1.23456,
                  "mid": 1.23456,
                  "timestamp": 1704882030
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/currencies/quotes")
                    .WithParam("symbols", "EURUSD,GBPUSD")
                    .WithParam("precision", "4")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Currencies.GetQuotesAsync(
            new CurrenciesGetQuotesRequest { Symbols = "EURUSD,GBPUSD", Precision = 4 }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
