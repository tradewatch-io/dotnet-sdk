using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetMarketStatusTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            [
              {
                "mic": "mic",
                "day_of_week": "day_of_week",
                "is_weekend": true,
                "is_business_day": true,
                "status": "Open",
                "is_early_close": true,
                "local_time": "2024-01-15T09:30:00.000Z",
                "open_time": "2024-01-15T09:30:00.000Z",
                "close_time": "2024-01-15T09:30:00.000Z",
                "holiday_name": "holiday_name"
              },
              {
                "mic": "mic",
                "day_of_week": "day_of_week",
                "is_weekend": true,
                "is_business_day": true,
                "status": "Open",
                "is_early_close": true,
                "local_time": "2024-01-15T09:30:00.000Z",
                "open_time": "2024-01-15T09:30:00.000Z",
                "close_time": "2024-01-15T09:30:00.000Z",
                "holiday_name": "holiday_name"
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/stocks/markets/status")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Stocks.GetMarketStatusAsync(new StocksGetMarketStatusRequest());
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            [
              {
                "mic": "XNYS",
                "day_of_week": "Wednesday",
                "is_weekend": false,
                "is_business_day": true,
                "status": "Open",
                "is_early_close": true,
                "local_time": "2024-01-15T09:30:00.000Z",
                "open_time": "2024-01-15T09:30:00.000Z",
                "close_time": "2024-01-15T09:30:00.000Z",
                "holiday_name": "holiday_name"
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/stocks/markets/status")
                    .WithParam("mic", "XNYS")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Stocks.GetMarketStatusAsync(
            new StocksGetMarketStatusRequest { Mic = "XNYS" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
