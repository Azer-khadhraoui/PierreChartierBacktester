using System;
using System.Collections.Generic;
using System.Linq;

namespace PierreChartierBacktester.Analytics
{
    public class Risk : Metrics
    {
        public Risk(List<decimal> equityCurve) : base(equityCurve) { }

        // Calcule le Drawdown Maximal (perte maximale)
        public decimal MaxDrawdown()
        {
            if (EquityCurve.Count == 0) return 0;
            decimal maxPeak = EquityCurve[0];
            decimal maxDrawdown = 0;

            foreach (var value in EquityCurve)
            {
                if (value > maxPeak) maxPeak = value;
                decimal drawdown = (maxPeak - value) / maxPeak;
                if (drawdown > maxDrawdown) maxDrawdown = drawdown;
            }
            return maxDrawdown;
        }

        // Calcule la Value at Risk (VaR)
        public double ValueAtRisk(double confidenceLevel = 0.05)
        {
            if (Returns.Count == 0) return 0;
            // VaR est le quantile inférieur des rendements
            var sortedReturns = Returns.OrderBy(x => x).ToList();
            int index = (int)Math.Ceiling(sortedReturns.Count * confidenceLevel) - 1;
            return sortedReturns[index];
        }

        // Calcule la Conditional Value at Risk (CVaR ou Expected Shortfall)
        public double ConditionalValueAtRisk(double confidenceLevel = 0.05)
        {
            if (Returns.Count == 0) return 0;
            double var = ValueAtRisk(confidenceLevel);
            // CVaR est la moyenne des rendements pires que la VaR
            return Returns.Where(x => x <= var).Average();
        }
    }
}