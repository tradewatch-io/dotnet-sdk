namespace Tradewatch;

/// <summary>
/// Base exception class for all exceptions thrown by the SDK.
/// </summary>
public class TradewatchApiException(string message, Exception? innerException = null)
    : Exception(message, innerException);
