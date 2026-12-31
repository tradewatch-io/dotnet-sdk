# Reference
## account
<details><summary><code>client.Account.<a href="/src/Tradewatch/Account/AccountClient.cs">GetUsageAsync</a>(AccountGetUsageRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the usage statistics of your API account
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Account.GetUsageAsync(new AccountGetUsageRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `AccountGetUsageRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## currencies
<details><summary><code>client.Currencies.<a href="/src/Tradewatch/Currencies/CurrenciesClient.cs">ConvertAsync</a>(CurrenciesConvertRequest { ... }) -> WithRawResponseTask&lt;Conversion&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Convert one symbol to another
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Currencies.ConvertAsync(
    new CurrenciesConvertRequest
    {
        From = "EUR",
        To = "USD",
        Amount = 1000,
        Precision = 2,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CurrenciesConvertRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Currencies.<a href="/src/Tradewatch/Currencies/CurrenciesClient.cs">GetQuotesAsync</a>(CurrenciesGetQuotesRequest { ... }) -> WithRawResponseTask&lt;LastQuotes&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the last quote tick for the provided symbols.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Currencies.GetQuotesAsync(
    new CurrenciesGetQuotesRequest { Symbols = "EURUSD,GBPUSD", Precision = 4 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CurrenciesGetQuotesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Currencies.<a href="/src/Tradewatch/Currencies/CurrenciesClient.cs">GetQuoteAsync</a>(CurrenciesGetQuoteRequest { ... }) -> WithRawResponseTask&lt;LastQuote&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the last quote tick for the provided symbol.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Currencies.GetQuoteAsync(
    new CurrenciesGetQuoteRequest { Symbol = "EURUSD", Precision = 4 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CurrenciesGetQuoteRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Currencies.<a href="/src/Tradewatch/Currencies/CurrenciesClient.cs">GetSymbolsAsync</a>(CurrenciesGetSymbolsRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedSymbolsOutFull&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get list of available symbols
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Currencies.GetSymbolsAsync(new CurrenciesGetSymbolsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CurrenciesGetSymbolsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Currencies.<a href="/src/Tradewatch/Currencies/CurrenciesClient.cs">GetInsightsAsync</a>(CurrenciesGetInsightsRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedNewsOut&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get recent currencies insights.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Currencies.GetInsightsAsync(new CurrenciesGetInsightsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CurrenciesGetInsightsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Currencies.<a href="/src/Tradewatch/Currencies/CurrenciesClient.cs">GetHistoricalOhlcAsync</a>(CurrenciesGetHistoricalOhlcRequest { ... }) -> WithRawResponseTask&lt;HistoricalOhlcResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get historical OHLC candles for a symbol in a selected resolution and time range.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Currencies.GetHistoricalOhlcAsync(
    new CurrenciesGetHistoricalOhlcRequest
    {
        Symbol = "EURUSD",
        Resolution = HistoricalDataResolution.Value86400,
        Start = 1797206400,
        End = 1797552000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CurrenciesGetHistoricalOhlcRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Currencies.<a href="/src/Tradewatch/Currencies/CurrenciesClient.cs">GetHistoricalTicksAsync</a>(CurrenciesGetHistoricalTicksRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedHistoricalRawTick&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get raw historical ticks for a symbol in a selected time range using cursor pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Currencies.GetHistoricalTicksAsync(
    new CurrenciesGetHistoricalTicksRequest
    {
        Symbol = "EURUSD",
        Start = 1797345000,
        End = 1797345060,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CurrenciesGetHistoricalTicksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## crypto
<details><summary><code>client.Crypto.<a href="/src/Tradewatch/Crypto/CryptoClient.cs">ConvertAsync</a>(CryptoConvertRequest { ... }) -> WithRawResponseTask&lt;CryptoConversion&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Convert one symbol to another
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Crypto.ConvertAsync(new CryptoConvertRequest { From = "from", To = "to" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CryptoConvertRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Crypto.<a href="/src/Tradewatch/Crypto/CryptoClient.cs">GetExchangesAsync</a>() -> WithRawResponseTask&lt;CryptoExchangesList&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get list of available cryptocurrency exchanges
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Crypto.GetExchangesAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Crypto.<a href="/src/Tradewatch/Crypto/CryptoClient.cs">GetQuotesAsync</a>(CryptoGetQuotesRequest { ... }) -> WithRawResponseTask&lt;LastQuotes&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the last quote tick for the provided symbols.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Crypto.GetQuotesAsync(
    new CryptoGetQuotesRequest { Symbols = "BTCUSD,SOLUSD", Precision = 2 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CryptoGetQuotesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Crypto.<a href="/src/Tradewatch/Crypto/CryptoClient.cs">GetQuoteAsync</a>(CryptoGetQuoteRequest { ... }) -> WithRawResponseTask&lt;LastQuote&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the last quote tick for the provided symbol.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Crypto.GetQuoteAsync(new CryptoGetQuoteRequest { Symbol = "BTCUSD", Precision = 2 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CryptoGetQuoteRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Crypto.<a href="/src/Tradewatch/Crypto/CryptoClient.cs">GetSymbolsAsync</a>(CryptoGetSymbolsRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedSymbolsOutFull&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get list of available symbols
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Crypto.GetSymbolsAsync(new CryptoGetSymbolsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CryptoGetSymbolsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Crypto.<a href="/src/Tradewatch/Crypto/CryptoClient.cs">GetInsightsAsync</a>(CryptoGetInsightsRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedNewsOut&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get recent crypto insights.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Crypto.GetInsightsAsync(new CryptoGetInsightsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CryptoGetInsightsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Crypto.<a href="/src/Tradewatch/Crypto/CryptoClient.cs">GetHistoricalOhlcAsync</a>(CryptoGetHistoricalOhlcRequest { ... }) -> WithRawResponseTask&lt;HistoricalOhlcResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get historical OHLC candles for a symbol in a selected resolution and time range.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Crypto.GetHistoricalOhlcAsync(
    new CryptoGetHistoricalOhlcRequest
    {
        Symbol = "BTCUSD",
        Resolution = HistoricalDataResolution.Value86400,
        Start = 1797206400,
        End = 1797552000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CryptoGetHistoricalOhlcRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Crypto.<a href="/src/Tradewatch/Crypto/CryptoClient.cs">GetHistoricalTicksAsync</a>(CryptoGetHistoricalTicksRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedHistoricalRawTick&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get raw historical ticks for a symbol in a selected time range using cursor pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Crypto.GetHistoricalTicksAsync(
    new CryptoGetHistoricalTicksRequest
    {
        Symbol = "BTCUSD",
        Start = 1797345000,
        End = 1797345060,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CryptoGetHistoricalTicksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## indices
<details><summary><code>client.Indices.<a href="/src/Tradewatch/Indices/IndicesClient.cs">GetQuotesAsync</a>(IndicesGetQuotesRequest { ... }) -> WithRawResponseTask&lt;LastQuotes&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the last quote tick for the provided symbols.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Indices.GetQuotesAsync(
    new IndicesGetQuotesRequest { Symbols = "SP500,NAS100", Precision = 2 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IndicesGetQuotesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Indices.<a href="/src/Tradewatch/Indices/IndicesClient.cs">GetQuoteAsync</a>(IndicesGetQuoteRequest { ... }) -> WithRawResponseTask&lt;LastQuote&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the last quote tick for the provided symbol.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Indices.GetQuoteAsync(new IndicesGetQuoteRequest { Symbol = "SP500", Precision = 2 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IndicesGetQuoteRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Indices.<a href="/src/Tradewatch/Indices/IndicesClient.cs">GetSymbolsAsync</a>(IndicesGetSymbolsRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedSymbolsOutFull&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get list of available symbols
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Indices.GetSymbolsAsync(new IndicesGetSymbolsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IndicesGetSymbolsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Indices.<a href="/src/Tradewatch/Indices/IndicesClient.cs">GetInsightsAsync</a>(IndicesGetInsightsRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedNewsOut&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get recent indices insights.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Indices.GetInsightsAsync(new IndicesGetInsightsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IndicesGetInsightsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Indices.<a href="/src/Tradewatch/Indices/IndicesClient.cs">GetHistoricalOhlcAsync</a>(IndicesGetHistoricalOhlcRequest { ... }) -> WithRawResponseTask&lt;HistoricalOhlcResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get historical OHLC candles for a symbol in a selected resolution and time range.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Indices.GetHistoricalOhlcAsync(
    new IndicesGetHistoricalOhlcRequest
    {
        Symbol = "SP500",
        Resolution = HistoricalDataResolution.Value86400,
        Start = 1797206400,
        End = 1797552000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IndicesGetHistoricalOhlcRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Indices.<a href="/src/Tradewatch/Indices/IndicesClient.cs">GetHistoricalTicksAsync</a>(IndicesGetHistoricalTicksRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedHistoricalRawTick&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get raw historical ticks for a symbol in a selected time range using cursor pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Indices.GetHistoricalTicksAsync(
    new IndicesGetHistoricalTicksRequest
    {
        Symbol = "SP500",
        Start = 1797345000,
        End = 1797345060,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IndicesGetHistoricalTicksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## stocks
<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetQuotesAsync</a>(StocksGetQuotesRequest { ... }) -> WithRawResponseTask&lt;LastQuotes&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the last quote tick for the provided symbols.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetQuotesAsync(
    new StocksGetQuotesRequest { Symbols = "AAPL,MSFT", Precision = 2 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetQuotesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetQuoteAsync</a>(StocksGetQuoteRequest { ... }) -> WithRawResponseTask&lt;LastQuote&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the last quote tick for the provided symbol.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetQuoteAsync(new StocksGetQuoteRequest { Symbol = "AAPL", Precision = 2 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetQuoteRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetSymbolsAsync</a>(StocksGetSymbolsRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedSymbolsOutFullStocks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get list of available symbols
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetSymbolsAsync(new StocksGetSymbolsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetSymbolsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetInsightsAsync</a>(StocksGetInsightsRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedNewsOut&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get recent stocks insights.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetInsightsAsync(new StocksGetInsightsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetInsightsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">StockGetCountriesAsync</a>() -> WithRawResponseTask&lt;CountriesList&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get list of available countries
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.StockGetCountriesAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetMarketsAsync</a>(StocksGetMarketsRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;MarketResponse&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get details about the markets available in this API.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetMarketsAsync(new StocksGetMarketsRequest { Mic = "XNYS" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetMarketsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetMarketStatusAsync</a>(StocksGetMarketStatusRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;MarketStatusResponse&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the current status (open or closed) of a market. It takes holidays and half-days into account but does not factor in circuit breakers or halts.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetMarketStatusAsync(new StocksGetMarketStatusRequest { Mic = "XNYS" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetMarketStatusRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetTradingHoursAsync</a>(StocksGetTradingHoursRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;TradingHoursResponse&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get trading hours. It takes half-days into account.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetTradingHoursAsync(
    new StocksGetTradingHoursRequest
    {
        Mic = "XNAS",
        Start = new DateOnly(2025, 1, 1),
        End = new DateOnly(2025, 1, 31),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetTradingHoursRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetMarketHolidaysAsync</a>(StocksGetMarketHolidaysRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;MarketHolidayResponse&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get market holidays. It takes half-days into account.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetMarketHolidaysAsync(
    new StocksGetMarketHolidaysRequest
    {
        Mic = "XNYS",
        Start = new DateOnly(2026, 2, 20),
        End = new DateOnly(2026, 2, 27),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetMarketHolidaysRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetStockDataAsync</a>(StocksGetStockDataRequest { ... }) -> WithRawResponseTask&lt;StockDataFlatResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetStockDataAsync(new StocksGetStockDataRequest { Symbol = "AAPL" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetStockDataRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetHistoricalOhlcAsync</a>(StocksGetHistoricalOhlcRequest { ... }) -> WithRawResponseTask&lt;HistoricalOhlcResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get historical OHLC candles for a symbol in a selected resolution and time range.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetHistoricalOhlcAsync(
    new StocksGetHistoricalOhlcRequest
    {
        Symbol = "AAPL",
        Resolution = HistoricalDataResolution.Value86400,
        Start = 1797206400,
        End = 1797552000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetHistoricalOhlcRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stocks.<a href="/src/Tradewatch/Stocks/StocksClient.cs">GetHistoricalTicksAsync</a>(StocksGetHistoricalTicksRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedHistoricalRawTick&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get raw historical ticks for a symbol in a selected time range using cursor pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stocks.GetHistoricalTicksAsync(
    new StocksGetHistoricalTicksRequest
    {
        Symbol = "AAPL",
        Start = 1797345000,
        End = 1797345060,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StocksGetHistoricalTicksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## commodities
<details><summary><code>client.Commodities.<a href="/src/Tradewatch/Commodities/CommoditiesClient.cs">GetQuotesAsync</a>(CommoditiesGetQuotesRequest { ... }) -> WithRawResponseTask&lt;LastQuotes&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the last quote tick for the provided symbols.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Commodities.GetQuotesAsync(
    new CommoditiesGetQuotesRequest { Symbols = "GOLD,BRENT", Precision = 2 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CommoditiesGetQuotesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Commodities.<a href="/src/Tradewatch/Commodities/CommoditiesClient.cs">GetQuoteAsync</a>(CommoditiesGetQuoteRequest { ... }) -> WithRawResponseTask&lt;LastQuote&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the last quote tick for the provided symbol.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Commodities.GetQuoteAsync(
    new CommoditiesGetQuoteRequest { Symbol = "GOLD", Precision = 2 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CommoditiesGetQuoteRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Commodities.<a href="/src/Tradewatch/Commodities/CommoditiesClient.cs">GetSymbolsAsync</a>(CommoditiesGetSymbolsRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedSymbolsOutFull&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get list of available symbols
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Commodities.GetSymbolsAsync(new CommoditiesGetSymbolsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CommoditiesGetSymbolsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Commodities.<a href="/src/Tradewatch/Commodities/CommoditiesClient.cs">GetInsightsAsync</a>(CommoditiesGetInsightsRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedNewsOut&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get recent commodities insights.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Commodities.GetInsightsAsync(new CommoditiesGetInsightsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CommoditiesGetInsightsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Commodities.<a href="/src/Tradewatch/Commodities/CommoditiesClient.cs">GetTypesAsync</a>() -> WithRawResponseTask&lt;CommodityTypesList&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get list of available commodity types
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Commodities.GetTypesAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Commodities.<a href="/src/Tradewatch/Commodities/CommoditiesClient.cs">GetHistoricalOhlcAsync</a>(CommoditiesGetHistoricalOhlcRequest { ... }) -> WithRawResponseTask&lt;HistoricalOhlcResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get historical OHLC candles for a symbol in a selected resolution and time range.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Commodities.GetHistoricalOhlcAsync(
    new CommoditiesGetHistoricalOhlcRequest
    {
        Symbol = "GOLD",
        Resolution = HistoricalDataResolution.Value86400,
        Start = 1797206400,
        End = 1797552000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CommoditiesGetHistoricalOhlcRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Commodities.<a href="/src/Tradewatch/Commodities/CommoditiesClient.cs">GetHistoricalTicksAsync</a>(CommoditiesGetHistoricalTicksRequest { ... }) -> WithRawResponseTask&lt;CursorPageTCustomizedHistoricalRawTick&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get raw historical ticks for a symbol in a selected time range using cursor pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Commodities.GetHistoricalTicksAsync(
    new CommoditiesGetHistoricalTicksRequest
    {
        Symbol = "GOLD",
        Start = 1797345000,
        End = 1797345060,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CommoditiesGetHistoricalTicksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>
