using PierreChartierBacktester.Core;
using PierreChartierBacktester.Models;
using System.Collections.Generic;
using System.Linq;

namespace PierreChartierBacktester.Strategies
{
    public class MACrossover : Strategy
    {
        private readonly int _shortPeriod;
        private readonly int _longPeriod;
        private readonly Queue<decimal> _shortPrices;
        private readonly Queue<decimal> _longPrices;

        public MACrossover(int shortPeriod, int longPeriod, Portfolio portfolio) : base("MA Crossover", portfolio)
        {
            _shortPeriod = shortPeriod;
            _longPeriod = longPeriod;
            _shortPrices = new Queue<decimal>();
            _longPrices = new Queue<decimal>();
        }

        public override void OnData(PriceBar data)
        {
            _shortPrices.Enqueue(data.Close);
            _longPrices.Enqueue(data.Close);

            if (_shortPrices.Count > _shortPeriod) _shortPrices.Dequeue();
            if (_longPrices.Count > _longPeriod) _longPrices.Dequeue();

            if (_shortPrices.Count == _shortPeriod && _longPrices.Count == _longPeriod)
            {
                decimal shortMA = _shortPrices.Average();
                decimal longMA = _longPrices.Average();

                // Logique de croisement
                // (À implémenter : détecter le croisement et générer un ordre)
                // Exemple simple :
                if (shortMA > longMA)
                {
                    // Signal d'achat
                    PlaceOrder(new Order { Ticker = "ASSET", Quantity = 100, Date = data.Date, Price = data.Close });
                }
                else if (shortMA < longMA)
                {
                    // Signal de vente
                    PlaceOrder(new Order { Ticker = "ASSET", Quantity = -100, Date = data.Date, Price = data.Close });
                }
            }
        }
    }
}