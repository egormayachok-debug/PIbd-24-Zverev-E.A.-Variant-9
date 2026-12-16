using DocumentFormat.OpenXml.Spreadsheet;

namespace ProjectGasStation.Reports
{
    public class ExcelCellParameters
    {
        public Worksheet Worksheet { get; set; } = null!;
        public string ColumnName { get; set; } = string.Empty;
        public uint RowIndex { get; set; }
        public string Text { get; set; } = string.Empty;
        public string CellReference => $"{ColumnName}{RowIndex}";
        public ExcelStyleInfoType StyleInfo { get; set; }
    }

    public enum ExcelStyleInfoType
    {
        Title,
        Text,
        Number,
        TextWithBorder,
        TextWithBorderBold
    }
}