using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class GetMarketsTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            [
              {
                "mic": "mic",
                "exchange": "exchange",
                "acronym": "acronym",
                "lei": "lei",
                "url": "url",
                "city": "city",
                "country": "country",
                "country_code": "country_code",
                "flag": "flag",
                "currency_name": "currency_name",
                "currency_code": "currency_code",
                "currency_symbol": "currency_symbol",
                "region": "region",
                "timezone": "timezone",
                "timezone_abbr": "timezone_abbr",
                "utc_offset": "utc_offset",
                "dst": true,
                "previous_dst_transition": "2023-01-15",
                "next_dst_transition": "2023-01-15",
                "working_days": [
                  "Monday",
                  "Monday"
                ],
                "open_time": "open_time",
                "close_time": "close_time",
                "early_close_time": "early_close_time"
              },
              {
                "mic": "mic",
                "exchange": "exchange",
                "acronym": "acronym",
                "lei": "lei",
                "url": "url",
                "city": "city",
                "country": "country",
                "country_code": "country_code",
                "flag": "flag",
                "currency_name": "currency_name",
                "currency_code": "currency_code",
                "currency_symbol": "currency_symbol",
                "region": "region",
                "timezone": "timezone",
                "timezone_abbr": "timezone_abbr",
                "utc_offset": "utc_offset",
                "dst": true,
                "previous_dst_transition": "2023-01-15",
                "next_dst_transition": "2023-01-15",
                "working_days": [
                  "Monday",
                  "Monday"
                ],
                "open_time": "open_time",
                "close_time": "close_time",
                "early_close_time": "early_close_time"
              }
            ]
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/stocks/markets").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Stocks.GetMarketsAsync(new StocksGetMarketsRequest());
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            [
              {
                "mic": "XNYS",
                "exchange": "New York Stock Exchange",
                "acronym": "acronym",
                "lei": "5493000F4ZO33MV32P92",
                "url": "https://www.nyse.com/index",
                "city": "New York",
                "country": "United States",
                "country_code": "US",
                "flag": "🇺🇸",
                "currency_name": "US dollar",
                "currency_code": "USD",
                "currency_symbol": "$",
                "region": "North America",
                "timezone": "America/New_York",
                "timezone_abbr": "EDT",
                "utc_offset": "-0400",
                "dst": true,
                "previous_dst_transition": "2023-01-15",
                "next_dst_transition": "2023-01-15",
                "working_days": [
                  "Monday",
                  "Tuesday",
                  "Wednesday",
                  "Thursday",
                  "Friday"
                ],
                "open_time": "09:30",
                "close_time": "16:00",
                "early_close_time": "early_close_time"
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/stocks/markets")
                    .WithParam("mic", "XNYS")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Stocks.GetMarketsAsync(
            new StocksGetMarketsRequest { Mic = "XNYS" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
