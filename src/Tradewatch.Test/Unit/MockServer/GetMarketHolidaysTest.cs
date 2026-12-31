using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetMarketHolidaysTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            [
              {
                "exchange": "exchange",
                "flag": "flag",
                "mic": "mic",
                "date": "date",
                "day_of_week": "day_of_week",
                "is_weekend": true,
                "is_business_day": true,
                "holiday_name": "holiday_name",
                "is_early_close": true,
                "open_time": "2024-01-15T09:30:00.000Z",
                "close_time": "2024-01-15T09:30:00.000Z"
              },
              {
                "exchange": "exchange",
                "flag": "flag",
                "mic": "mic",
                "date": "date",
                "day_of_week": "day_of_week",
                "is_weekend": true,
                "is_business_day": true,
                "holiday_name": "holiday_name",
                "is_early_close": true,
                "open_time": "2024-01-15T09:30:00.000Z",
                "close_time": "2024-01-15T09:30:00.000Z"
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/stocks/markets/holidays")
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

        var response = await Client.Stocks.GetMarketHolidaysAsync(
            new StocksGetMarketHolidaysRequest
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
                "exchange": "New York Stock Exchange",
                "flag": "🇺🇸",
                "mic": "XNYS",
                "date": "2024-11-29",
                "day_of_week": "Friday",
                "is_weekend": false,
                "is_business_day": true,
                "holiday_name": "holiday_name",
                "is_early_close": true,
                "open_time": "2024-01-15T09:30:00.000Z",
                "close_time": "2024-01-15T09:30:00.000Z"
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/stocks/markets/holidays")
                    .WithParam("mic", "XNYS")
                    .WithParam("start", "2026-02-20")
                    .WithParam("end", "2026-02-27")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Stocks.GetMarketHolidaysAsync(
            new StocksGetMarketHolidaysRequest
            {
                Mic = "XNYS",
                Start = new DateOnly(2026, 2, 20),
                End = new DateOnly(2026, 2, 27),
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
