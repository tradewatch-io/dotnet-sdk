using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetTradingHoursTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            [
              {
                "mic": "mic",
                "date": "date",
                "day_of_week": "day_of_week",
                "is_early_close": true,
                "open_time": "2024-01-15T09:30:00.000Z",
                "close_time": "2024-01-15T09:30:00.000Z",
                "holiday_name": "holiday_name"
              },
              {
                "mic": "mic",
                "date": "date",
                "day_of_week": "day_of_week",
                "is_early_close": true,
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
                    .WithPath("/stocks/markets/hours")
                    .WithParam("start", "2023-01-15")
                    .WithParam("end", "2023-01-15")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Stocks.GetTradingHoursAsync(
            new StocksGetTradingHoursRequest
            {
                Start = new DateOnly(2023, 1, 15),
                End = new DateOnly(2023, 1, 15),
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            [
              {
                "holiday_name": "string",
                "mic": "string",
                "day_of_week": "string",
                "open_time": "2025-01-01T00:00:00.000Z",
                "close_time": "2025-01-01T00:00:00.000Z",
                "date": "string",
                "is_early_close": false
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/stocks/markets/hours")
                    .WithParam("mic", "XNAS")
                    .WithParam("start", "2025-01-01")
                    .WithParam("end", "2025-01-31")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Stocks.GetTradingHoursAsync(
            new StocksGetTradingHoursRequest
            {
                Mic = "XNAS",
                Start = new DateOnly(2025, 1, 1),
                End = new DateOnly(2025, 1, 31),
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
