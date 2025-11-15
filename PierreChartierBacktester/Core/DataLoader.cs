using PierreChartierBacktester.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PierreChartierBacktester.Core
{
    public static class DataLoader
    {
        public static List<PriceBar> LoadData(string filePath)
        {
            var priceBars = new List<PriceBar>();
            try
            {
                var lines = File.ReadAllLines(filePath);
                bool isHeader = true;
                foreach (var line in lines)
                {
                    if (isHeader)
                    {
                        isHeader = false;
                        continue;
                    }
                    var parts = line.Split(',');
                    if (parts.Length >= 2)
                    {
                        DateTime date = DateTime.Parse(parts[0]);
                        decimal close = decimal.Parse(parts[1]);
                        priceBars.Add(new PriceBar(date, close));
                    }
                }
            }
            catch (Exception ex)
            {
                // Gérer les erreurs de lecture de fichier
                Console.WriteLine(string.Format("Erreur lors du chargement du fichier {0}: {1}", filePath, ex.Message));
            }
            return priceBars.OrderBy(p => p.Date).ToList();
        }
    }
}