using System;
using System.Linq;
using System.Windows.Forms;
using ProjectGasStation.Entities;

namespace ProjectGasStation
{
    public partial class FormSellers : Form
    {
        private readonly ISellerRepository _sellerRepository;

        public FormSellers(ISellerRepository sellerRepository)
        {
            InitializeComponent();
            _sellerRepository = sellerRepository;
            LoadData();
        }

        private void FormSellers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                int? selectedId = null;
                if (dataGridViewSellers.CurrentRow?.DataBoundItem is Seller currentSeller)
                {
                    selectedId = currentSeller.Id;
                }

                dataGridViewSellers.DataSource = null;
                dataGridViewSellers.DataSource = _sellerRepository.ReadSellers();

                if (selectedId.HasValue)
                {
                    foreach (DataGridViewRow row in dataGridViewSellers.Rows)
                    {
                        if (row.DataBoundItem is Seller seller && seller.Id == selectedId.Value)
                        {
                            row.Selected = true;
                            dataGridViewSellers.CurrentCell = row.Cells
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
                    $"Ошибка при загрузке списка продавцов.\n\nПодробности: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using var editForm = new FormSellerEdit();
                if (editForm.ShowDialog(this) == DialogResult.OK)
                {
                    var newSeller = editForm.Seller;
                    if (newSeller != null)
                    {
                        _sellerRepository.CreateSeller(newSeller);
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось добавить продавца.\n\nПодробности: {ex.Message}",
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewSellers.SelectedRows.Count > 0)
            {
                var selectedSeller = dataGridViewSellers.SelectedRows[0].DataBoundItem as Seller;
                if (selectedSeller != null)
                {
                    try
                    {
                        using var editForm = new FormSellerEdit(selectedSeller);
                        if (editForm.ShowDialog(this) == DialogResult.OK && editForm.Seller != null)
                        {
                            _sellerRepository.UpdateSeller(editForm.Seller);
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Не удалось обновить данные продавца.\n\nПодробности: {ex.Message}",
                            "Ошибка редактирования",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите продавца для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewSellers.SelectedRows.Count > 0)
            {
                var selectedSeller = dataGridViewSellers.SelectedRows[0].DataBoundItem as Seller;
                if (selectedSeller != null)
                {
                    var result = MessageBox.Show(
                        $"Удалить продавца {selectedSeller.FirstName} {selectedSeller.LastName}?",
                        "Подтверждение",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            _sellerRepository.DeleteSeller(selectedSeller.Id);
                            LoadData();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                $"Не удалось удалить продавца. Возможно, за ним уже числятся продажи.",
                                "Ошибка удаления",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите продавца для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}