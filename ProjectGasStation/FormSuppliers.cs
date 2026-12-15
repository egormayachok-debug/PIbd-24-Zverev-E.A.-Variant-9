using System;
using System.Linq;
using System.Windows.Forms;
using ProjectGasStation.Entities;

namespace ProjectGasStation
{
    public partial class FormSuppliers : Form
    {
        private readonly ISupplierRepository _supplierRepository;

        public FormSuppliers(ISupplierRepository supplierRepository)
        {
            InitializeComponent();
            _supplierRepository = supplierRepository;
            LoadData();
        }

        private void FormSuppliers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                int? selectedId = null;
                if (dataGridViewSuppliers.CurrentRow?.DataBoundItem is Supplier currentSupplier)
                {
                    selectedId = currentSupplier.Id;
                }

                dataGridViewSuppliers.DataSource = null;
                dataGridViewSuppliers.DataSource = _supplierRepository.ReadSuppliers();

                if (selectedId.HasValue)
                {
                    foreach (DataGridViewRow row in dataGridViewSuppliers.Rows)
                    {
                        if (row.DataBoundItem is Supplier supplier && supplier.Id == selectedId.Value)
                        {
                            row.Selected = true;
                            dataGridViewSuppliers.CurrentCell = row.Cells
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
                    $"Ошибка при загрузке списка поставщиков.\n\nПодробности: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using var editForm = new FormSupplierEdit();
                if (editForm.ShowDialog(this) == DialogResult.OK)
                {
                    var newSupplier = editForm.Supplier;
                    if (newSupplier != null)
                    {
                        _supplierRepository.CreateSupplier(newSupplier);
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось добавить поставщика.\n\nПодробности: {ex.Message}",
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers.SelectedRows.Count > 0)
            {
                var selected = dataGridViewSuppliers.SelectedRows[0].DataBoundItem as Supplier;
                if (selected != null)
                {
                    try
                    {
                        using var editForm = new FormSupplierEdit(selected);
                        if (editForm.ShowDialog(this) == DialogResult.OK && editForm.Supplier != null)
                        {
                            _supplierRepository.UpdateSupplier(editForm.Supplier);
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Не удалось обновить данные поставщика.",
                            "Ошибка редактирования",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers.SelectedRows.Count > 0)
            {
                var selected = dataGridViewSuppliers.SelectedRows[0].DataBoundItem as Supplier;
                if (selected != null)
                {
                    var result = MessageBox.Show(
                        $"Удалить поставщика '{selected.Name}'?",
                        "Подтверждение",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            _supplierRepository.DeleteSupplier(selected.Id);
                            LoadData();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                $"Не удалось удалить поставщика. Возможно, за ним уже числятся поставки.",
                                "Ошибка удаления",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}