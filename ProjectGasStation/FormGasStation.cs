using ProjectGasStation.Reports;

namespace ProjectGasStation
{
    public partial class FormGasStation : Form
    {
        private readonly IFuelRepository _fuelRepository;
        private readonly ISellerRepository _sellerRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IFuelSaleRepository _fuelSaleRepository;
        private readonly IFuelSupplyRepository _fuelSupplyRepository;
        private readonly DictionaryReport _dictionaryReport;
        private readonly FuelOperationsReport _fuelOperationsReport;
        private readonly FuelSupplyReport _fuelSupplyReport;

        public FormGasStation(
            IFuelRepository fuelRepository,
            ISellerRepository sellerRepository,
            ISupplierRepository supplierRepository,
            IFuelSaleRepository fuelSaleRepository,
            IFuelSupplyRepository fuelSupplyRepository,
            DictionaryReport dictionaryReport,
            FuelOperationsReport fuelOperationsReport,
            FuelSupplyReport fuelSupplyReport)
        {
            InitializeComponent();

            _fuelRepository = fuelRepository;
            _sellerRepository = sellerRepository;
            _supplierRepository = supplierRepository;
            _fuelSaleRepository = fuelSaleRepository;
            _fuelSupplyRepository = fuelSupplyRepository;
            _dictionaryReport = dictionaryReport;
            _fuelOperationsReport = fuelOperationsReport;
            _fuelSupplyReport = fuelSupplyReport;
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

        private void ÒÔ‡‚Ó˜ÌËÍËWordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormDictionaryReport(_dictionaryReport);
            form.ShowDialog(this);
        }

        private void ÓÔÂ‡ˆËËExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormFuelSaleReport(_fuelOperationsReport, _fuelRepository);
            form.ShowDialog(this);
        }

        private void ÔÓÒÚ‡‚ÍËPdfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormFuelSupplyReport(_fuelSupplyReport, _fuelRepository);
            form.ShowDialog(this);
        }
    }
}