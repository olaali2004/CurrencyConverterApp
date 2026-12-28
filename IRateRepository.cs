using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IRateRepository
    {
        IReadOnlyList<DateTime> AvailableDates { get; }
        DateTime? LatestDate { get; }

        int LoadDirectory(string folderPath, out List<string> errors);
        int ImportFiles(IEnumerable<string> filePaths, out List<string> errors);
        bool TryGetRecord(DateTime date, out DailyRateRecord record);
        List<CurrencyRow> GetTableRows(DateTime date);
    }
}