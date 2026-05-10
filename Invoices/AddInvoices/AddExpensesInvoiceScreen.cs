using BuisnessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SharedLayer;
namespace smallInventory.Invoices.InvoiceTypesAddScreen
{
    public partial class AddExpensesInvoiceScreen : Form
    {
        InvoiceService _invoiceService=new InvoiceService();
        public AddExpensesInvoiceScreen()
        {
            InitializeComponent();
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int invoiceId = await _invoiceService.AddExpenseInvoice(new InvoiceAddDTO((byte)InvoiceTypes.enInvoiceType.Expenses, DateTime.Now, Convert.ToDecimal(txtExpenses.Text), txtNotes.Text, ClsGlobal.CurrentUser.UserId), ClsGlobal.CurrentUser.Permissions);
                lblInvoiceId.Text = invoiceId.ToString();
            }
            catch(Exception ex) {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void AddExpensesInvoiceScreen_Load(object sender, EventArgs e)
        {
            txtExpenses.KeyPress+=UI_Utilies.OnlyNumbersOnTextBox;
        }
    }
}
