using System;
using System.Linq;
using System.Windows.Forms;
using ProjectGasStation.Entities;

namespace ProjectGasStation
{
    public partial class FormFuelSupplies : Form
    {
        private readonly IFuelSupplyRepository _fuelSupplyRepository;
        private readonly IFuelRepository _fuelRepository;
        private readonly ISupplierRepository _supplierRepository;

        public FormFuelSupplies(
            IFuelSupplyRepository fuelSupplyRepository,
            IFuelRepository fuelRepository,
            ISupplierRepository supplierRepository)
        {
            InitializeComponent();
            _fuelSupplyRepository = fuelSupplyRepository;
            _fuelRepository = fuelRepository;
            _supplierRepository = supplierRepository;
            LoadData();
        }

        private void FormFuelSupplies_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                int? selectedId = null;
                if (dataGridViewSupplies.CurrentRow?.DataBoundItem is FuelSupply currentSupply)
                {
                    selectedId = currentSupply.Id;
                }

                dataGridViewSupplies.DataSource = null;
                dataGridViewSupplies.DataSource = _fuelSupplyRepository.ReadFuelSupplies();

                if (selectedId.HasValue)
                {
                    foreach (DataGridViewRow row in dataGridViewSupplies.Rows)
                    {
                        if (row.DataBoundItem is FuelSupply supply && supply.Id == selectedId.Value)
                        {
                            row.Selected = true;
                            dataGridViewSupplies.CurrentCell = row.Cells
                                .Cast<DataGridViewCell>()
                                .FirstOrDefault(c => c.Visible);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при загрузке списка поставок.\n\nПодробности: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using var editForm = new FormFuelSupplyEdit(_fuelRepository, _supplierRepository);
                if (editForm.ShowDialog(this) == DialogResult.OK && editForm.FuelSupply != null)
                {
                    _fuelSupplyRepository.CreateFuelSupply(editForm.FuelSupply);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось сохранить поставку.\n\nПодробности: {ex.Message}",
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewSupplies.SelectedRows.Count > 0 && dataGridViewSupplies.SelectedRows[0].DataBoundItem is FuelSupply selected)
            {
                var result = MessageBox.Show(
                    $"Удалить поставку №{selected.Id}?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _fuelSupplyRepository.DeleteFuelSupply(selected.Id);
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Не удалось удалить поставку.\n\nПодробности: {ex.Message}",
                            "Ошибка удаления",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите поставку для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}