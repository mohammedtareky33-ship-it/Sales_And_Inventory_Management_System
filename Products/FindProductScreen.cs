using BuisnessLayer;
using SharedLayer;
using smallInventory.Products.Batches;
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
    public partial class FindProductScreen : Form
    {
        ProductsService _productsService = new ProductsService();
        UserReadDTO currentUser = ClsGlobal.CurrentUser;
        ProductReadDTO _productRead;
        public FindProductScreen()
        {
            InitializeComponent();
        }

        private void FindProductScreen_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex=0;
            setFields();
        }
        void setFields()
        {


            lblCreatedBy.Text=lblCreatedDate.Text=lblProductId.Text=lblProductName.Text="???";
            if (_productRead!=null) {
                lblProductId.Text= _productRead.ProductId.ToString();
                lblProductName.Text = _productRead.ProductName;
                lblCreatedBy.Text=_productRead.CreatedByUsername;
                lblCreatedDate.Text=_productRead.CreatedDate.ToString();
                lblNotes.Text = _productRead.Notes;
            }
        }
        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedIndex == 0)
                {
                    _productRead=await _productsService.getProduct(Convert.ToInt32(txtSearch.Text), currentUser.Permissions);
                    setFields();

                }
                else
                {
                    _productRead=await _productsService.getProduct(txtSearch.Text.Trim(), currentUser.Permissions);
                    setFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            if (_productRead!=null)
            {
                btnDelete.Enabled =btnUpdate.Enabled =true;
            }
            else
            {
                MessageBox.Show("not Found");
            }
        }

        private  void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_productRead==null)
            {
                MessageBox.Show("No found Any Product");
                return;
            }
            Add_UpdateProductScreen add_UpdateProductScreen = new Add_UpdateProductScreen(_productRead);

            add_UpdateProductScreen.ShowDialog();
        
    } 

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_productRead==null) {
                MessageBox.Show("No found Any Product");
                return;
            }
            DialogResult=MessageBox.Show("Are you Sure", "Sure", MessageBoxButtons.YesNo);
            if (DialogResult==DialogResult.Yes) {
                try
                {
                    if(await _productsService.Delete(_productRead.ProductId, currentUser.Permissions))
                    {
                        MessageBox.Show("Deleting SuccessFully");
                    }
                    else
                    {
                        throw new Exception("deleting Failed");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            
            }
        }

        private void BtnBatches_Click(object sender, EventArgs e)
        {
            AllBatchesForProductScreen allBatchesForProductScreen = new AllBatchesForProductScreen(_productRead,10);
            allBatchesForProductScreen.ShowDialog();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBox1.SelectedIndex == 0) {
            UI_Utilies.OnlyIntOnTextBox(sender, e);
            }
        }
    }
}
