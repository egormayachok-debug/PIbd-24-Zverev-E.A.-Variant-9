using ProjectGasStation.Reports;

namespace ProjectGasStation
{
    public partial class FormFuelSupplyReport : Form
    {
        private readonly FuelSupplyReport _fuelSupplyReport;
        private readonly IFuelRepository _fuelRepository;

        public FormFuelSupplyReport(
            FuelSupplyReport fuelSupplyReport,
            IFuelRepository fuelRepository)
        {
            InitializeComponent();

            _fuelSupplyReport = fuelSupplyReport ?? throw new ArgumentNullException(nameof(fuelSupplyReport));
            _fuelRepository = fuelRepository ?? throw new ArgumentNullException(nameof(fuelRepository));
        }

        private void FormFuelSupplyReport_Load(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Today;

            var fuels = _fuelRepository.ReadFuels().ToList();
            clbFuels.Items.Clear();
            foreach (var fuel in fuels)
            {
                clbFuels.Items.Add(new FuelCheckItem(fuel.Id, fuel.Name), isChecked: true);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            var selectedFuelIds = clbFuels.CheckedItems
                .OfType<FuelCheckItem>()
                .Select(x => x.Id)
                .ToList();

            if (selectedFuelIds.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один вид топлива.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "PDF Document (*.pdf)|*.pdf",
                FileName = $"Отчет_поставки_топлива_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            DateTime date = dtpDate.Value.Date;

            try
            {
                using var reportStream = _fuelSupplyReport.CreateReport(
                    new PdfReportBuilder(),
                    date,
                    selectedFuelIds);

                using var fileStream = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write);
                reportStream.CopyTo(fileStream);

                MessageBox.Show("Отчёт по поставкам успешно сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчёта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class FuelCheckItem
        {
            public FuelCheckItem(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public int Id { get; }
            public string Name { get; }

            public override string ToString() => Name;
        }
    }
}