using smallInventory.Invoices.InvoiceTypesAddScreen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smallInventory.Invoices
{
    public partial class AddInvoiceScreen : Form
    {
        public AddInvoiceScreen()
        {
            InitializeComponent();
        }

        private void AddInvoiceScreen_Load(object sender, EventArgs e)
        {

        }

        private void BtnPurchase_Click(object sender, EventArgs e)
        {
            AddPurchaseScreen addPurchaseScreen = new AddPurchaseScreen();
            addPurchaseScreen.ShowDialog();
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            AddSaleScreen addSaleScreen = new AddSaleScreen();  
            addSaleScreen.ShowDialog();
        }

        private void BtnReturnPurchase_Click(object sender, EventArgs e)
        {
            AddReturnPurchaseScreen addReturnPurchaseScreen = new AddReturnPurchaseScreen();    
            addReturnPurchaseScreen.ShowDialog();
        }

        private void BtnReturnSale_Click(object sender, EventArgs e)
        {
            AddReturnSaleScreen addReturnSaleScreen = new AddReturnSaleScreen();
            addReturnSaleScreen.ShowDialog();
        }

        private void BtnExpenses_Click(object sender, EventArgs e)
        {
            AddExpensesInvoiceScreen addExpensesInvoiceScreen = new AddExpensesInvoiceScreen();
            addExpensesInvoiceScreen.ShowDialog();
        }
    }
}
