using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ProjectGasStation.Entities;

namespace ProjectGasStation
{
    public partial class FormFuelSupplyEdit : Form
    {
        public FuelSupply? FuelSupply { get; private set; }

        private readonly IFuelRepository _fuelRepository;
        private readonly ISupplierRepository _supplierRepository;

        public FormFuelSupplyEdit(IFuelRepository fuelRepository, ISupplierRepository supplierRepository)
        {
            InitializeComponent();
            _fuelRepository = fuelRepository;
            _supplierRepository = supplierRepository;

            comboBoxSuppliers.DataSource = _supplierRepository.ReadSuppliers();
            comboBoxSuppliers.DisplayMember = "Name";
            comboBoxSuppliers.ValueMember = "Id";

            comboBoxFuels.DataSource = _fuelRepository.ReadFuels();
            comboBoxFuels.DisplayMember = "Name";
            comboBoxFuels.ValueMember = "Id";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxLiters.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное количество.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(textBoxPurchasePrice.Text, out decimal purchasePrice) || purchasePrice <= 0)
            {
                MessageBox.Show("Введите корректную цену закупки (больше нуля).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedSupplier = comboBoxSuppliers.SelectedItem as Supplier;
            var selectedFuel = comboBoxFuels.SelectedItem as Fuel;

            if (selectedSupplier == null || selectedFuel == null)
            {
                MessageBox.Show("Выберите поставщика и топливо.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var item = FuelSupplyItem.CreateElement(
                0,
                selectedFuel.Id,
                count,
                purchasePrice
            );

            var itemsList = new List<FuelSupplyItem> { item };

            FuelSupply = FuelSupply.CreateOperation(0, selectedSupplier.Id, itemsList);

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