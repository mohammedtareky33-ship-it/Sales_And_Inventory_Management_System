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

namespace smallInventory.Users.Forms
{
    public partial class frmLoginScreen : Form
    {
        UserService userService=new UserService();
        public frmLoginScreen()
        {
            InitializeComponent();
        }

        private void FrmLoginScreen_Load(object sender, EventArgs e)
        {

        }
       async Task< bool> Login()
        {
            UserReadDTO currentUser=await userService.getUserForLogin(txtUsername.Text.Trim(), txtPassword.Text);
            if (currentUser != null) {
            
            ClsGlobal.CurrentUser = currentUser;
                return true;
            }
            return false;
        }

        private async void Button1_Click(object sender, EventArgs e)
        {
          
            if (await Login())
            {
                this.Hide();
                MainForm mainForm = new MainForm();
                mainForm.FormClosed+=(x,y) => {ClsGlobal.CurrentUser=null; this.Show(); };
                mainForm.ShowDialog();
            }
            else {
                MessageBox.Show("Login Failed Incorrect Username and Password");
            }
        }
    }
}
