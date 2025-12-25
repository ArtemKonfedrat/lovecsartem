using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Lopushok.DataModel;

namespace Lopushok.CustomElements
{
    public partial class ProductControl : UserControl
    {
        private Product _product;

        public ProductControl(Product product)
        {
            InitializeComponent();
            _product = product;
            Fill();
        }

        private void Fill()
        {
            labelName.Text = _product.ProductName;
            labelMinCost.Text = $"Цена: {_product.MinCostForAgent} ₽";

            if (_product.ProductPhoto != null)
            {
                using (MemoryStream ms = new MemoryStream(_product.ProductPhoto))
                {
                    pictureBox1.Image = Image.FromStream(ms);
                }
            }
        }
    }
}
