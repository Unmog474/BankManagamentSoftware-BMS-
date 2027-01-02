using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSoftware.modules
{
    public class stockClass
    {
        public string Name { get; }
        public string Symbol { get; }
        public string Type { get; }
        public decimal Price { get; }
        public decimal ChangePercent { get; }
        public decimal DayLow { get; }
        public decimal DayHigh { get; }

        public stockClass(
            string name,
            string symbol,
            string type,
            decimal price,
            decimal changePercent,
            decimal dayLow,
            decimal dayHigh
        )
        {
            Name = name;
            Symbol = symbol;
            Type = type;
            Price = price;
            ChangePercent = changePercent;
            DayLow = dayLow;
            DayHigh = dayHigh;
        }

        public override string ToString() => $"{Name} ({Symbol})";
    }
}
