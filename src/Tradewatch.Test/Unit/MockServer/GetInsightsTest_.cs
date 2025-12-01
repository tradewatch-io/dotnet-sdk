using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetInsightsTest_ : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "timestamp": 1,
                  "content": "content",
                  "meta_data": {
                    "markets": [
                      "markets",
                      "markets"
                    ],
                    "tickets": [
                      "tickets",
                      "tickets"
                    ],
                    "hashtags": [
                      "hashtags",
                      "hashtags"
                    ]
                  }
                },
                {
                  "timestamp": 1,
                  "content": "content",
                  "meta_data": {
                    "markets": [
                      "markets",
                      "markets"
                    ],
                    "tickets": [
                      "tickets",
                      "tickets"
                    ],
                    "hashtags": [
                      "hashtags",
                      "hashtags"
                    ]
                  }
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
                    .WithPath("/commodities/insights")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Commodities.GetInsightsAsync(
            new CommoditiesGetInsightsRequest()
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
                  "timestamp": 1704882030,
                  "content": "content",
                  "meta_data": {}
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
                    .WithPath("/commodities/insights")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Commodities.GetInsightsAsync(
            new CommoditiesGetInsightsRequest()
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
