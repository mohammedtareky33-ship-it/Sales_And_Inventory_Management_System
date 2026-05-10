
using smallInventory.Invoices;
using smallInventory.Login;
using smallInventory.NewFolder1;
using smallInventory.Products;
using smallInventory.Users.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smallInventory
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void BtnUsers_Click(object sender, EventArgs e)
        {
            UsersMainScreen usersMainScreen = new UsersMainScreen();
            usersMainScreen.ShowDialog();
        }

        private void BtnCurrentUser_Click(object sender, EventArgs e)
        {
            CurrentUserScreen currentUserScreen = new CurrentUserScreen(ClsGlobal.CurrentUser);
            currentUserScreen.ShowDialog();
        }

        private void BtnProduct_Click(object sender, EventArgs e)
        {
            ProductsMainScreen productsMainScreen = new ProductsMainScreen();
            productsMainScreen.ShowDialog();
        }

        private void BtnInvoices_Click(object sender, EventArgs e)
        {
            MainInvoicesScreen invoicesMainScreen = new MainInvoicesScreen();
            invoicesMainScreen.ShowDialog();
        }

        private void BtnReports_Click(object sender, EventArgs e)
        {
            CashFlowReport cashFlowReport = new CashFlowReport();
            cashFlowReport.ShowDialog();
        }
    }
}
