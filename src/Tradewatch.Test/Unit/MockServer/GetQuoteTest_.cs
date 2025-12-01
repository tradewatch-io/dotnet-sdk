using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetQuoteTest_ : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "symbol": "symbol",
              "ask": 1.1,
              "bid": 1.1,
              "mid": 1.1,
              "timestamp": 1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/commodities/quote")
                    .WithParam("symbol", "symbol")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Commodities.GetQuoteAsync(
            new CommoditiesGetQuoteRequest { Symbol = "symbol" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "mid": 1.23456,
              "timestamp": 1704882030,
              "symbol": "string",
              "ask": 1.23456,
              "bid": 1.23456
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/commodities/quote")
                    .WithParam("symbol", "GOLD")
                    .WithParam("precision", "2")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Commodities.GetQuoteAsync(
            new CommoditiesGetQuoteRequest { Symbol = "GOLD", Precision = 2 }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
