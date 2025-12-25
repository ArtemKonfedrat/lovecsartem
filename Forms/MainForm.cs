using System;
using Lopushok.CustomElements;

namespace Lopushok.Forms
{
    public partial class MainForm : ParrentForm
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            labelMain.Text = "Список продукции";
            buttonExit.Text = "Назад";

            panelControls1.PanelControls_Load();
        }
    }
}
