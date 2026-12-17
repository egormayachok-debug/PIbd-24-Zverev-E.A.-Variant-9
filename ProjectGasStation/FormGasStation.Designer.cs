namespace ProjectGasStation
{
    partial class FormGasStation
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
            menuStrip1 = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            топливоToolStripMenuItem = new ToolStripMenuItem();
            продавцыToolStripMenuItem = new ToolStripMenuItem();
            поставщикиToolStripMenuItem = new ToolStripMenuItem();
            операцииToolStripMenuItem = new ToolStripMenuItem();
            продажиТопливаToolStripMenuItem = new ToolStripMenuItem();
            поставкиТопливаToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();
            справочникиWordToolStripMenuItem = new ToolStripMenuItem();
            операцииExcelToolStripMenuItem = new ToolStripMenuItem();
            поставкиPdfToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();

            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                справочникиToolStripMenuItem,
                операцииToolStripMenuItem,
                отчетыToolStripMenuItem
            });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 33);
            menuStrip1.TabIndex = 0;

            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                топливоToolStripMenuItem,
                продавцыToolStripMenuItem,
                поставщикиToolStripMenuItem
            });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(139, 29);
            справочникиToolStripMenuItem.Text = "Справочники";

            топливоToolStripMenuItem.Name = "топливоToolStripMenuItem";
            топливоToolStripMenuItem.Size = new Size(216, 34);
            топливоToolStripMenuItem.Text = "Топливо";
            топливоToolStripMenuItem.Click += топливоToolStripMenuItem_Click;

            продавцыToolStripMenuItem.Name = "продавцыToolStripMenuItem";
            продавцыToolStripMenuItem.Size = new Size(216, 34);
            продавцыToolStripMenuItem.Text = "Продавцы";
            продавцыToolStripMenuItem.Click += продавцыToolStripMenuItem_Click;

            поставщикиToolStripMenuItem.Name = "поставщикиToolStripMenuItem";
            поставщикиToolStripMenuItem.Size = new Size(216, 34);
            поставщикиToolStripMenuItem.Text = "Поставщики";
            поставщикиToolStripMenuItem.Click += поставщикиToolStripMenuItem_Click;

            операцииToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                продажиТопливаToolStripMenuItem,
                поставкиТопливаToolStripMenuItem
            });
            операцииToolStripMenuItem.Name = "операцииToolStripMenuItem";
            операцииToolStripMenuItem.Size = new Size(112, 29);
            операцииToolStripMenuItem.Text = "Операции";

            продажиТопливаToolStripMenuItem.Name = "продажиТопливаToolStripMenuItem";
            продажиТопливаToolStripMenuItem.Size = new Size(262, 34);
            продажиТопливаToolStripMenuItem.Text = "Продажи топлива";
            продажиТопливаToolStripMenuItem.Click += продажиТопливаToolStripMenuItem_Click;

            поставкиТопливаToolStripMenuItem.Name = "поставкиТопливаToolStripMenuItem";
            поставкиТопливаToolStripMenuItem.Size = new Size(262, 34);
            поставкиТопливаToolStripMenuItem.Text = "Поставки топлива";
            поставкиТопливаToolStripMenuItem.Click += поставкиТопливаToolStripMenuItem_Click;

            отчетыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                справочникиWordToolStripMenuItem,
                операцииExcelToolStripMenuItem,
                поставкиPdfToolStripMenuItem
            });
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(88, 29);
            отчетыToolStripMenuItem.Text = "Отчеты";

            справочникиWordToolStripMenuItem.Name = "справочникиWordToolStripMenuItem";
            справочникиWordToolStripMenuItem.Size = new Size(413, 34);
            справочникиWordToolStripMenuItem.Text = "Справочники (Word)";
            справочникиWordToolStripMenuItem.Click += справочникиWordToolStripMenuItem_Click;

            операцииExcelToolStripMenuItem.Name = "операцииExcelToolStripMenuItem";
            операцииExcelToolStripMenuItem.Size = new Size(413, 34);
            операцииExcelToolStripMenuItem.Text = "Операции с топливом (Excel)";
            операцииExcelToolStripMenuItem.Click += операцииExcelToolStripMenuItem_Click;

            поставкиPdfToolStripMenuItem.Name = "поставкиPdfToolStripMenuItem";
            поставкиPdfToolStripMenuItem.Size = new Size(413, 34);
            поставкиPdfToolStripMenuItem.Text = "Поставки на дату (PDF)";
            поставкиPdfToolStripMenuItem.Click += поставкиPdfToolStripMenuItem_Click;

            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormGasStation";
            Text = "АЗС";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem топливоToolStripMenuItem;
        private ToolStripMenuItem продавцыToolStripMenuItem;
        private ToolStripMenuItem поставщикиToolStripMenuItem;
        private ToolStripMenuItem операцииToolStripMenuItem;
        private ToolStripMenuItem продажиТопливаToolStripMenuItem;
        private ToolStripMenuItem поставкиТопливаToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
        private ToolStripMenuItem справочникиWordToolStripMenuItem;
        private ToolStripMenuItem операцииExcelToolStripMenuItem;
        private ToolStripMenuItem поставкиPdfToolStripMenuItem;
    }
}