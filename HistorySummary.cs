using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    public sealed class HistorySummary
    {
        public int DaysCount { get; set; }
        public decimal MinRate { get; set; }
        public decimal MaxRate { get; set; }
        public decimal AverageRate { get; set; }
        public List<HistoryPoint> Points { get; set; } = new List<HistoryPoint>();
    }
}