using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ProjectGasStation.Reports
{
    public class WordReportBuilder : AbstractReportBuilder
    {
        private readonly MemoryStream _stream;
        private readonly WordprocessingDocument _doc;
        private readonly Body _body;

        private const int PageWidthDxa = 11906;
        private const int MarginLeftDxa = 1134;
        private const int MarginRightDxa = 1134;

        public WordReportBuilder()
        {
            _stream = new MemoryStream();
            _doc = WordprocessingDocument.Create(_stream, WordprocessingDocumentType.Document);
            var mainPart = _doc.AddMainDocumentPart();
            mainPart.Document = new Document();

            var body = mainPart.Document.AppendChild(new Body());
            _body = body;

            var sectionProperties = new SectionProperties(
                new PageSize
                {
                    Width = (uint)PageWidthDxa,
                    Height = 16838U,
                    Orient = PageOrientationValues.Portrait
                },
                new PageMargin
                {
                    Top = 1134,
                    Bottom = 1134,
                    Left = (uint)MarginLeftDxa,
                    Right = (uint)MarginRightDxa,
                    Header = 708U,
                    Footer = 708U,
                    Gutter = 0U
                }
            );

            _body.AppendChild(sectionProperties);
        }

        public override AbstractReportBuilder AddHeader(string header)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var pPr = paragraph.AppendChild(new ParagraphProperties());
            pPr.AppendChild(new Justification { Val = JustificationValues.Center });

            var run = paragraph.AppendChild(new Run());
            var rPr = run.AppendChild(new RunProperties());
            rPr.AppendChild(new Bold());
            rPr.AppendChild(new FontSize { Val = "32" });
            run.AppendChild(new Text(header ?? string.Empty));

            return this;
        }

        public override AbstractReportBuilder AddParagraph(string text)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());
            var rPr = run.AppendChild(new RunProperties());
            rPr.AppendChild(new FontSize { Val = "24" });
            run.AppendChild(new Text(text ?? string.Empty));

            return this;
        }

        public override AbstractReportBuilder AddTable(int[] columnsWidths, List<string[]> data)
        {
            if (data == null || data.Count == 0)
                return this;

            if (columnsWidths == null || columnsWidths.Length == 0)
                throw new ArgumentException("Не заданы ширины столбцов таблицы.", nameof(columnsWidths));

            if (data.Any(row => row == null || row.Length != columnsWidths.Length))
                throw new ArgumentException("Количество столбцов в строках таблицы не совпадает с количеством заданных ширин.", nameof(data));

            var availableWidthDxa = PageWidthDxa - MarginLeftDxa - MarginRightDxa;

            var scaledWidths = ScaleWidthsToTotal(columnsWidths, availableWidthDxa);

            var headerRow = data.First();
            var bodyRows = data.Skip(1).ToList();

            var table = new Table();

            var tblPr = new TableProperties(
                new TableWidth
                {
                    Width = availableWidthDxa.ToString(),
                    Type = TableWidthUnitValues.Dxa
                },
                new TableLayout { Type = TableLayoutValues.Fixed },
                new TableCellMarginDefault(
                    new TopMargin { Width = "60", Type = TableWidthUnitValues.Dxa },
                    new BottomMargin { Width = "60", Type = TableWidthUnitValues.Dxa },
                    new LeftMargin { Width = "100", Type = TableWidthUnitValues.Dxa },
                    new RightMargin { Width = "100", Type = TableWidthUnitValues.Dxa }
                ),
                new TableBorders(
                    new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                    new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                    new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                    new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                    new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                    new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 }
                )
            );
            table.AppendChild(tblPr);

            var grid = new TableGrid();
            foreach (var width in scaledWidths)
            {
                grid.Append(new GridColumn { Width = width.ToString() });
            }
            table.AppendChild(grid);

            var allRows = new[] { headerRow }
                .Concat(bodyRows)
                .ToList();

            for (int r = 0; r < allRows.Count; r++)
            {
                bool isHeader = r == 0;
                var tr = new TableRow();

                var cells = allRows[r]
                    .Select((cellText, c) => new { cellText, c })
                    .ToList();

                foreach (var cellInfo in cells)
                {
                    var tc = new TableCell();

                    var tcPr = new TableCellProperties(
                        new TableCellWidth
                        {
                            Type = TableWidthUnitValues.Dxa,
                            Width = scaledWidths[cellInfo.c].ToString()
                        },
                        new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
                    );
                    tc.Append(tcPr);

                    var paragraph = new Paragraph();
                    var run = new Run();
                    var rPr = new RunProperties();
                    rPr.Append(new FontSize { Val = "22" });
                    if (isHeader)
                    {
                        rPr.Append(new Bold());
                    }
                    run.Append(rPr);
                    run.Append(new Text(cellInfo.cellText ?? string.Empty));
                    paragraph.Append(run);

                    tc.Append(paragraph);
                    tr.Append(tc);
                }

                table.Append(tr);
            }

            _body.Append(table);
            _body.Append(new Paragraph());
            return this;
        }

        private static int[] ScaleWidthsToTotal(int[] columnsWidths, int totalWidthDxa)
        {
            var sum = columnsWidths.Sum();
            if (sum <= 0)
            {
                return Enumerable.Repeat(totalWidthDxa / columnsWidths.Length, columnsWidths.Length).ToArray();
            }

            var scaled = new int[columnsWidths.Length];
            int accumulated = 0;

            for (int i = 0; i < columnsWidths.Length; i++)
            {
                if (i == columnsWidths.Length - 1)
                {
                    scaled[i] = totalWidthDxa - accumulated;
                }
                else
                {
                    scaled[i] = (int)Math.Round((double)columnsWidths[i] / sum * totalWidthDxa);
                    accumulated += scaled[i];
                }
            }

            return scaled;
        }

        public override Stream GetStream()
        {
            _doc.MainDocumentPart!.Document.Save();
            _doc.Dispose();
            _stream.Position = 0;
            return _stream;
        }
    }
}