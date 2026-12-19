using ClosedXML.Excel;
using EduShopSeleniumTests.Helpers;

namespace EduShopSeleniumTests.Helpers;

public static class ExcelHelper
{
    public static IEnumerable<object[]> ReadSheetRows(string sheetName, int expectedColumns)
    {
        if (!File.Exists(GlobalConstants.ExcelFilePath))
        {
            throw new FileNotFoundException($"Excel test data file not found: {GlobalConstants.ExcelFilePath}");
        }

        using var workbook = new XLWorkbook(GlobalConstants.ExcelFilePath);
        var worksheet = workbook.Worksheet(sheetName);
        var rows = new List<object[]>();

        var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;
        for (int r = 2; r <= lastRow; r++)
        {
            var firstCell = worksheet.Cell(r, 1).GetString().Trim();
            if (string.IsNullOrWhiteSpace(firstCell)) continue;

            var values = new object[expectedColumns];
            for (int c = 1; c <= expectedColumns; c++)
            {
                values[c - 1] = worksheet.Cell(r, c).GetString().Trim();
            }
            rows.Add(values);
        }

        return rows;
    }
}
