using System;
using System.Collections.Generic;
using System.Linq;

namespace PierreChartierBacktester.Analytics
{
    public abstract class Metrics
    {
        protected List<decimal> EquityCurve { get; set; }
        protected List<double> Returns { get; set; }

        protected Metrics(List<decimal> equityCurve)
        {
            EquityCurve = equityCurve;
            Returns = CalculateDailyReturns();
        }

        // Calcule la liste des rendements quotidiens à partir de la courbe de capital
        private List<double> CalculateDailyReturns()
        {
            var returns = new List<double>();
            for (int i = 1; i < EquityCurve.Count; i++)
            {
                if (EquityCurve[i - 1] != 0)
                {
                    double dailyReturn = (double)((EquityCurve[i] - EquityCurve[i - 1]) / EquityCurve[i - 1]);
                    returns.Add(dailyReturn);
                }
            }
            return returns;
        }

        // Méthode utilitaire pour calculer la volatilité (écart-type)
        protected double CalculateVolatility()
        {
            if (Returns.Count == 0) return 0;
            double mean = Returns.Average();
            double sumOfSquares = Returns.Sum(x => Math.Pow(x - mean, 2));
            return Math.Sqrt(sumOfSquares / (Returns.Count - 1));
        }
    }
}