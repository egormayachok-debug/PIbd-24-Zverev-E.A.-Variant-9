using System;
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
            
            dataGridViewFuels.DataSource = null;
            dataGridViewFuels.DataSource = _fuelRepository.ReadFuels();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            
            var editForm = new FormFuelEdit();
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

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            
            if (dataGridViewFuels.SelectedRows.Count > 0)
            {
                var selectedFuel = dataGridViewFuels.SelectedRows[0].DataBoundItem as Fuel;
                if (selectedFuel != null)
                {
                    var editForm = new FormFuelEdit(selectedFuel);
                    if (editForm.ShowDialog(this) == DialogResult.OK)
                    {
                        _fuelRepository.UpdateFuel(editForm.Fuel);
                        LoadData();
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
                    var result = MessageBox.Show($"Удалить топливо '{selectedFuel.Name}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        _fuelRepository.DeleteFuel(selectedFuel.Id);
                        LoadData();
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