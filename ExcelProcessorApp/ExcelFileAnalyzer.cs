using ExcelDataReader;
using System.Text;

namespace ExcelProcessorApp
{
    internal static class ExcelFileAnalyzer
    {
        internal static List<WorksheetStats> Analyze(string filePath)
        {
            var sheets = new List<WorksheetStats>();

            using var stream = File.Open(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite);

            using var reader = ExcelReaderFactory.CreateReader(
                stream,
                new ExcelReaderConfiguration
                {
                    FallbackEncoding = Encoding.GetEncoding(1252),
                    SinglePassMode = true,
                });

            do
            {
                var sheetInfo = AnalyzeCurrentSheet(reader);
                sheets.Add(sheetInfo);
            }
            while (reader.NextResult());

            return sheets;
        }

        private static WorksheetStats AnalyzeCurrentSheet(IExcelDataReader reader)
        {
            var sheetName = string.IsNullOrWhiteSpace(reader.Name) ? "<Без названия>" : reader.Name;
            var rowCount = 0;
            var columnCount = 0;
            var lastRowWithData = 0;

            while (reader.Read())
            {
                rowCount++;

                var columnsInCurrentRow = reader.FieldCount;
                columnCount = Math.Max(columnCount, columnsInCurrentRow);

                for (int i = 0; i < columnsInCurrentRow; i++)
                {
                    if (HasData(reader.GetValue(i)))
                    {
                        lastRowWithData = rowCount;
                        break;
                    }
                }
            }

            return new WorksheetStats(sheetName, rowCount, columnCount, lastRowWithData);
        }

        private static bool HasData(object? value)
        {
            return value switch
            {
                null => false,
                DBNull => false,
                string text => !string.IsNullOrWhiteSpace(text),
                _ => true
            };
        }
    }
}
