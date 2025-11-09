using System;
using System.Collections.Generic;
using System.Linq;

namespace PierreChartierBacktester.Analytics
{
    public class Performance : Metrics
    {
        public Performance(List<decimal> equityCurve) : base(equityCurve) { }

        // Calcule le rendement total de la stratégie
        public decimal TotalReturn()
        {
            if (EquityCurve.Count == 0) return 0;
            return (EquityCurve[EquityCurve.Count - 1] - EquityCurve[0]) / EquityCurve[0];
        }

        // Calcule le rendement annualisé
        public double AnnualizedReturn()
        {
            if (EquityCurve.Count < 2) return 0;
            double totalReturn = (double)TotalReturn();
            double years = (double)EquityCurve.Count / 252.0; // 252 jours de trading par an
            return Math.Pow(1.0 + totalReturn, 1.0 / years) - 1.0;
        }

        // Calcule le Ratio de Sharpe
        public double SharpeRatio(double riskFreeRate = 0.0)
        {
            if (Returns.Count == 0) return 0;
            double annualizedReturn = AnnualizedReturn();
            double annualizedVolatility = CalculateVolatility() * Math.Sqrt(252);
            return annualizedVolatility == 0 ? 0 : (annualizedReturn - riskFreeRate) / annualizedVolatility;
        }

        // Calcule le Ratio de Sortino
        public double SortinoRatio(double riskFreeRate = 0.0)
        {
            if (Returns.Count == 0) return 0;
            double annualizedReturn = AnnualizedReturn();

            // Calcule la volatilité à la baisse (downside deviation)
            var downsideReturns = Returns.Where(r => r < riskFreeRate / 252.0).ToList();
            if (downsideReturns.Count == 0) return double.MaxValue; // Pas de risque à la baisse

            double meanDownside = downsideReturns.Average();
            double downsideDeviation = Math.Sqrt(downsideReturns.Average(x => Math.Pow(x - meanDownside, 2))) * Math.Sqrt(252);

            return downsideDeviation == 0 ? 0 : (annualizedReturn - riskFreeRate) / downsideDeviation;
        }
    }
}