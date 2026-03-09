using System.Collections.Generic;
using ClosedXML.Excel;
using desing_patters.Strategy.Project.Entities;

namespace desing_patters.Strategy.Project.Strategies
{
    public class ExcelReportStrategy : IStrategy
    {
        private readonly string _outputPath;

        public ExcelReportStrategy(string outputPath)
        {
            _outputPath = outputPath;
        }

        public void process(IEnumerable<Sale> sales)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Ventas");

            ws.Cell(1, 1).Value = "Producto";
            ws.Cell(1, 2).Value = "Cantidad";
            ws.Cell(1, 3).Value = "Precio Unitario";
            ws.Cell(1, 4).Value = "Total";

            var headerRow = ws.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;

            int row = 2;
            foreach (var sale in sales)
            {
                ws.Cell(row, 1).Value = sale.ProductName;
                ws.Cell(row, 2).Value = sale.Quantity;
                ws.Cell(row, 3).Value = sale.Price;
                ws.Cell(row, 4).Value = sale.Total;
                row++;
            }

            ws.Columns().AdjustToContents();
            workbook.SaveAs(_outputPath);
            Console.WriteLine($"Reporte Excel generado: {_outputPath}");
        }
    }
}
