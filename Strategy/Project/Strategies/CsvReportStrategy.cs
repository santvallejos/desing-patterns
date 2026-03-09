using System.Collections.Generic;
using System.IO;
using System.Text;
using desing_patters.Strategy.Project.Entities;

namespace desing_patters.Strategy.Project.Strategies
{
    public class CsvReportStrategy : IStrategy
    {
        private readonly string _outputPath;

        public CsvReportStrategy(string outputPath)
        {
            _outputPath = outputPath;
        }

        public void process(IEnumerable<Sale> sales)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Producto,Cantidad,Precio Unitario,Total");
            foreach (var sale in sales)
                sb.AppendLine($"{sale.ProductName},{sale.Quantity},{sale.Price},{sale.Total}");

            File.WriteAllText(_outputPath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"Reporte CSV generado: {_outputPath}");
        }
    }
}
