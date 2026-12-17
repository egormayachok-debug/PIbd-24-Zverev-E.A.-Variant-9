using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Charting;

namespace ProjectGasStation.Reports
{
    public class PdfReportBuilder : AbstractReportBuilder
    {
        private readonly Document _document;
        private readonly Section _section;

        private static readonly MigraDoc.DocumentObjectModel.Color[] Palette =
        {
            MigraDoc.DocumentObjectModel.Color.FromRgb((byte)220, (byte)50, (byte)50),
            MigraDoc.DocumentObjectModel.Color.FromRgb((byte)50, (byte)100, (byte)220),
            MigraDoc.DocumentObjectModel.Color.FromRgb((byte)50, (byte)170, (byte)80),
            MigraDoc.DocumentObjectModel.Color.FromRgb((byte)230, (byte)140, (byte)30),
            MigraDoc.DocumentObjectModel.Color.FromRgb((byte)130, (byte)70, (byte)180),
            MigraDoc.DocumentObjectModel.Color.FromRgb((byte)30, (byte)160, (byte)160),
            MigraDoc.DocumentObjectModel.Color.FromRgb((byte)140, (byte)90, (byte)50),
            MigraDoc.DocumentObjectModel.Color.FromRgb((byte)120, (byte)120, (byte)120)
        };

        public PdfReportBuilder()
        {
            _document = new Document();

            var normalStyle = _document.Styles["Normal"];
            if (normalStyle != null)
            {
                normalStyle.Font.Name = "Arial";
            }

            _section = _document.AddSection();
            _section.PageSetup.LeftMargin = Unit.FromCentimeter(1.5);
            _section.PageSetup.RightMargin = Unit.FromCentimeter(1.5);
        }

        public override AbstractReportBuilder AddHeader(string header)
        {
            var paragraph = _section.AddParagraph(header ?? string.Empty);
            paragraph.Format.Font.Name = "Arial";
            paragraph.Format.Font.Size = 16;
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Alignment = ParagraphAlignment.Center;
            paragraph.Format.SpaceAfter = 10;
            return this;
        }

        public override AbstractReportBuilder AddParagraph(string text)
        {
            var paragraph = _section.AddParagraph(text ?? string.Empty);
            paragraph.Format.Font.Name = "Arial";
            paragraph.Format.Font.Size = 12;
            paragraph.Format.SpaceAfter = 8;
            return this;
        }

        public override AbstractReportBuilder AddTable(int[] columnsWidths, List<string[]> data)
        {
            if (data == null || data.Count == 0)
                return this;

            var table = _section.AddTable();
            table.Borders.Width = 0.75;
            table.Format.Font.Name = "Arial";

            if (columnsWidths != null)
            {
                foreach (var width in columnsWidths)
                {
                    table.AddColumn(Unit.FromPoint(width));
                }
            }

            for (int r = 0; r < data.Count; r++)
            {
                var row = table.AddRow();
                if (r == 0)
                {
                    row.HeadingFormat = true;
                    row.Format.Font.Bold = true;
                    row.Shading.Color = Colors.LightGray;
                }

                for (int c = 0; c < data[r].Length; c++)
                {
                    var cell = row.Cells[c];
                    var p = cell.AddParagraph(data[r][c] ?? string.Empty);
                    p.Format.Font.Name = "Arial";
                    cell.VerticalAlignment = MigraDoc.DocumentObjectModel.Tables.VerticalAlignment.Center;
                }
            }

            _section.AddParagraph().Format.SpaceAfter = 8;
            return this;
        }

