using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetSymbolsTest_ : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "symbol": "symbol",
                  "name": "name"
                },
                {
                  "symbol": "symbol",
                  "name": "name"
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
                    .WithPath("/commodities/symbols")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Commodities.GetSymbolsAsync(new CommoditiesGetSymbolsRequest());
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "symbol": "symbol",
                  "name": "name"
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
                    .WithPath("/commodities/symbols")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Commodities.GetSymbolsAsync(new CommoditiesGetSymbolsRequest());
        JsonAssert.AreEqual(response, mockResponse);
    }
}
