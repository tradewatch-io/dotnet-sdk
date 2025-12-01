using NUnit.Framework;
using Tradewatch;
using Tradewatch.Test.Utils;

namespace Tradewatch.Test.Unit.MockServer;

[TestFixture]
public class ConvertTest_ : BaseMockServerTest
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
                "amount": 1e-8,
                "precision": 1
              },
              "result": 1.1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/crypto/convert/from/to")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Crypto.ConvertAsync(
            new CryptoConvertRequest { From = "from", To = "to" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "info": {
                "timestamp": 1704882030,
                "rate": 1.23456
              },
              "query": {
                "from": "from",
                "to": "to",
                "amount": 1.1,
                "precision": 1
              },
              "result": 1.1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/crypto/convert/from/to")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Crypto.ConvertAsync(
            new CryptoConvertRequest { From = "from", To = "to" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
