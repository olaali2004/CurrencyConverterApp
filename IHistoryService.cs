using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IHistoryService
    {
        HistorySummary Analyze(
            IEnumerable<DailyRateRecord> records,
            string currencyCode,
            DateTime fromDate,
            DateTime toDate);
    }
}