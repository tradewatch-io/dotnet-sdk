namespace Tradewatch;

public partial interface ITradewatchApiClient
{
    public IAccountClient Account { get; }
    public ICurrenciesClient Currencies { get; }
    public ICryptoClient Crypto { get; }
    public IIndicesClient Indices { get; }
    public IStocksClient Stocks { get; }
    public ICommoditiesClient Commodities { get; }
}
