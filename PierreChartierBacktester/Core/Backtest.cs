using PierreChartierBacktester.Analytics;
using PierreChartierBacktester.Models;
using PierreChartierBacktester.Strategies;
using System.Collections.Generic;

namespace PierreChartierBacktester.Core
{
    public class Backtest
    {
        private readonly Strategy _strategy;
        private readonly Portfolio _portfolio;
        private readonly List<PriceBar> _data;
        public List<decimal> EquityCurve { get; private set; }

        public Backtest(Strategy strategy, Portfolio portfolio, List<PriceBar> data)
        {
            _strategy = strategy;
            _portfolio = portfolio;
            _data = data;
            EquityCurve = new List<decimal>();
        }

        public void Run()
        {
            foreach (var bar in _data)
            {
                _strategy.OnData(bar);
                _portfolio.UpdateTotalValue(new Dictionary<string, decimal> { { "ASSET", bar.Close } }); // Simplifié
                EquityCurve.Add(_portfolio.TotalValue);
            }
        }

        public string GetReport()
        {
            // On instancie nos nouvelles classes d'analyse
            var performance = new Performance(EquityCurve);
            var risk = new Risk(EquityCurve);

            // On génère le rapport en utilisant les méthodes de chaque classe
            return string.Format("--- Rapport de Performance pour {0} ---\n\n", _strategy.Name) +
                   string.Format("Rendement Total: {0:P2}\n", performance.TotalReturn()) +
                   string.Format("Rendement Annualisé: {0:P2}\n", performance.AnnualizedReturn()) +
                   string.Format("Ratio de Sharpe: {0:F2}\n", performance.SharpeRatio()) +
                   string.Format("Ratio de Sortino: {0:F2}\n\n", performance.SortinoRatio()) +
                   "--- Métriques de Risque ---\n" +
                   string.Format("Drawdown Maximal: {0:P2}\n", risk.MaxDrawdown()) +
                   string.Format("Value at Risk (95%): {0:P2}\n", risk.ValueAtRisk(0.05)) +
                   string.Format("Conditional VaR (95%): {0:P2}\n", risk.ConditionalValueAtRisk(0.05));
        }
    }
}