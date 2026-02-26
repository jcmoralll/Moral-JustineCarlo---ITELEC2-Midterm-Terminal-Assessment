using System;
using System.Collections.Generic; 
using EcoSmartWaste.Models;
using EcoSmartWaste.Services;
using EcoSmartWaste.Interfaces;

namespace EcoSmartWaste
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Processing Smart Waste System\n");

            ILogger logger = new ConsoleLogger();

            TruckDispatchService truckService = new TruckDispatchService();
            AnalyticsService analyticsService = new AnalyticsService();
            ReportService reportService = new ReportService();

            List<WasteBin> bins = new List<WasteBin>
            {
                new RecyclableBin("R-101", "City", logger),
                new HazardousBin("H-202", "Industrial Zone", logger),
                new OrganicBin("O-303", "Barangays", logger)
            };

            // SUBSCRIBERS using += operator (Event-Driven requirement)
            foreach (var bin in bins) // LOOP applied here
            {
                bin.BinFull += truckService.OnBinFull;
                bin.BinFull += analyticsService.OnBinFull;
            }

            Random random = new Random();

            // LOOP to simulate sensor adding waste
            for (int i = 0; i < 5; i++)
            {
                foreach (var bin in bins) // LOOP applied
                {
                    double randomWeight = random.Next(10, 20);
                    bin.AddWaste(randomWeight);
                }

                Console.WriteLine();
            }

            Console.WriteLine("\n--- BIN REPORT ---");

            foreach (var bin in bins)
            {
                reportService.PrintImpact(bin);
            }

            Console.ReadLine();
        }
    }
}