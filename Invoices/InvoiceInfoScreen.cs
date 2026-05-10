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

namespace smallInventory.Invoices
{
    public partial class InvoiceInfoScreen : Form
    {
        InvoiceReadDTO _Invoice;
        public InvoiceInfoScreen(InvoiceReadDTO invoice)
        {
            InitializeComponent();
            _Invoice = invoice;
        }

        private void InvoiceInfoScreen_Load(object sender, EventArgs e)
        {
            invoiceInfoCtrl1.SetInvoice(_Invoice);
        }

        private void InvoiceInfoCtrl1_Load(object sender, EventArgs e)
        {

        }
    }
}
