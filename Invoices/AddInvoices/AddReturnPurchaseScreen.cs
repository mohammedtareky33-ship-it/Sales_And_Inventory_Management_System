using BuisnessLayer;
using SharedLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Convert;
using static smallInventory.ClsGlobal;
using static SharedLayer.InvoiceTypes;
using static smallInventory.UI_Utilies;
using System.Windows.Forms;

namespace smallInventory.Invoices.InvoiceTypesAddScreen
{
    public partial class AddReturnPurchaseScreen : Form
    {
        InvoiceReadDTO _prevInvoice;
        InvoiceAddDTO _currentInvoice;
        List<InvoiceItemViewModel> _AddItems=new List<InvoiceItemViewModel>();
       
        BatchesService _batchesService=new BatchesService();
        InvoiceService _invoiceService=new InvoiceService();
        public AddReturnPurchaseScreen()
        {
            InitializeComponent();
        }
      async  Task PrepareItemsToAddFromPrevItems()
        {
           var prevItems=_prevInvoice.Items;
            foreach (var item in prevItems) {
                var batch = await _batchesService.getBatch(item.BatchId, CurrentUser.Permissions);
                if (batch==null)
                    throw new Exception("some items is Invalid");
            decimal AvilableQuantity=batch.Quantity;
                if (AvilableQuantity>0)
                    _AddItems.Add(new InvoiceItemViewModel(new InvoiceItemAddDTO(item.BatchId, item.PurchasePrice, item.PurchasePrice, AvilableQuantity),item.ProductName));
            }
             
        }
        void LoadItemsDataGridView()
        {
            dataGridView1.Rows.Clear();
            decimal totalSalePrice=0,totalPurchasePrice=0;
            foreach (var item in _AddItems)
            {
                var subItem = item.Item;
                decimal salePrice = (decimal)subItem.SalePrice;
                decimal purchasePrice = subItem.PurchasePrice;
                decimal quantity = subItem.Quantity;
                decimal totalSalePriceItem = salePrice*quantity;
                decimal totalPurchasePriceItem = purchasePrice*quantity;
                dataGridView1.Rows.Add(item.ProductName, subItem.BatchId, purchasePrice, salePrice, quantity, totalPurchasePriceItem, totalSalePriceItem);
                totalPurchasePrice+=totalPurchasePriceItem;
                totalSalePrice+=totalSalePriceItem;
            }
            lblTotalPurchase.Text = totalPurchasePrice.ToString();
            lblTotalSale.Text = totalSalePrice.ToString();

        }
        void setTextBoxesKeyPressConstrains()
        {
            txtPrevId.KeyPress+=OnlyIntOnTextBox;
            txtQuantity.KeyPress+=OnlyNumbersOnTextBox;
            txtSalePrice.KeyPress+=OnlyNumbersOnTextBox;


        }
        private void AddReturnPurchaseScreen_Load(object sender, EventArgs e)
        {
            setTextBoxesKeyPressConstrains();
            gbCurrentItem.Visible =false;
        }

        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                _prevInvoice=await _invoiceService.getInvoiceWithDetails(ToInt32(txtPrevId.Text), CurrentUser.Permissions);
                if (_prevInvoice == null)
                    throw new Exception("failed found it");
                if (_prevInvoice.TypeId!=(byte)enInvoiceType.Purchase)

                {
                    _prevInvoice=null;
                    throw new Exception("previous invoice isn't Purchase Invoice");
                
                }
                await PrepareItemsToAddFromPrevItems();
                LoadItemsDataGridView();
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }
        void CopyItemEditInfoTo_gbCurrentItem()
        {
            int index = dataGridView1.CurrentRow.Index;
            var item = _AddItems[index];
            gbCurrentItem.Tag=index;
            lblBatchId.Text=item.Item.BatchId.ToString();
            lblProductName.Text=item.ProductName;
            txtSalePrice.Text=item.Item.SalePrice.ToString();
            txtQuantity.Text=item.Item.Quantity.ToString();
        }

        private void ContextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void DeleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
            int index = dataGridView1.CurrentRow.Index;
            _AddItems.RemoveAt(index);
            LoadItemsDataGridView();
            gbCurrentItem.Visible =false;
        }

        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gbCurrentItem.Visible =true;
            CopyItemEditInfoTo_gbCurrentItem();
            btnConfirm.Tag="Edit";

        }

        private void ExtractToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gbCurrentItem.Visible =true;
            CopyItemEditInfoTo_gbCurrentItem();
            btnConfirm.Tag="Extract";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            var item = _AddItems[(int)gbCurrentItem.Tag];
            decimal newQuantity = ToDecimal(txtQuantity.Text);
            if(newQuantity<=0)
            {
                gbCurrentItem.Visible =false;
                MessageBox.Show("the zero or less than zero quantity  is not avilable in editing or Extracting new Item");
                return;
            }
            if (btnConfirm.Tag.ToString()=="Edit")
            {
                if(item.Item.Quantity<newQuantity)
                {
                    MessageBox.Show("this Quantity is not avilable");
                    return;
                }
                item.Item.Quantity =newQuantity;
                item.Item.SalePrice= ToDecimal(txtSalePrice.Text);    
                LoadItemsDataGridView();
            }
          else  if (btnConfirm.Tag.ToString()=="Extract")
            {
                if (item.Item.Quantity<=newQuantity)
                {
                    MessageBox.Show("this Quantity is not avilable to Extract");
                    gbCurrentItem.Visible =false;
                    return;
                }
                if (item.Item.SalePrice==ToDecimal(txtSalePrice.Text))
                    {
                    MessageBox.Show("its the same sale price Edit Instead Extract");
                    gbCurrentItem.Visible =false;
                    return;
                }
              
                item.Item.Quantity-=newQuantity;
                var newItem = new InvoiceItemViewModel(new InvoiceItemAddDTO(item.Item.BatchId,item.Item.PurchasePrice,ToDecimal(txtSalePrice.Text),newQuantity), item.ProductName);
                _AddItems.Add(newItem);
                LoadItemsDataGridView();
            }
            gbCurrentItem.Visible =false;
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var itemsToAdd=_AddItems.Select(n=>n.Item).ToList();
                int invoiceId =await _invoiceService.AddReturnPurchaseInvoice(new InvoiceAddDTO((byte)enInvoiceType.ReturnPurchase, DateTime.Now, txtNotes.Text.Trim(), _prevInvoice.InvoiceId, CurrentUser.UserId),itemsToAdd
                    ,CurrentUser.Permissions);
                if (invoiceId>0) { 
                lblInvoiceId.Text = invoiceId.ToString();
                    MessageBox.Show("Success");
                }
                else
                {
                    throw new Exception("failed");
                }
            }
            catch (Exception ex) { 
            MessageBox.Show(ex.Message);
            }
        }
    }
}
