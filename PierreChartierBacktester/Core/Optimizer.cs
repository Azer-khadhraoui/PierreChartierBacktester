using PierreChartierBacktester.Analytics;
using PierreChartierBacktester.Models;
using PierreChartierBacktester.Strategies;
using System;
using System.Collections.Generic;

namespace PierreChartierBacktester.Core
{
    // Une petite classe pour stocker les résultats de l'optimisation
    public class OptimizationResult
    {
        public Dictionary<string, int> BestParameters { get; set; }
        public double BestScore { get; set; }
        public string Report { get; set; }
    }

    public class Optimizer
    {
        // Optimise la stratégie MACrossover
        public OptimizationResult OptimizeMACrossover(List<PriceBar> data, decimal initialCash)
        {
            OptimizationResult bestResult = new OptimizationResult { BestScore = double.MinValue };

            // Définir les plages de paramètres à tester
            int[] shortPeriods = { 5, 10, 15, 20 };
            int[] longPeriods = { 30, 40, 50, 60 };

            Console.WriteLine("Début de l'optimisation pour MACrossover...");

            // Boucle sur toutes les combinaisons (Grid Search)
            foreach (int shortPeriod in shortPeriods)
            {
                foreach (int longPeriod in longPeriods)
                {
                    if (shortPeriod >= longPeriod) continue; // La période courte doit être inférieure à la longue

                    // 1. Créer une nouvelle instance pour chaque test
                    var portfolio = new Portfolio(initialCash);
                    var strategy = new MACrossover(shortPeriod, longPeriod, portfolio);
                    var backtest = new Backtest(strategy, portfolio, data);

                    // 2. Lancer le backtest
                    backtest.Run();

                    // 3. Calculer le score (ici, le Ratio de Sharpe)
                    var performance = new Performance(backtest.EquityCurve);
                    double sharpeRatio = performance.SharpeRatio();

                    Console.WriteLine(string.Format("Test: Court={0}, Long={1} -> Sharpe: {2:F2}", shortPeriod, longPeriod, sharpeRatio));

                    // 4. Si c'est le meilleur score, on le garde
                    if (sharpeRatio > bestResult.BestScore)
                    {
                        bestResult.BestScore = sharpeRatio;
                        bestResult.BestParameters = new Dictionary<string, int>
                        {
                            { "ShortPeriod", shortPeriod },
                            { "LongPeriod", longPeriod }
                        };
                        bestResult.Report = backtest.GetReport();
                    }
                }
            }

            return bestResult;
        }

        // Vous pourriez ajouter une méthode OptimizePairsTrading ici de la même manière
    }
}