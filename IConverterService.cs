using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IConverterService
    {
        decimal GetUnitRate(string fromCurrency, string toCurrency, DailyRateRecord latestRecord);
        decimal Convert(decimal amount, string fromCurrency, string toCurrency, DailyRateRecord latestRecord);
    }
}