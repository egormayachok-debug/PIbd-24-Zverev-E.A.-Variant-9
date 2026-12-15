using System;
using System.Linq;
using System.Windows.Forms;
using ProjectGasStation.Entities;

namespace ProjectGasStation
{
    public partial class FormFuels : Form
    {
        private readonly IFuelRepository _fuelRepository;

        public FormFuels(IFuelRepository fuelRepository)
        {
            InitializeComponent();
            _fuelRepository = fuelRepository;
            LoadData();
        }

        private void FormFuels_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                int? selectedId = null;
                if (dataGridViewFuels.CurrentRow?.DataBoundItem is Fuel currentFuel)
                {
                    selectedId = currentFuel.Id;
                }

                dataGridViewFuels.DataSource = null;
                dataGridViewFuels.DataSource = _fuelRepository.ReadFuels();

                if (selectedId.HasValue)
                {
                    foreach (DataGridViewRow row in dataGridViewFuels.Rows)
                    {
                        if (row.DataBoundItem is Fuel fuel && fuel.Id == selectedId.Value)
                        {
                            row.Selected = true;
                            dataGridViewFuels.CurrentCell = row.Cells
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
                    $"Ошибка при загрузке списка топлива.\n\nПодробности: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using var editForm = new FormFuelEdit();
                if (editForm.ShowDialog(this) == DialogResult.OK)
                {
                    var newFuel = editForm.Fuel;
                    if (newFuel != null)
                    {
                        _fuelRepository.CreateFuel(newFuel);
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось добавить вид топлива.\n\nПодробности: {ex.Message}",
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewFuels.SelectedRows.Count > 0)
            {
                var selectedFuel = dataGridViewFuels.SelectedRows[0].DataBoundItem as Fuel;
                if (selectedFuel != null)
                {
                    try
                    {
                        using var editForm = new FormFuelEdit(selectedFuel);
                        if (editForm.ShowDialog(this) == DialogResult.OK && editForm.Fuel != null)
                        {
                            _fuelRepository.UpdateFuel(editForm.Fuel);
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Не удалось обновить данные о топливе.\n\nПодробности: {ex.Message}",
                            "Ошибка редактирования",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewFuels.SelectedRows.Count > 0)
            {
                var selectedFuel = dataGridViewFuels.SelectedRows[0].DataBoundItem as Fuel;
                if (selectedFuel != null)
                {
                    var result = MessageBox.Show(
                        $"Удалить топливо '{selectedFuel.Name}'?",
                        "Подтверждение",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            _fuelRepository.DeleteFuel(selectedFuel.Id);
                            LoadData();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                $"Не удалось удалить топливо. Возможно, оно используется в продажах или поставках.\n\nПодробности: {ex.Message}",
                                "Ошибка удаления",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}