using ProjectGasStation.Reports;

namespace ProjectGasStation
{
    public partial class FormDictionaryReport : Form
    {
        private readonly DictionaryReport _dictionaryReport;

        public FormDictionaryReport(DictionaryReport dictionaryReport)
        {
            InitializeComponent();
            _dictionaryReport = dictionaryReport ?? throw new ArgumentNullException(nameof(dictionaryReport));
        }

        private void FormDictionaryReport_Load(object sender, EventArgs e)
        {
            clbDictionaries.Items.Clear();
            clbDictionaries.Items.Add("Топливо", isChecked: true);
            clbDictionaries.Items.Add("Продавцы", isChecked: true);
            clbDictionaries.Items.Add("Поставщики", isChecked: true);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            var selected = clbDictionaries.CheckedItems
                .OfType<string>()
                .ToList();

            if (selected.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один справочник.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Word Document (*.docx)|*.docx",
                FileName = $"Справочники_{DateTime.Now:yyyyMMdd_HHmm}.docx"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                using var reportStream = _dictionaryReport.CreateReport(new WordReportBuilder(), selected);
                using var fileStream = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write);
                reportStream.CopyTo(fileStream);

                MessageBox.Show("Отчёт по справочникам успешно сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчёта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}