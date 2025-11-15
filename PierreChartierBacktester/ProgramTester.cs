using PierreChartierBacktester.Analytics;
using PierreChartierBacktester.Core;
using PierreChartierBacktester.Models;
using PierreChartierBacktester.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PierreChartierBacktester
{
    class ProgramTester
    {
        // Le point d'entrée de notre programme de test
        static void Main(string[] args)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("DÉBUT DE LA SIMULATION DE TEST COMPLÈTE");
            Console.WriteLine("==============================================");

            try
            {
                RunTests();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(string.Format("\nERREUR PENDANT LA SIMULATION: {0}", ex.Message));
                Console.WriteLine(ex.StackTrace);
                Console.ResetColor();
            }

            Console.WriteLine("\n==============================================");
            Console.WriteLine("FIN DE LA SIMULATION. Appuyez sur une touche pour fermer.");
            Console.WriteLine("==============================================");
        }

        /// <summary>
        /// Contient toute la logique de test de notre moteur.
        /// </summary>
        public static void RunTests()
        {
            // --- 1. GÉNÉRATION DES DONNÉES DE TEST ---
            Console.WriteLine("\n--- Étape 1: Génération de 252 jours de données de test ---");
            var simulatedData = GenerateTestData(252); // 1 an de données de trading
            Console.WriteLine(string.Format("Données générées. {0} barres de prix.", simulatedData.Count));
            Console.WriteLine(string.Format("Première barre: {0:yyyy-MM-dd}, Prix: {1:C}", simulatedData[0].Date, simulatedData[0].Close));
            Console.WriteLine(string.Format("Dernière barre: {0:yyyy-MM-dd}, Prix: {1:C}", simulatedData[simulatedData.Count - 1].Date, simulatedData[simulatedData.Count - 1].Close));

            // --- 2. TEST D'UN BACKTEST SIMPLE ---
            Console.WriteLine("\n--- Étape 2: Test d'un Backtest Simple (MA 10/20) ---");
            var portfolio = new Portfolio(10000);
            var strategy = new MACrossover(10, 20, portfolio);
            var backtest = new Backtest(strategy, portfolio, simulatedData);
            backtest.Run();
            Console.WriteLine(backtest.GetReport());

            // --- 3. TEST DE L'OPTIMISEUR ---
            Console.WriteLine("\n--- Étape 3: Test de l'Optimiseur (Grid Search) ---");
            var optimizer = new Optimizer();
            var optimizationResult = optimizer.OptimizeMACrossover(simulatedData, 10000);
            Console.WriteLine("Optimisation terminée.");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(string.Format("Meilleurs paramètres: Short={0}, Long={1}", optimizationResult.BestParameters["ShortPeriod"], optimizationResult.BestParameters["LongPeriod"]));
            Console.WriteLine(string.Format("Meilleur Sharpe Ratio: {0:F2}", optimizationResult.BestScore));
            Console.ResetColor();

            // --- 4. TEST DU VALIDATEUR MONTE CARLO ---
            Console.WriteLine("\n--- Étape 4: Test du Validateur Monte Carlo (50 simulations) ---");
            // On utilise la meilleure stratégie trouvée par l'optimiseur
            var bestStrategy = new MACrossover(optimizationResult.BestParameters["ShortPeriod"], optimizationResult.BestParameters["LongPeriod"], new Portfolio(10000));
            var validator = new MonteCarloValidator();
            var mcResults = validator.Validate(bestStrategy, simulatedData, 50); // 50 simulations pour un test rapide

            double meanSharpe = mcResults.Average();
            mcResults.Sort();
            double percentile5 = mcResults[(int)(mcResults.Count * 0.05)];

            Console.WriteLine("Validation Monte Carlo terminée.");
            Console.WriteLine(string.Format("Sharpe Ratio Moyen: {0:F2}", meanSharpe));
            Console.WriteLine(string.Format("5ème Percentile (pire cas): {0:F2}", percentile5));
        }

        /// <summary>
        /// Génère une série de prix artificielle en utilisant le Mouvement Brownien Géométrique.
        /// </summary>
        /// <param name="count">Le nombre de jours de données à générer.</param>
        /// <returns>Une liste de PriceBar.</returns>
        private static List<PriceBar> GenerateTestData(int count)
        {
            var random = new Random();
            var data = new List<PriceBar>();
            decimal currentPrice = 100.0m; // Prix de départ
            double drift = 0.05; // Dérive annuelle de 5%
            double volatility = 0.20; // Volatilité annuelle de 20%
            double dt = 1.0 / 252.0; // Pas de temps quotidien

            for (int i = 0; i < count; i++)
            {
                // Génération d'un nombre aléatoire selon une loi normale (Box-Muller)
                double u1 = random.NextDouble();
                double u2 = random.NextDouble();
                double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);

                // Formule du MBG
                double exponent = (drift - 0.5 * volatility * volatility) * dt + volatility * z * Math.Sqrt(dt);
                decimal newPrice = currentPrice * (decimal)Math.Exp(exponent);

                data.Add(new PriceBar(DateTime.Today.AddDays(i - count), newPrice));
                currentPrice = newPrice;
            }
            return data;
        }
    }
}