using System.Collections.Generic;

namespace CurrencyConverterApp.Interfaces
{
    public interface IFavoritesService
    {
        IReadOnlyList<(string From, string To)> Items { get; }
        bool Add(string fromCurrency, string toCurrency);
        bool RemoveAt(int index);
        void Clear();
    }
}