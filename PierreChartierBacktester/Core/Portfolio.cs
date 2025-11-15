using PierreChartierBacktester.Models;
using System;
using System.Collections.Generic;

namespace PierreChartierBacktester.Core
{
    public class Portfolio
    {
        private decimal _cash;
        private readonly Dictionary<string, int> _positions;
        public List<Order> OrderHistory { get; private set; }

        public decimal Cash
        {
            get { return _cash; }
        }
        public decimal TotalValue { get; private set; }

        public Portfolio(decimal initialCash)
        {
            _cash = initialCash;
            _positions = new Dictionary<string, int>();
            OrderHistory = new List<Order>();
            TotalValue = initialCash;
        }

        public void ExecuteOrder(Order order, decimal currentPrice)
        {
            decimal orderValue = order.Quantity * currentPrice;

            if (order.IsBuy)
            {
                if (_cash >= orderValue)
                {
                    _cash -= orderValue;
                    if (_positions.ContainsKey(order.Ticker))
                        _positions[order.Ticker] += order.Quantity;
                    else
                        _positions[order.Ticker] = order.Quantity;
                    OrderHistory.Add(order);
                }
            }
            else // Vente
            {
                if (_positions.ContainsKey(order.Ticker) && _positions[order.Ticker] >= Math.Abs(order.Quantity))
                {
                    _cash += Math.Abs(orderValue);
                    _positions[order.Ticker] -= Math.Abs(order.Quantity);
                    OrderHistory.Add(order);
                }
            }
        }

        public void UpdateTotalValue(Dictionary<string, decimal> currentPrices)
        {
            decimal positionsValue = 0;
            foreach (var position in _positions)
            {
                if (currentPrices.ContainsKey(position.Key))
                {
                    positionsValue += position.Value * currentPrices[position.Key];
                }
            }
            TotalValue = _cash + positionsValue;
        }
    }
}