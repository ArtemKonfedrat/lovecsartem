using System;
using System.Linq;
using System.Windows.Forms;
using Lopushok.DataModel;

namespace Lopushok.CustomElements
{
    public partial class PanelControls : UserControl
    {
        public PanelControls()
        {
            InitializeComponent();
        }

        public void PanelControls_Load()
        {
            flowLayoutPanel1.Controls.Clear();

            using (Model1 db = new Model1())
            {
                foreach (var product in db.Product.ToList())
                {
                    ProductControl pc = new ProductControl(product);
                    flowLayoutPanel1.Controls.Add(pc);
                }
            }
        }
    }
}
