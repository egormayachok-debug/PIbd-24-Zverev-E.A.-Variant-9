using ProjectGasStation.Reports;

namespace ProjectGasStation
{
    public partial class FormFuelSaleReport : Form
    {
        private readonly FuelOperationsReport _fuelOperationsReport;

        public FormFuelSaleReport(FuelOperationsReport fuelOperationsReport)
        {
            InitializeComponent();
            _fuelOperationsReport = fuelOperationsReport ?? throw new ArgumentNullException(nameof(fuelOperationsReport));
        }

        private void FormFuelSaleReport_Load(object sender, EventArgs e)
        {
            dtpDateFrom.Value = DateTime.Today.AddMonths(-1);
            dtpDateTo.Value = DateTime.Today;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (dtpDateFrom.Value.Date > dtpDateTo.Value.Date)
            {
                MessageBox.Show("Дата начала не может быть больше даты окончания.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = $"Отчет_операции_топливо_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            DateTime dateFrom = dtpDateFrom.Value.Date.ToUniversalTime();
            DateTime dateTo = dtpDateTo.Value.Date.AddDays(1).AddTicks(-1).ToUniversalTime();

            try
            {
                using var reportStream = _fuelOperationsReport.CreateReport(
                    new ExcelReportBuilder(),
                    dateFrom,
                    dateTo);

                using var fileStream = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write);
                reportStream.CopyTo(fileStream);

                MessageBox.Show("Отчёт по операциям успешно сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчёта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}