namespace ProjectGasStation.Reports
{
    public abstract class AbstractReportBuilder
    {
        public abstract AbstractReportBuilder AddHeader(string header);
        public abstract AbstractReportBuilder AddParagraph(string text);
        public abstract AbstractReportBuilder AddTable(int[] columnsWidths, List<string[]> data);

        
        public virtual AbstractReportBuilder AddPieChart(string title, Dictionary<string, double> values) => this;
        public abstract Stream GetStream();
    }
}