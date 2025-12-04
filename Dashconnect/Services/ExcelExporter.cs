using ClosedXML.Excel;


public class ExcelExporter
{
    public byte[] Export<T>(IEnumerable<T> data, string sheetName, Dictionary<string, Func<T, object>> columns)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add(sheetName);

        int col = 1;

        
        foreach (var header in columns.Keys)
        {
            ws.Cell(1, col).Value = header;
            col++;
        }

     
        ws.Range(1, 1, 1, columns.Count).Style.Font.Bold = true;

        
        int row = 2;
        foreach (var item in data)
        {
            col = 1;

            foreach (var selector in columns.Values)
            {
                var value = selector(item);

               
                ws.Cell(row, col).Value = value switch
                {
                    null => "",
                    int v => v,
                    double v => v,
                    decimal v => v,
                    float v => v,
                    DateTime v => v,
                    bool v => v,
                    _ => value.ToString()
                };

                col++;
            }

            row++;
        }

        
        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
