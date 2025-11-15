using PierreChartierBacktester.Analytics;
using PierreChartierBacktester.Models;
using PierreChartierBacktester.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PierreChartierBacktester.Core
{
    public class MonteCarloValidator
    {
        private readonly Random _random = new Random();

        // Classe pour retourner le drift et la volatilité
        private class DriftVolatilityResult
        {
            public double Drift { get; set; }
            public double Volatility { get; set; }
        }

        // Calcule la dérive (drift) et la volatilité à partir des données historiques
        private DriftVolatilityResult CalculateDriftAndVolatility(List<PriceBar> historicalData)
        {
            var logReturns = new List<double>();
            for (int i = 1; i < historicalData.Count; i++)
            {
                double dailyReturn = (double)(historicalData[i].Close / historicalData[i - 1].Close);
                logReturns.Add(Math.Log(dailyReturn));
            }

            double mean = logReturns.Average();
            double variance = 0.0;
            foreach (var ret in logReturns)
            {
                variance += Math.Pow(ret - mean, 2);
            }
            variance /= (logReturns.Count - 1);

            // Drift et Volatilité annualisés
            double drift = mean * 252;
            double volatility = Math.Sqrt(variance * 252);

            return new DriftVolatilityResult { Drift = drift, Volatility = volatility };
        }

        // Génère un chemin de prix artificiel en utilisant le Mouvement Brownien Géométrique (MBG)
        public List<PriceBar> GenerateGBMPath(List<PriceBar> originalData)
        {
            var result = CalculateDriftAndVolatility(originalData);
            double drift = result.Drift;
            double volatility = result.Volatility;
            decimal lastPrice = originalData[originalData.Count - 1].Close;
            var newPath = new List<PriceBar>();

            double dt = 1.0 / 252.0; // Pas de temps quotidien

            for (int i = 0; i < originalData.Count; i++)
            {
                // Génération d'un nombre aléatoire selon une loi normale centrée réduite N(0,1)
                // Méthode de Box-Muller
                double u1 = _random.NextDouble();
                double u2 = _random.NextDouble();
                double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);

                // Formule du MBG : St = St-1 * exp((µ - 0.5 * σ^2) * dt + σ * Z * sqrt(dt))
                double exponent = (drift - 0.5 * volatility * volatility) * dt + volatility * z * Math.Sqrt(dt);
                decimal newPrice = lastPrice * (decimal)Math.Exp(exponent);

                newPath.Add(new PriceBar(originalData[i].Date, newPrice));
                lastPrice = newPrice;
            }
            return newPath;
        }

        // Lance la validation Monte Carlo
        public List<double> Validate(Strategy optimizedStrategy, List<PriceBar> historicalData, int numberOfSimulations)
        {
            var sharpeRatios = new List<double>();
            decimal initialCash = 10000; // Doit être le même que pour l'optimisation

            Console.WriteLine(string.Format("Début de la validation Monte Carlo avec {0} simulations...", numberOfSimulations));

            for (int i = 0; i < numberOfSimulations; i++)
            {
                // 1. Générer un nouveau chemin de prix
                var simulatedData = GenerateGBMPath(historicalData);

                // 2. Créer une nouvelle instance pour chaque test
                var portfolio = new Portfolio(initialCash);
                // On doit pouvoir "cloner" la stratégie avec ses paramètres optimisés
                // C'est une simplification, pour PairsTrading ce serait plus complexe
                var strategy = new MACrossover(10, 20, portfolio); // Exemple avec des paramètres fixes

                var backtest = new Backtest(strategy, portfolio, simulatedData);
                backtest.Run();

                // 3. Calculer et stocker le score
                var performance = new Performance(backtest.EquityCurve);
                sharpeRatios.Add(performance.SharpeRatio());

                if (i % 100 == 0) Console.WriteLine(string.Format("Simulation {0}/{1} terminée.", i + 1, numberOfSimulations));
            }

            return sharpeRatios;
        }
    }
}