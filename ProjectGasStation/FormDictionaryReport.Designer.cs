namespace ProjectGasStation
{
    partial class FormDictionaryReport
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
            lblDictionaries = new Label();
            clbDictionaries = new CheckedListBox();
            btnGenerate = new Button();
            SuspendLayout();

            lblDictionaries.AutoSize = true;
            lblDictionaries.Location = new Point(24, 24);
            lblDictionaries.Name = "lblDictionaries";
            lblDictionaries.Size = new Size(120, 20);
            lblDictionaries.Text = "Справочники:";

            clbDictionaries.FormattingEnabled = true;
            clbDictionaries.Location = new Point(24, 52);
            clbDictionaries.Name = "clbDictionaries";
            clbDictionaries.Size = new Size(300, 120);

            btnGenerate.Location = new Point(24, 190);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(300, 38);
            btnGenerate.Text = "Сформировать (Word)";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 250);
            Controls.Add(btnGenerate);
            Controls.Add(clbDictionaries);
            Controls.Add(lblDictionaries);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormDictionaryReport";
            Text = "Отчёт по справочникам";
            Load += FormDictionaryReport_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblDictionaries;
        private CheckedListBox clbDictionaries;
        private Button btnGenerate;
    }
}