using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BuisnessLayer;
using SharedLayer;
using static System.Convert;
using static smallInventory.UI_Utilies;

namespace smallInventory.Invoices.InvoiceTypesAddScreen
{
    public partial class AddSaleScreen : Form
    {
        int _invoiceId=-1;
        BatchesService _batchesService=new BatchesService();
        InvoiceService _invoiceService=new InvoiceService();
       List<InvoiceItemViewModel> _InvoiceItems=new List<InvoiceItemViewModel>();
        decimal? totalPrice = 0;
      
            
        public AddSaleScreen()
        {
            InitializeComponent();
        }
        void LoadItemsDataGridView()
        {
           dataGridView1.Rows.Clear();
            foreach (var item in _InvoiceItems)
            {
                decimal? saleprice = item.Item.SalePrice;
                decimal quantity= item.Item.Quantity;
                decimal? totalPriceItem=saleprice*quantity;
                dataGridView1.Rows.Add(item.ProductName,saleprice,quantity,totalPriceItem);
                totalPrice+=totalPriceItem;
            }
            lblTotal.Text = totalPrice.ToString();
        }
        void AddItem(InvoiceItemViewModel item)
        {
            var prevItem=_InvoiceItems.FirstOrDefault(n=>n.Item.BatchId==item.Item.BatchId);
            if (prevItem==null)
                _InvoiceItems.Add(item);
            else
                prevItem.Item.Quantity+=item.Item.Quantity;
            LoadItemsDataGridView();

        }
        void DeleteItem(InvoiceItemViewModel item)
        {
            _InvoiceItems.Remove(item);
            LoadItemsDataGridView() ;
        }
        void setTextBoxesKeyPressConstrains()
        {
            txtProductId.KeyPress+=OnlyIntOnTextBox;
     
            txtQuantity.KeyPress+=OnlyNumbersOnTextBox;


        }
        private void AddSaleScreen_Load(object sender, EventArgs e)
        {
            setTextBoxesKeyPressConstrains();
        }
        

        private async void BtnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                int productId = ToInt32(txtProductId.Text);
                var batch =await _batchesService.getActiveBatchOfProduct(productId, ClsGlobal.CurrentUser.Permissions);
                if (batch == null)
                    throw new Exception("there isn't exist Active Batch For This Product");
                var invoiceItem = new InvoiceItemViewModel(new InvoiceItemAddDTO(batch.BatchId, batch.PurchasePrice, batch.SalePrice, ToDecimal(txtQuantity.Text)) {ProductId=productId }, batch.ProductName) ;
                AddItem(invoiceItem);
}
            catch (Exception ex) { MessageBox.Show(ex.Message); }

        }

        private void ContextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {


        }

        private void DeleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            var item = _InvoiceItems[index];
            DeleteItem(item);
        }

        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            var item = _InvoiceItems[index];
            txtProductId.Text=item.Item.ProductId.ToString();
            txtQuantity.Text=item.Item.Quantity.ToString();

            DeleteItem(item);
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {

                _invoiceId=await _invoiceService.AddSaleInvoice(new InvoiceAddDTO((byte)InvoiceTypes.enInvoiceType.Sale, DateTime.Now, txtNotes.Text, null, ClsGlobal.CurrentUser.UserId)
                    , _InvoiceItems.Select(n => n.Item).ToList()
                    , ClsGlobal.CurrentUser.Permissions);
                if (_invoiceId<0)
                    throw new Exception("failed");
     
                    MessageBox.Show("success");
                lblInvoiceId.Text = _invoiceId.ToString();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
