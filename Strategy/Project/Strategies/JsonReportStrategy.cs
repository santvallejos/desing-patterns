using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using desing_patters.Strategy.Project.Entities;

namespace desing_patters.Strategy.Project.Strategies
{
    public class JsonReportStrategy : IStrategy
    {
        private readonly string _outputPath;

        public JsonReportStrategy(string outputPath)
        {
            _outputPath = outputPath;
        }

        public void process(IEnumerable<Sale> sales)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(sales, options);
            File.WriteAllText(_outputPath, json);
            Console.WriteLine($"Reporte JSON generado: {_outputPath}");
        }
    }
}
