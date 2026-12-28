using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    public sealed class HistoryPoint
    {
        public DateTime Date { get; set; }
        public decimal Rate { get; set; }
    }
}
