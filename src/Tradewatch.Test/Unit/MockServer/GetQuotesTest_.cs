using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetQuotesTest_ : BaseMockServerTest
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
                    .WithPath("/commodities/quotes")
                    .WithParam("symbols", "symbols")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Commodities.GetQuotesAsync(
            new CommoditiesGetQuotesRequest { Symbols = "symbols" }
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
                    .WithPath("/commodities/quotes")
                    .WithParam("symbols", "GOLD,BRENT")
                    .WithParam("precision", "2")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Commodities.GetQuotesAsync(
            new CommoditiesGetQuotesRequest { Symbols = "GOLD,BRENT", Precision = 2 }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
