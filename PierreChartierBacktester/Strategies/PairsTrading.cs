//using PierreChartierBacktester.Core;
//using PierreChartierBacktester.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;

//namespace PierreChartierBacktester.Strategies
//{
//    public class PairsTrading : Strategy
//    {
//        private readonly string _ticker1;
//        private readonly string _ticker2;
//        private readonly decimal _zScoreThreshold;
//        private readonly int _lookbackPeriod;
//        private readonly List<decimal> _spreadHistory;

//        // Paramètres pour la régression (à calculer sur les données historiques avant le backtest)
//        private readonly decimal _beta;

//        public PairsTrading(string ticker1, string ticker2, decimal beta, decimal zScoreThreshold, int lookbackPeriod, Portfolio portfolio)
//            : base("Pairs Trading", portfolio)
//        {
//            _ticker1 = ticker1;
//            _ticker2 = ticker2;
//            _beta = beta;
//            _zScoreThreshold = zScoreThreshold;
//            _lookbackPeriod = lookbackPeriod;
//            _spreadHistory = new List<decimal>();
//        }

//        // Cette stratégie a besoin des données des deux actifs
//        public void OnData(PriceBar data1, PriceBar data2)
//        {
//            decimal spread = data1.Close - _beta * data2.Close;
//            _spreadHistory.Add(spread);

//            if (_spreadHistory.Count > _lookbackPeriod)
//            {
//                _spreadHistory.RemoveAt(0);
//            }

//            if (_spreadHistory.Count == _lookbackPeriod)
//            {
//                decimal meanSpread = _spreadHistory.Average();
//                decimal stdDevSpread = (decimal)Math.Sqrt(_spreadHistory.Average(v => Math.Pow((double)(v - meanSpread), 2)));
//                decimal zScore = (stdDevSpread == 0) ? 0 : (spread - meanSpread) / stdDevSpread;

//                // Logique de trading basée sur le Z-Score
//                if (zScore > _zScoreThreshold)
//                {
//                    // Spread est trop haut, vendre l'actif 1, acheter l'actif 2
//                    PlaceOrder(new Order { Ticker = _ticker1, Quantity = -100, Date = data1.Date, Price = data1.Close });
//                    PlaceOrder(new Order { Ticker = _ticker2, Quantity = 100, Date = data2.Date, Price = data2.Close });
//                }
//                else if (zScore < -_zScoreThreshold)
//                {
//                    // Spread est trop bas, acheter l'actif 1, vendre l'actif 2
//                    PlaceOrder(new Order { Ticker = _ticker1, Quantity = 100, Date = data1.Date, Price = data1.Close });
//                    PlaceOrder(new Order { Ticker = _ticker2, Quantity = -100, Date = data2.Date, Price = data2.Close });
//                }
//            }
//        }
//    }
//}