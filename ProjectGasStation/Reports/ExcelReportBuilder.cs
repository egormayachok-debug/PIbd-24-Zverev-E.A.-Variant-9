using System.Globalization;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ProjectGasStation.Reports
{
    public class ExcelReportBuilder : AbstractReportBuilder
    {
        private readonly MemoryStream _stream;
        private readonly SpreadsheetDocument _doc;
        private readonly Worksheet _worksheet;
        private uint _rowIndex = 1;

        public ExcelReportBuilder()
        {
            _stream = new MemoryStream();
            _doc = SpreadsheetDocument.Create(_stream, SpreadsheetDocumentType.Workbook);

            var workbookPart = _doc.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = GenerateStylesheet();
            stylesPart.Stylesheet.Save();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            _worksheet = new Worksheet(new SheetData());
            worksheetPart.Worksheet = _worksheet;

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });
        }

        private Stylesheet GenerateStylesheet()
        {
            var fonts = new Fonts(
                new DocumentFormat.OpenXml.Spreadsheet.Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
                new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Calibri" }),
                new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" })
            );

            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
                new Fill(new PatternFill(new ForegroundColor { Rgb = new HexBinaryValue("FFD9E1F2") })
                {
                    PatternType = PatternValues.Solid
                })
            );

            var borders = new Borders(
                new Border(),
                new Border(
                    new LeftBorder { Style = BorderStyleValues.Thin },
                    new RightBorder { Style = BorderStyleValues.Thin },
                    new TopBorder { Style = BorderStyleValues.Thin },
                    new BottomBorder { Style = BorderStyleValues.Thin }
                )
            );

            var cellFormats = new CellFormats(
                new CellFormat { FontId = 0, FillId = 0, BorderId = 0 },
                new CellFormat
                {
                    FontId = 1,
                    FillId = 0,
                    BorderId = 0,
                    Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center }
                },
                new CellFormat
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 1,
                    Alignment = new Alignment { WrapText = true }
                },
                new CellFormat
                {
                    FontId = 2,
                    FillId = 2,
                    BorderId = 1,
                    Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, WrapText = true }
                },
                new CellFormat
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 1,
                    Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Right, WrapText = true }
                }
            );

            return new Stylesheet(fonts, fills, borders, cellFormats);
        }

        private uint GetStyleIndex(ExcelStyleInfoType styleInfo) => styleInfo switch
        {
            ExcelStyleInfoType.Title => 1,
            ExcelStyleInfoType.TextWithBorder => 2,
            ExcelStyleInfoType.TextWithBorderBold => 3,
            ExcelStyleInfoType.Number => 4,
            _ => 0
        };

        private static bool TryParseDecimal(string rawText, out decimal result)
        {
            string cleaned = (rawText ?? string.Empty).Replace(" ", "").Replace("\u00A0", "");

            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.CurrentCulture, out result))
                return true;

            return decimal.TryParse(
                cleaned.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out result
            );
        }

        private string GetColumnName(int columnIndex)
        {
            int dividend = columnIndex + 1;
            string columnName = string.Empty;
            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }

        private void InsertCellInWorksheet(ExcelCellParameters cellParams)
        {
            var sheetData = _worksheet.GetFirstChild<SheetData>()!;
            Row? row = sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex! == cellParams.RowIndex);
            if (row == null)
            {
                row = new Row { RowIndex = cellParams.RowIndex };
                sheetData.Append(row);
            }

            string rawText = cellParams.Text ?? string.Empty;
            decimal numericValue = 0;
            bool parsedNumber = cellParams.StyleInfo == ExcelStyleInfoType.Number
                && TryParseDecimal(rawText, out numericValue);

            var cell = new Cell
            {
                CellReference = cellParams.CellReference,
                StyleIndex = GetStyleIndex(parsedNumber ? ExcelStyleInfoType.Number : cellParams.StyleInfo)
            };

            if (parsedNumber)
            {
                cell.DataType = CellValues.Number;
                cell.CellValue = new CellValue(numericValue.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                cell.DataType = CellValues.String;
                cell.CellValue = new CellValue(rawText);
            }

            row.Append(cell);
        }

        private void MergeCells(string cell1Name, string cell2Name)
        {
            MergeCells mergeCells;
            if (_worksheet.Elements<MergeCells>().Any())
                mergeCells = _worksheet.Elements<MergeCells>().First();
            else
            {
                mergeCells = new MergeCells();
                _worksheet.InsertAfter(mergeCells, _worksheet.Elements<SheetData>().First());
            }
            mergeCells.Append(new MergeCell { Reference = new StringValue($"{cell1Name}:{cell2Name}") });
        }

        public override AbstractReportBuilder AddHeader(string header)
        {
            InsertCellInWorksheet(new ExcelCellParameters
            {
                Worksheet = _worksheet,
                ColumnName = "A",
                RowIndex = _rowIndex,
                Text = header ?? string.Empty,
                StyleInfo = ExcelStyleInfoType.Title
            });
            MergeCells($"A{_rowIndex}", $"F{_rowIndex}");
            _rowIndex++;
            return this;
        }

        public override AbstractReportBuilder AddParagraph(string text)
        {
            InsertCellInWorksheet(new ExcelCellParameters
            {
                Worksheet = _worksheet,
                ColumnName = "A",
                RowIndex = _rowIndex,
                Text = text ?? string.Empty,
                StyleInfo = ExcelStyleInfoType.Text
            });
            MergeCells($"A{_rowIndex}", $"F{_rowIndex}");
            _rowIndex++;
            return this;
        }

        public override AbstractReportBuilder AddTable(int[] columnsWidths, List<string[]> data)
        {
            
            return AddTable(columnsWidths, data, hasTotalRow: data != null && data.Count > 1);
        }

        public AbstractReportBuilder AddTable(int[] columnsWidths, List<string[]> data, bool hasTotalRow)
        {
            if (data == null || data.Count == 0)
                return this;

            if (columnsWidths == null || columnsWidths.Length == 0)
                throw new ArgumentException("Не заданы ширины столбцов таблицы.", nameof(columnsWidths));

            if (data.Any(row => row == null || row.Length != columnsWidths.Length))
                throw new ArgumentException("Количество столбцов в строках таблицы не совпадает с количеством заданных ширин.", nameof(data));

            var columns = _worksheet.GetFirstChild<Columns>();
            if (columns == null)
            {
                columns = new Columns();
                _worksheet.InsertBefore(columns, _worksheet.GetFirstChild<SheetData>());
            }

            
            var columnDefs = columnsWidths
                .Select((width, index) => new { Min = (uint)(index + 1), Width = width })
                .ToList();

            foreach (var def in columnDefs)
            {
                columns.Append(new Column
                {
                    Min = def.Min,
                    Max = def.Min,
                    Width = def.Width / 6.0,
                    CustomWidth = true
                });
            }

            
            var headerRow = data.First();
            var totalRow = hasTotalRow ? data.Last() : null;
            var bodyRows = hasTotalRow
                ? data.Skip(1).Take(data.Count - 2).ToList()
                : data.Skip(1).ToList();

            
            WriteRow(headerRow, isHeader: true, isTotal: false);

            
            foreach (var row in bodyRows)
            {
                WriteRow(row, isHeader: false, isTotal: false);
            }

            
            if (totalRow != null)
            {
                WriteRow(totalRow, isHeader: false, isTotal: true);
            }

            _rowIndex++;
            return this;
        }

        private void WriteRow(string[] row, bool isHeader, bool isTotal)
        {
            
            var cells = row
                .Select((cellText, c) => new { cellText, c })
                .ToList();

            foreach (var cellInfo in cells)
            {
                string cellText = cellInfo.cellText ?? string.Empty;
                bool isNumeric = !isHeader && !isTotal && TryParseDecimal(cellText, out _);

                var style = (isHeader || isTotal)
                    ? ExcelStyleInfoType.TextWithBorderBold
                    : (isNumeric ? ExcelStyleInfoType.Number : ExcelStyleInfoType.TextWithBorder);

                InsertCellInWorksheet(new ExcelCellParameters
                {
                    Worksheet = _worksheet,
                    ColumnName = GetColumnName(cellInfo.c),
                    RowIndex = _rowIndex,
                    Text = cellText,
                    StyleInfo = style
                });
            }

            _rowIndex++;
        }

        public override Stream GetStream()
        {
            _doc.WorkbookPart!.Workbook.Save();
            _doc.Dispose();
            _stream.Position = 0;
            return _stream;
        }
    }
}