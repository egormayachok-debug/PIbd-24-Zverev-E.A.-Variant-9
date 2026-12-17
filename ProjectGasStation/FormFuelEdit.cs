using System;
using System.Windows.Forms;
using ProjectGasStation.Entities;


namespace ProjectGasStation
{
    public partial class FormFuelEdit : Form
    {
        public Fuel Fuel { get; private set; }

        
        public FormFuelEdit()
        {
            InitializeComponent();
            
            comboBoxFuelType.DataSource = Enum.GetValues(typeof(FuelType));
        }

        
        public FormFuelEdit(Fuel fuel) : this()
        {
            Fuel = fuel;
            
            textBoxName.Text = fuel.Name;
            textBoxPrice.Text = fuel.Price.ToString();
            textBoxDescription.Text = fuel.Description;
            comboBoxFuelType.SelectedItem = fuel.FuelType;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(textBoxName.Text) || !decimal.TryParse(textBoxPrice.Text, out decimal price))
            {
                MessageBox.Show("Пожалуйста, проверьте правильность заполнения полей.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FuelType fuelType = (FuelType)comboBoxFuelType.SelectedItem;
            int id = Fuel?.Id ?? new Random().Next(1, 1000); 

            
            Fuel = Fuel.CreateEntity(id, fuelType, textBoxName.Text.Trim(), price, textBoxDescription.Text.Trim());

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