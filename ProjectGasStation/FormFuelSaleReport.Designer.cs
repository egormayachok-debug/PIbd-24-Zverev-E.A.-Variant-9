namespace ProjectGasStation
{
    partial class FormFuelSaleReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblDateFrom = new Label();
            dtpDateFrom = new DateTimePicker();
            lblDateTo = new Label();
            dtpDateTo = new DateTimePicker();
            lblFuel = new Label();
            cmbFuel = new ComboBox();
            btnGenerate = new Button();
            SuspendLayout();

            lblDateFrom.AutoSize = true;
            lblDateFrom.Location = new Point(24, 24);
            lblDateFrom.Name = "lblDateFrom";
            lblDateFrom.Size = new Size(76, 20);
            lblDateFrom.Text = "Дата с:";

            dtpDateFrom.Format = DateTimePickerFormat.Short;
            dtpDateFrom.Location = new Point(150, 20);
            dtpDateFrom.Name = "dtpDateFrom";
            dtpDateFrom.Size = new Size(220, 27);

            lblDateTo.AutoSize = true;
            lblDateTo.Location = new Point(24, 68);
            lblDateTo.Name = "lblDateTo";
            lblDateTo.Size = new Size(78, 20);
            lblDateTo.Text = "Дата по:";

            dtpDateTo.Format = DateTimePickerFormat.Short;
            dtpDateTo.Location = new Point(150, 64);
            dtpDateTo.Name = "dtpDateTo";
            dtpDateTo.Size = new Size(220, 27);

            lblFuel.AutoSize = true;
            lblFuel.Location = new Point(24, 112);
            lblFuel.Name = "lblFuel";
            lblFuel.Size = new Size(106, 20);
            lblFuel.Text = "Вид топлива:";

            cmbFuel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFuel.Location = new Point(150, 108);
            cmbFuel.Name = "cmbFuel";
            cmbFuel.Size = new Size(220, 28);

            btnGenerate.Location = new Point(150, 160);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(220, 38);
            btnGenerate.Text = "Сформировать (Excel)";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 220);
            Controls.Add(btnGenerate);
            Controls.Add(cmbFuel);
            Controls.Add(lblFuel);
            Controls.Add(dtpDateTo);
            Controls.Add(lblDateTo);
            Controls.Add(dtpDateFrom);
            Controls.Add(lblDateFrom);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormFuelSaleReport";
            Text = "Отчёт по операциям с топливом";
            Load += FormFuelSaleReport_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblDateFrom;
        private DateTimePicker dtpDateFrom;
        private Label lblDateTo;
        private DateTimePicker dtpDateTo;
        private Label lblFuel;
        private ComboBox cmbFuel;
        private Button btnGenerate;
    }
}