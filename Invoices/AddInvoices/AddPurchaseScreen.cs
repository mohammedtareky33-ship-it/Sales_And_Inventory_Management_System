using BuisnessLayer;
using SharedLayer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static smallInventory.ClsGlobal;
using static SharedLayer.Permissions;
using static SharedLayer.Utilies;
using static System.Convert;
using System.Windows.Forms;
using System.Collections.Specialized;
using static smallInventory.UI_Utilies;

namespace smallInventory.Invoices.InvoiceTypesAddScreen
{
    public partial class AddPurchaseScreen : Form
    {
   
        List<InvoiceItemViewModel> _invoiceItems=new List<InvoiceItemViewModel>();
        ProductReadDTO _productRead;

        decimal totalPurchasePrice = 0;
        InvoiceAddDTO _invoice;
        InvoiceService _invoiceService=new InvoiceService();
        ProductsService _productsService = new ProductsService();
        BatchesService _batchesService = new BatchesService();
     
        void AddItem(InvoiceItemViewModel item)
        {

            var prevItem = _invoiceItems.FirstOrDefault(n => n.ProductName==item.ProductName&&n.Item.PurchasePrice==item.Item.PurchasePrice);
            if (prevItem==null)
                _invoiceItems.Add(item);
            else
             prevItem.Item.Quantity+=item.Item.Quantity;
             
            
            
            LoadDatadataGridView();
        }
        void DeleteItem(InvoiceItemViewModel item)
        {
            _invoiceItems.Remove(item);
            LoadDatadataGridView();
        }
      
       
        public AddPurchaseScreen()
        {
            InitializeComponent();
          
        }
      void LoadDatadataGridView()
        {
            dataGridView1.Rows.Clear();
            totalPurchasePrice=0;
            foreach (var item in _invoiceItems)
            {
                decimal quantity = item.Item.Quantity;
                decimal purchasePrice = item.Item.PurchasePrice;
                decimal TotalPurchasePriceItem=quantity*purchasePrice;  
                dataGridView1.Rows.Add(item.ProductName,purchasePrice,quantity,TotalPurchasePriceItem);
                totalPurchasePrice+=TotalPurchasePriceItem;
            }
            lblTotal.Text = totalPurchasePrice.ToString();
        }
        void setTextBoxesKeyPressConstrains()
        {
            txtProductId.KeyPress+=OnlyIntOnTextBox;
            txtPurchasePrice.KeyPress+=OnlyNumbersOnTextBox;
            txtQuantity.KeyPress+=OnlyNumbersOnTextBox;


        }
        private void AddPurchaseScreen_Load(object sender, EventArgs e)
        {
            setTextBoxesKeyPressConstrains();
        }

        private async  void BtnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                _productRead= await _productsService.getProduct(ToInt32(txtProductId.Text), CurrentUser.Permissions);
                if (_productRead==null)
                    throw new Exception("Product not found");
          AddItem(new InvoiceItemViewModel(new InvoiceItemAddDTO(_productRead.ProductId, ToDecimal(txtPurchasePrice.Text), ToDecimal(txtQuantity.Text)),_productRead.ProductName));
           

            }
            catch (Exception ex) {
            
            MessageBox.Show(ex.Message);
            }
            

        }

        private void DeleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var key= new {ProductName= (string)dataGridView1.CurrentRow.Cells[0].Value,UnitPurchasePrice= (decimal)dataGridView1.CurrentRow.Cells[1].Value };
            var item = _invoiceItems.FirstOrDefault(n => n.ProductName==key.ProductName&&n.Item.PurchasePrice==key.UnitPurchasePrice);
            DeleteItem(item);

            
        }

        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var key = new { ProductName = (string)dataGridView1.CurrentRow.Cells[0].Value, UnitPurchasePrice = (decimal)dataGridView1.CurrentRow.Cells[1].Value };
            var item = _invoiceItems.FirstOrDefault(n => n.ProductName==key.ProductName&&n.Item.PurchasePrice==key.UnitPurchasePrice);
            txtProductId.Text=item.Item.ProductId.ToString();
            txtQuantity.Text=item.Item.Quantity.ToString();
            txtPurchasePrice.Text=item.Item.PurchasePrice.ToString();
           DeleteItem(item);

        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            List<InvoiceItemAddDTO>invoiceItems = new List<InvoiceItemAddDTO>();
            foreach (var item in _invoiceItems)
            {
                invoiceItems.Add(item.Item);
            }
            try
            {
                int invoiceId = await _invoiceService.AddPurchaseInvoice(new InvoiceAddDTO((byte)InvoiceTypes.enInvoiceType.Purchase, DateTime.Now, txtNotes.Text, null, CurrentUser.UserId), invoiceItems, CurrentUser.Permissions);
                if (invoiceId >0)
                {
                    MessageBox.Show("Success");

                    lblInvoiceId.Text = invoiceId.ToString();
                }
                else
                {
                    lblInvoiceId.Text="???";
                    throw new Exception("failed");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
