using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public sealed class DailyRateRecord
    {
        public DateTime Date { get; set; }
        public string BaseCurrency { get; set; } = "USD";
        public Dictionary<string, decimal> Rates { get; set; } =
            new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
    }
}