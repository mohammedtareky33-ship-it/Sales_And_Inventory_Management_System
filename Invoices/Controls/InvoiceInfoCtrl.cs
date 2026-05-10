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

namespace smallInventory.Invoices.Controls
{
    public partial class InvoiceInfoCtrl : UserControl
    {
        public InvoiceReadDTO Invoice;
        public void SetInvoice(InvoiceReadDTO invoice)
        {
            Invoice = invoice;
            if (Invoice==null)
            {
                lblDate.Text=lblInvoiceId.Text=lblNotes.Text=lblPrevInvoiceId.Text=lblTotalPurchase.Text=lblTotalSale.Text=lblType.Text=lblUserId.Text=lblUsername.Text="???";
                return;
            }
            if (invoice.TypeId==(byte)InvoiceTypes.enInvoiceType.Expenses)
            { dataGridView1.Visible = false;
            }
            lblInvoiceId.Text=Invoice.InvoiceId.ToString();
            lblNotes.Text=Invoice.Notes;
            lblDate.Text=Invoice.InvoiceDateTime.ToString();
            lblPrevInvoiceId.Text =Invoice.PrevInvoiceId.ToString();
            lblTotalPurchase.Text=Invoice.TotalPurchasePrice.ToString();
            lblTotalSale.Text =Invoice.TotalSalePrice.ToString();
            lblUserId.Text=Invoice.CreatedByUserId.ToString();
            lblUsername.Text=Invoice.CreatedByUserName;
            lblType.Text=InvoiceTypes.TypesMap[(InvoiceTypes.enInvoiceType)Invoice.TypeId];
            loadInvoiceItemsOn_dataGridView();

        }
        void loadInvoiceItemsOn_dataGridView()
        {
            var items = Invoice.Items;
            decimal? TotalSalePrice = 0;
            decimal TotalPurchasePrice = 0;
            foreach (var item in items)
            {
                decimal? salePrice=item.SalePrice;
                decimal purchasePrice=item.PurchasePrice;
                decimal quantity=item.Quantity; 
                decimal? totSalePriceItem=salePrice*quantity;
                decimal totPurchasePriceItem=purchasePrice*quantity;    
                dataGridView1.Rows.Add(item.ProductName,item.BatchId,purchasePrice,salePrice,quantity,totPurchasePriceItem ,totSalePriceItem);
                TotalPurchasePrice+=totPurchasePriceItem;
                TotalSalePrice+=totSalePriceItem;
            }
        }
        public InvoiceInfoCtrl()
        {
            InitializeComponent();
        }

        private void InvoiceInfoCtrl_Load(object sender, EventArgs e)
        {

        }
    }
}
