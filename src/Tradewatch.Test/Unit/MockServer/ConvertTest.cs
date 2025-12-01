using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class ConvertTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "info": {
                "timestamp": 1,
                "rate": 1.1
              },
              "query": {
                "from": "from",
                "to": "to",
                "amount": 0.01,
                "precision": 1
              },
              "result": 1.1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/currencies/convert/from/to")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Currencies.ConvertAsync(
            new CurrenciesConvertRequest { From = "from", To = "to" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "result": 0,
              "query": {
                "to": "string",
                "from": "string"
              },
              "info": {
                "rate": 1.23456,
                "timestamp": 1704882030
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/currencies/convert/EUR/USD")
                    .WithParam("amount", "1000")
                    .WithParam("precision", "2")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Currencies.ConvertAsync(
            new CurrenciesConvertRequest
            {
                From = "EUR",
                To = "USD",
                Amount = 1000,
                Precision = 2,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
