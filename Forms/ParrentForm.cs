using System;
using System.Windows.Forms;

namespace Lopushok.Forms
{
    public partial class ParrentForm : Form
    {
        public ParrentForm()
        {
            InitializeComponent();
        }

        private void ParrentForm_Load(object sender, EventArgs e)
        {
            Text = "Лопушок";
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
