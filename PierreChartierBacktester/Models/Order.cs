using System;

namespace PierreChartierBacktester.Models
{
    public class Order
    {
        public string Ticker { get; set; }
        public int Quantity { get; set; } // Positive for buy, negative for sell
        public DateTime Date { get; set; }
        public decimal Price { get; set; }
        public bool IsBuy
        {
            get { return Quantity > 0; }
        }
    }
}