using Tradewatch.Core;

namespace Tradewatch;

public partial class TradewatchApiClient : ITradewatchApiClient
{
    private readonly RawClient _client;

    public TradewatchApiClient(string? apiKey = null, ClientOptions? clientOptions = null)
    {
        clientOptions ??= new ClientOptions();
        var platformHeaders = new Headers(
            new Dictionary<string, string>()
            {
                { "X-Fern-Language", "C#" },
                { "X-Fern-SDK-Name", "Tradewatch" },
                { "X-Fern-SDK-Version", Version.Current },
            }
        );
        foreach (var header in platformHeaders)
        {
            if (!clientOptions.Headers.ContainsKey(header.Key))
            {
                clientOptions.Headers[header.Key] = header.Value;
            }
        }
        var clientOptionsWithAuth = clientOptions.Clone();
        var authHeaders = new Headers(
            new Dictionary<string, string>() { { "api-key", apiKey ?? "" } }
        );
        foreach (var header in authHeaders)
        {
            clientOptionsWithAuth.Headers[header.Key] = header.Value;
        }
        _client = new RawClient(clientOptionsWithAuth);
        Account = new AccountClient(_client);
        Currencies = new CurrenciesClient(_client);
        Crypto = new CryptoClient(_client);
        Indices = new IndicesClient(_client);
        Stocks = new StocksClient(_client);
        Commodities = new CommoditiesClient(_client);
    }

    public IAccountClient Account { get; }

    public ICurrenciesClient Currencies { get; }

    public ICryptoClient Crypto { get; }

    public IIndicesClient Indices { get; }

    public IStocksClient Stocks { get; }

    public ICommoditiesClient Commodities { get; }
}
