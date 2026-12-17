using ProjectGasStation.Entities;
using ProjectGasStation.Reports;

namespace ProjectGasStation
{
    public partial class FormFuelSaleReport : Form
    {
        private readonly FuelOperationsReport _fuelOperationsReport;
        private readonly IFuelRepository _fuelRepository;

        public FormFuelSaleReport(FuelOperationsReport fuelOperationsReport, IFuelRepository fuelRepository)
        {
            InitializeComponent();
            _fuelOperationsReport = fuelOperationsReport ?? throw new ArgumentNullException(nameof(fuelOperationsReport));
            _fuelRepository = fuelRepository ?? throw new ArgumentNullException(nameof(fuelRepository));
        }

        private void FormFuelSaleReport_Load(object sender, EventArgs e)
        {
            dtpDateFrom.Value = DateTime.Today.AddMonths(-1);
            dtpDateTo.Value = DateTime.Today;

            var items = new List<FuelComboItem> { new FuelComboItem(null, "Все виды топлива") };
            items.AddRange(_fuelRepository.ReadFuels()
                .OrderBy(f => f.Name)
                .Select(f => new FuelComboItem(f.Id, f.Name)));

            cmbFuel.DataSource = items;
            cmbFuel.DisplayMember = nameof(FuelComboItem.Text);
            cmbFuel.ValueMember = nameof(FuelComboItem.Id);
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
            int? fuelId = (cmbFuel.SelectedItem as FuelComboItem)?.Id;

            try
            {
                using var reportStream = _fuelOperationsReport.CreateReport(
                    new ExcelReportBuilder(),
                    dateFrom,
                    dateTo,
                    fuelId);

                using var fileStream = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write);
                reportStream.CopyTo(fileStream);

                MessageBox.Show("Отчёт по операциям успешно сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчёта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class FuelComboItem
        {
            public FuelComboItem(int? id, string text)
            {
                Id = id;
                Text = text;
            }

            public int? Id { get; }
            public string Text { get; }
        }
    }
}