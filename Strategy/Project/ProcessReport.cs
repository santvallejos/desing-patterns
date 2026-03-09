using desing_patters.Strategy.Project.Entities;
using desing_patters.Strategy.Project.Strategies;
using System;
using System.Collections.Generic;
using System.IO;

namespace desing_patters.Strategy.Project
{
    public class ProcessReport
    {
        private readonly List<Sale> _sales = new();
        private readonly Context _context = new();
        private readonly string _reportsFolder = Path.Combine(
            Directory.GetCurrentDirectory(), "Strategy", "Project", "Reports");

        public void AddSale()
        {
            Console.Write("\nIngrese el nombre del producto: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Ingrese la cantidad: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
                return;
            }

            Console.Write("Ingrese el precio unitario: ");
            if (!double.TryParse(Console.ReadLine(), out double price) || price < 0)
            {
                Console.WriteLine("Precio inválido.");
                return;
            }

            _sales.Add(new Sale { ProductName = name, Quantity = quantity, Price = price });
            Console.WriteLine($"Producto '{name}' agregado. Total de productos: {_sales.Count}");
        }

        public void ShowSales()
        {
            if (_sales.Count == 0) { Console.WriteLine("No hay ventas registradas."); return; }

            Console.WriteLine($"\n{"Producto",-20} {"Cantidad",10} {"Precio",14} {"Total",14}");
            Console.WriteLine(new string('-', 60));
            foreach (var s in _sales)
                Console.WriteLine($"{s.ProductName,-20} {s.Quantity,10} {s.Price,14:F2} {s.Total,14:F2}");
            Console.WriteLine(new string('-', 60));
        }

        public void ExecuteReport()
        {
            if (_sales.Count == 0) { Console.WriteLine("Agregue ventas antes de generar un reporte."); return; }

            Console.WriteLine("\nSeleccione el formato del reporte:");
            Console.WriteLine("1. CSV");
            Console.WriteLine("2. JSON");
            Console.WriteLine("3. Tabla (Excel .xlsx)");
            Console.Write("Opción: ");

            Directory.CreateDirectory(_reportsFolder);
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            IStrategy? strategy = Console.ReadLine() switch
            {
                "1" => new CsvReportStrategy(Path.Combine(_reportsFolder, $"reporte_{timestamp}.csv")),
                "2" => new JsonReportStrategy(Path.Combine(_reportsFolder, $"reporte_{timestamp}.json")),
                "3" => new ExcelReportStrategy(Path.Combine(_reportsFolder, $"reporte_{timestamp}.xlsx")),
                _   => null
            };

            if (strategy is null) { Console.WriteLine("Opción inválida."); return; }

            _context.setStrategy(strategy);
            _context.execute(_sales);
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== Procesador de Ventas (Strategy) ===");
                Console.WriteLine("1. Agregar venta");
                Console.WriteLine("2. Ver ventas");
                Console.WriteLine("3. Generar reporte");
                Console.WriteLine("4. Volver al menú principal");
                Console.Write("Opción: ");

                switch (Console.ReadLine())
                {
                    case "1": AddSale(); break;
                    case "2": ShowSales(); break;
                    case "3": ExecuteReport(); break;
                    case "4": running = false; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            }
        }
    }
}
