using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smallInventory.Products
{
    public partial class ProductsMainScreen : Form
    {
        public ProductsMainScreen()
        {
            InitializeComponent();
        }

        private void BtnAllProducts_Click(object sender, EventArgs e)
        {
            AllProductsScreen allProductsScreen = new AllProductsScreen();
            allProductsScreen.ShowDialog();
        }

        private void BtnFind_Click(object sender, EventArgs e)
        {
            FindProductScreen findProductScreen = new FindProductScreen();
            findProductScreen.ShowDialog();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Add_UpdateProductScreen add_UpdateProductScreen = new Add_UpdateProductScreen();
            add_UpdateProductScreen.ShowDialog();
         
        }
    }
}
