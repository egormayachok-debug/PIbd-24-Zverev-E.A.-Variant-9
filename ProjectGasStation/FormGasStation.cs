using System;
using System.Windows.Forms;

namespace ProjectGasStation
{
    public partial class FormGasStation : Form
    {
        private readonly IFuelRepository _fuelRepository;
        private readonly ISellerRepository _sellerRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IFuelSaleRepository _fuelSaleRepository;
        private readonly IFuelSupplyRepository _fuelSupplyRepository;

        public FormGasStation(
            IFuelRepository fuelRepository,
            ISellerRepository sellerRepository,
            ISupplierRepository supplierRepository,
            IFuelSaleRepository fuelSaleRepository,
            IFuelSupplyRepository fuelSupplyRepository)
        {
            InitializeComponent();

            _fuelRepository = fuelRepository;
            _sellerRepository = sellerRepository;
            _supplierRepository = supplierRepository;
            _fuelSaleRepository = fuelSaleRepository;
            _fuelSupplyRepository = fuelSupplyRepository;
        }

        private void FormGasStation_Load(object sender, EventArgs e)
        {
        }

        private void ÚÓÔÎË‚ÓToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormFuels(_fuelRepository);
            form.ShowDialog(this);
        }

        private void ÔÓ‰‡‚ˆ˚ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormSellers(_sellerRepository);
            form.ShowDialog(this);
        }

        private void ÔÓ‰‡ÊË“ÓÔÎË‚‡ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormSales(_fuelSaleRepository, _fuelRepository, _sellerRepository);
            form.ShowDialog(this);
        }

        private void ÔÓÒÚ‡‚˘ËÍËToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormSuppliers(_supplierRepository);
            form.ShowDialog(this);
        }

        private void ÔÓÒÚ‡‚ÍË“ÓÔÎË‚‡ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormFuelSupplies(_fuelSupplyRepository, _fuelRepository, _supplierRepository);
            form.ShowDialog(this);
        }
    }
}