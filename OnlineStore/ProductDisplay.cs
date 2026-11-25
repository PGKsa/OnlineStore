using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OnlineStore
{
    public partial class ProductDisplay : UserControl
    {
        public ProductDisplay()
        {
            InitializeComponent();
        }

        public ProductDisplay(Product product)
        {
            InitializeComponent();
            productTitle.Text = product.ProductTitle;
            pictureBox.Image = product.Image;
        }

        private void ItemDisplay_Load(object sender, EventArgs e)
        {

        }
    }
}
