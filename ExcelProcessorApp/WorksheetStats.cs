namespace ExcelProcessorApp
{
    internal sealed record WorksheetStats(
        string Name,
        int RowCount,
        int ColumnCount,
        int LastRowWithData);
}
