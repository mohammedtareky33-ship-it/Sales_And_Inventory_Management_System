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
    public partial class MainInvoicesScreen : Form
    {
        public MainInvoicesScreen()
        {
            InitializeComponent();
        }

        private void BtnShowAll_Click(object sender, EventArgs e)
        {
            ShowAllInvoicesScreen  showAllInvoicesScreen = new ShowAllInvoicesScreen();
            showAllInvoicesScreen.ShowDialog();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AddInvoiceScreen addInvoiceScreen = new AddInvoiceScreen();
            addInvoiceScreen.ShowDialog();
        }
    }
}
