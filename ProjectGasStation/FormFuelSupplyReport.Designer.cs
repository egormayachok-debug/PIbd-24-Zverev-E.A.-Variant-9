namespace ProjectGasStation
{
    partial class FormFuelSupplyReport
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
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblFuels = new Label();
            clbFuels = new CheckedListBox();
            btnGenerate = new Button();
            SuspendLayout();

            lblDate.AutoSize = true;
            lblDate.Location = new Point(24, 24);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(70, 20);
            lblDate.Text = "Дата:";

            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(140, 20);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(230, 27);

            lblFuels.AutoSize = true;
            lblFuels.Location = new Point(24, 68);
            lblFuels.Name = "lblFuels";
            lblFuels.Size = new Size(134, 20);
            lblFuels.Text = "Виды топлива:";

            clbFuels.FormattingEnabled = true;
            clbFuels.Location = new Point(24, 96);
            clbFuels.Name = "clbFuels";
            clbFuels.Size = new Size(346, 148);

            btnGenerate.Location = new Point(140, 260);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(230, 38);
            btnGenerate.Text = "Сформировать (PDF)";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(396, 318);
            Controls.Add(btnGenerate);
            Controls.Add(clbFuels);
            Controls.Add(lblFuels);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormFuelSupplyReport";
            Text = "Отчёт по поставкам на дату";
            Load += FormFuelSupplyReport_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblFuels;
        private CheckedListBox clbFuels;
        private Button btnGenerate;
    }
}