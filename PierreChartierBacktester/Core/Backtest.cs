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
            return $"--- Rapport de Performance pour {_strategy.Name} ---\n\n" +
                   $"Rendement Total: {performance.TotalReturn():P2}\n" +
                   $"Rendement Annualisé: {performance.AnnualizedReturn():P2}\n" +
                   $"Ratio de Sharpe: {performance.SharpeRatio():F2}\n" +
                   $"Ratio de Sortino: {performance.SortinoRatio():F2}\n\n" +
                   "--- Métriques de Risque ---\n" +
                   $"Drawdown Maximal: {risk.MaxDrawdown():P2}\n" +
                   $"Value at Risk (95%): {risk.ValueAtRisk(0.05):P2}\n" +
                   $"Conditional VaR (95%): {risk.ConditionalValueAtRisk(0.05):P2}\n";
        }
    }
}