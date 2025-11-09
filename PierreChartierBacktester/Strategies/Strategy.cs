using PierreChartierBacktester.Core;
using PierreChartierBacktester.Models;

namespace PierreChartierBacktester.Strategies
{
    public abstract class Strategy
    {
        public string Name { get; set; }
        protected Portfolio Portfolio { get; set; }

        public Strategy(string name, Portfolio portfolio)
        {
            Name = name;
            Portfolio = portfolio;
        }

        // Méthode que chaque stratégie concrète doit implémenter
        public abstract void OnData(PriceBar data);

        // Méthode pour placer un ordre
        protected void PlaceOrder(Order order)
        {
            // La logique d'exécution sera gérée par le moteur de backtest
            Portfolio.ExecuteOrder(order, order.Price);
        }
    }
}