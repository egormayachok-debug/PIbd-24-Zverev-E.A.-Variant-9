using System;
using System.Windows.Forms;
using ProjectGasStation.Entities;

namespace ProjectGasStation
{
    public partial class FormSales : Form
    {
        private readonly IFuelSaleRepository _fuelSaleRepository;
        private readonly IFuelRepository _fuelRepository;
        private readonly ISellerRepository _sellerRepository;

        public FormSales(IFuelSaleRepository fuelSaleRepository, IFuelRepository fuelRepository, ISellerRepository sellerRepository)
        {
            InitializeComponent();
            _fuelSaleRepository = fuelSaleRepository;
            _fuelRepository = fuelRepository;
            _sellerRepository = sellerRepository;
            LoadData();
        }

        private void FormSales_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dataGridViewSales.DataSource = null;
            dataGridViewSales.DataSource = _fuelSaleRepository.ReadFuelSales();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var editForm = new FormSaleEdit(_fuelRepository, _sellerRepository);
            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                var newSale = editForm.FuelSale;
                if (newSale != null)
                {
                    _fuelSaleRepository.CreateFuelSale(newSale);
                    LoadData();
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Удаление записей о продаже топлива пока не реализовано.",
                "Информация",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}