        public override AbstractReportBuilder AddPieChart(string title, Dictionary<string, double> values)
        {
            if (values == null || values.Count == 0)
                return this;

            var orderedValues = values
                .Where(kv => kv.Value > 0)
                .OrderByDescending(kv => kv.Value)
                .ToList();

            if (orderedValues.Count == 0)
                return this;

            var total = orderedValues.Sum(kv => kv.Value);

            var titleParagraph = _section.AddParagraph(title ?? string.Empty);
            titleParagraph.Format.Font.Name = "Arial";
            titleParagraph.Format.Font.Size = 13;
            titleParagraph.Format.Font.Bold = true;
            titleParagraph.Format.SpaceBefore = 8;
            titleParagraph.Format.SpaceAfter = 4;

            var chart = _section.AddChart(MigraDoc.DocumentObjectModel.Shapes.Charts.ChartType.Pie2D);
            chart.Left = ShapePosition.Center;
            chart.Width = Unit.FromCentimeter(12);
            chart.Height = Unit.FromCentimeter(8);

            chart.XAxis.MajorTickMark = MigraDoc.DocumentObjectModel.Shapes.Charts.TickMarkType.None;
            chart.XAxis.HasMajorGridlines = false;
            chart.YAxis.HasMajorGridlines = false;

            chart.RightArea.AddParagraph("").Format.Font.Name = "Arial";

            var series = chart.SeriesCollection.AddSeries();

            for (int i = 0; i < orderedValues.Count; i++)
            {
                var point = series.Add(orderedValues[i].Value);
                point.FillFormat.Color = Palette[i % Palette.Length];
                point.LineFormat.Color = Palette[i % Palette.Length];
                point.LineFormat.Width = 0.5;
            }

            var xValues = chart.XValues.AddXSeries();
            xValues.Add(orderedValues.Select(kv => kv.Key).ToArray());

            series.HasDataLabel = true;
            series.DataLabel.Type = MigraDoc.DocumentObjectModel.Shapes.Charts.DataLabelType.Percent;
            series.DataLabel.Font.Name = "Arial";
            series.DataLabel.Font.Size = 9;

            AddColorLegend(orderedValues, total);

            _section.AddParagraph().Format.SpaceAfter = 8;
            return this;
        }

        private void AddColorLegend(List<KeyValuePair<string, double>> orderedValues, double total)
        {
            var legendTitle = _section.AddParagraph("Легенда");
            legendTitle.Format.Font.Name = "Arial";
            legendTitle.Format.Font.Size = 11;
            legendTitle.Format.Font.Bold = true;
            legendTitle.Format.SpaceBefore = 4;
            legendTitle.Format.SpaceAfter = 2;

            var table = _section.AddTable();
            table.Borders.Width = 0.25;
            table.Format.Font.Name = "Arial";
            table.AddColumn(Unit.FromCentimeter(1.0));
            table.AddColumn(Unit.FromCentimeter(10.0));

            for (int i = 0; i < orderedValues.Count; i++)
            {
                var kvp = orderedValues[i];
                var color = Palette[i % Palette.Length];

                var row = table.AddRow();

                var colorCell = row.Cells[0];
                colorCell.Shading.Color = color;
                colorCell.AddParagraph(" ").Format.Font.Size = 8;
                colorCell.VerticalAlignment = MigraDoc.DocumentObjectModel.Tables.VerticalAlignment.Center;

                var percent = total > 0 ? kvp.Value / total * 100.0 : 0;
                var textCell = row.Cells[1];
                var p = textCell.AddParagraph($"{kvp.Key}: {kvp.Value:F0} л ({percent:F1}%)");
                p.Format.Font.Name = "Arial";
                p.Format.Font.Size = 10;
                p.Format.LeftIndent = Unit.FromPoint(4);
                textCell.VerticalAlignment = MigraDoc.DocumentObjectModel.Tables.VerticalAlignment.Center;
            }
        }

        public override Stream GetStream()
        {
            var renderer = new PdfDocumentRenderer(true)
            {
                Document = _document
            };
            renderer.RenderDocument();

            var stream = new MemoryStream();
            renderer.PdfDocument.Save(stream, false);
            stream.Position = 0;
            return stream;
        }
    }
}