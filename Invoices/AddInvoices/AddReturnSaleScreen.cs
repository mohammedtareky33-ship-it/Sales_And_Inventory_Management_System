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
using System.Windows.Forms;
using static System.Convert;
using static smallInventory.ClsGlobal;
using static SharedLayer.InvoiceTypes;
using static smallInventory.UI_Utilies;
namespace smallInventory.Invoices.InvoiceTypesAddScreen
{
    public partial class AddReturnSaleScreen : Form
    {
        InvoiceReadDTO _prevInvoice;//WithRemainingItemsForReturn
        InvoiceService _invoiceService=new InvoiceService();
        List<InvoiceItemViewModel> _AddItems=new List<InvoiceItemViewModel>();
        
        public AddReturnSaleScreen()
        {
            InitializeComponent();
        }
        void setTextBoxesKeyPressConstrains()
        {
            txtPrevId.KeyPress+=OnlyIntOnTextBox;
            txtPurchasPrice.KeyPress+=OnlyNumbersOnTextBox;
            txtQuantity.KeyPress+=OnlyNumbersOnTextBox;


        }
        private void AddReturnSaleScreen_Load(object sender, EventArgs e)
        {
            setTextBoxesKeyPressConstrains();
            gbCurrentItem.Visible = false;
        }
        void loadDataOn_dataGridView()
        {
            dataGridView1.Rows.Clear();
            decimal totalPurchase = 0;
            foreach (var item in _AddItems)
            {
                var subItem=item.Item ;
                decimal purchase=subItem.PurchasePrice;

                decimal quantity=subItem.Quantity;
                decimal totalItemPurchase=quantity*purchase;
                dataGridView1.Rows.Add(item.ProductName,subItem.BatchId,purchase,quantity,totalItemPurchase);
                totalPurchase+=totalItemPurchase;

            }
            lblTotalPurchase.Text = totalPurchase.ToString();
        }
        void CopyItemEditInfoTo_gbCurrentItem()
        {
            int index = dataGridView1.CurrentRow.Index;
            var item = _AddItems[index];
            gbCurrentItem.Tag=index;
            lblBatchId.Text=item.Item.BatchId.ToString();
            lblProductName.Text=item.ProductName;
            txtPurchasPrice.Text=item.Item.PurchasePrice.ToString();
            txtQuantity.Text=item.Item.Quantity.ToString();
        }

        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var invoiceAndRemainItems= await _invoiceService.getInvoiceWithItemsQuantityAvilableForReturn(ToInt32(txtPrevId.Text), CurrentUser.Permissions);
                _prevInvoice=invoiceAndRemainItems.Invoice;
                if (_prevInvoice==null)
                {
                    throw new Exception("don't found");
                }
                if (_prevInvoice.TypeId!=(byte)enInvoiceType.Sale)
                {
                    _prevInvoice=null;
                    throw new Exception("the prev invoice wasn't sale");
                }
                var _RemainItems=invoiceAndRemainItems.RemainItems;
                if(_RemainItems==null)
                    throw new Exception("the prev invoice wasn't any Items Avilable To Return");
                foreach (var item in _RemainItems)
                {
                    
                    _AddItems.Add(new InvoiceItemViewModel( new InvoiceItemAddDTO(item.BatchId,(decimal)item.SalePrice,null,item.Quantity), item.ProductName));
                }
                loadDataOn_dataGridView();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gbCurrentItem.Visible = true;
            CopyItemEditInfoTo_gbCurrentItem();
            btnConfirm.Tag="Edit";
            
        }

      

        private void DeleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            var item = _AddItems[index];
            _AddItems.Remove(item);
            loadDataOn_dataGridView();
      
        }

        private void ExtractNewItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gbCurrentItem.Visible = true;
            CopyItemEditInfoTo_gbCurrentItem();
            btnConfirm.Tag="Extract";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            var item = _AddItems[(int)gbCurrentItem.Tag];
            decimal newQuantity = ToDecimal(txtQuantity.Text);
            if (newQuantity<=0)
            {
                gbCurrentItem.Visible =false;
                MessageBox.Show("the zero or less than zero quantity  is not avilable in editing or Extracting new Item");
                return;
            }
            if (btnConfirm.Tag.ToString()=="Edit")
            {
                if (item.Item.Quantity<newQuantity)
                {
                    MessageBox.Show("this Quantity is not avilable");
          
                    return;
                }
                item.Item.Quantity =newQuantity;
                item.Item.PurchasePrice= ToDecimal(txtPurchasPrice.Text);
                loadDataOn_dataGridView();
                gbCurrentItem.Visible = false;
            }
            else if (btnConfirm.Tag.ToString()=="Extract")
            {
                if (item.Item.Quantity<=newQuantity)
                {
                    MessageBox.Show("this Quantity is not avilable to Extract");
                    gbCurrentItem.Visible =false;
                    return;
                }
                if (item.Item.PurchasePrice==ToDecimal(txtPurchasPrice.Text))
                {
                    MessageBox.Show("its the same Purchase price Edit Instead Extract");
                    gbCurrentItem.Visible =false;
                    return;
                }

                item.Item.Quantity-=newQuantity;
                var newItem = new InvoiceItemViewModel(new InvoiceItemAddDTO(item.Item.BatchId, ToDecimal(txtPurchasPrice.Text), null, newQuantity), item.ProductName);
                _AddItems.Add(newItem);
                loadDataOn_dataGridView();
                gbCurrentItem.Visible = false;
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var Items = _AddItems.Select(n => n.Item).ToList();
                int invoiceId = await _invoiceService.AddReturnSaleInvoice(new InvoiceAddDTO((byte)enInvoiceType.ReturnSale,DateTime.Now,txtNotes.Text,_prevInvoice.InvoiceId,CurrentUser.UserId), Items
                 , CurrentUser.Permissions);
                if (invoiceId>0)
                {
                    lblInvoiceId.Text = invoiceId.ToString();
                }
                else
                    throw new Exception("failed");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
