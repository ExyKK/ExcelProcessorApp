using System.Diagnostics;
using System.Text;

namespace ExcelProcessorApp
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            return Run(args);
        }

        internal static int Run(string[] args)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            if (!TryParseArgs(args, out string filePath, out string error))
            {
                Console.Error.WriteLine(error);
                return 2;
            }

            var stopwatch = Stopwatch.StartNew();

            try
            {
                var stats = ExcelFileAnalyzer.Analyze(filePath);
                stopwatch.Stop();

                PrintResult(filePath, stats, stopwatch.Elapsed);
                return 0;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.Error.WriteLine($"Файл недоступен: {ex.Message}");
                return 1;
            }
            catch (IOException ex)
            {
                Console.Error.WriteLine($"Ошибка чтения: {ex.Message}");
                return 1;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Непредвиденная ошибка: {ex.Message}");
                return 1;
            }
        }

        private static bool TryParseArgs(string[] args, out string filePath, out string error)
        {
            filePath = "";
            error = "";
            var supportedExtensions = new HashSet<string>
            {
                ".xls",
                ".xlsx",
                ".xlsb"
            };

            if (args.Length != 1)
            {
                error = "Ожидается один аргумент: путь к Excel-файлу";
                return false;
            }

            filePath = args[0].Trim('"');

            if (string.IsNullOrWhiteSpace(filePath))
            {
                error = "Пустой путь к файлу";
                return false;
            }

            if (!File.Exists(filePath))
            {
                error = $"Файл не найден: {filePath}";
                return false;
            }

            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            if (!supportedExtensions.Contains(extension))
            {
                error = $"Расширение файла '{extension}' не поддерживается";
                return false;
            }

            return true;
        }

        private static void PrintResult(string filePath, List<WorksheetStats> sheets, TimeSpan elapsed)
        {
            var totalRows = 0;
            var totalColumnsAcrossSheets = 0;
            var maxColumnsOnSingleSheet = 0;
            var lastRowWithData = 0;

            Console.WriteLine($"Файл: {filePath}\nЛистов: {sheets.Count}\n");

            foreach (var sheet in sheets)
            {
                totalRows += sheet.RowCount;
                totalColumnsAcrossSheets += sheet.ColumnCount;
                maxColumnsOnSingleSheet = Math.Max(maxColumnsOnSingleSheet, sheet.ColumnCount);
                lastRowWithData = Math.Max(lastRowWithData, sheet.LastRowWithData);

                Console.WriteLine($"""
                    [{sheet.Name}]
                    Всего строк:                     {sheet.RowCount}
                    Всего столбцов:                  {sheet.ColumnCount}
                    Номер последней непустой строки: {sheet.LastRowWithData}

                    """);
            }

            Console.WriteLine($"""
                Итого по файлу:

                Всего строк:                     {totalRows}
                Суммарно столбцов по листам:     {totalColumnsAcrossSheets}
                Максимум столбцов на листе:      {maxColumnsOnSingleSheet}
                Номер последней непустой строки: {lastRowWithData}

                Время обработки:                 {elapsed.TotalMilliseconds:N0} мс
                """);
        }
    }
}
