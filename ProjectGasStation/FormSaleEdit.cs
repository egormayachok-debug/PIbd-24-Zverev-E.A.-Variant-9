using System;
using System.Windows.Forms;
using ProjectGasStation.Entities;

namespace ProjectGasStation
{
    public partial class FormSaleEdit : Form
    {
        public FuelSale? FuelSale { get; private set; }

        private readonly IFuelRepository _fuelRepository;
        private readonly ISellerRepository _sellerRepository;

        public FormSaleEdit(IFuelRepository fuelRepository, ISellerRepository sellerRepository)
        {
            InitializeComponent();
            _fuelRepository = fuelRepository;
            _sellerRepository = sellerRepository;

            comboBoxFuels.DataSource = _fuelRepository.ReadFuels();
            comboBoxFuels.DisplayMember = "Name";
            comboBoxFuels.ValueMember = "Id";

            comboBoxSellers.DataSource = _sellerRepository.ReadSellers();
            comboBoxSellers.DisplayMember = "LastName";
            comboBoxSellers.ValueMember = "Id";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxLiters.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное целое количество литров.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedFuel = comboBoxFuels.SelectedItem as Fuel;
            var selectedSeller = comboBoxSellers.SelectedItem as Seller;

            if (selectedFuel == null || selectedSeller == null)
            {
                MessageBox.Show("Выберите топливо и продавца.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal totalSum = count * selectedFuel.Price;

            FuelSale = FuelSale.CreateOperation(
                id: 0,
                fuelId: selectedFuel.Id,
                sellerId: selectedSeller.Id,
                count: count,
                totalSum: totalSum);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}