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
    public partial class FindUserScreen : Form
    {
        UserService userService=new UserService();
        UserReadDTO user = null;
        public FindUserScreen()
        {
            InitializeComponent();
        }

        private void FindUser_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }

        private async void BtnSearch_Click(object sender, EventArgs e)
        {
          
            if (comboBox1.SelectedIndex == 0) {
                 user =await userService.getUser(Convert.ToInt32(txtSearch.Text),ClsGlobal.CurrentUser.Permissions);

            }
          else  if (comboBox1.SelectedIndex == 1)
            {
                 user =await userService.getUser(txtSearch.Text, ClsGlobal.CurrentUser.Permissions);

            }
            if (user==null)
            {
                ctrlUserInfo1.User = user;
                MessageBox.Show("not found");

                
            }
            else
            {
                ctrlUserInfo1.User= user;   
            }
        }

        private  void BtnUpdatePermissions_Click(object sender, EventArgs e)
        {
            if (user!=null) {
            Add_UpdateScreen add_UpdateScreen = new Add_UpdateScreen(user);
                add_UpdateScreen.ShowDialog();
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
         DialogResult result=   MessageBox.Show("Are you Sure", "Sure", MessageBoxButtons.YesNo);
            if (result==DialogResult.Yes)
            {
                try
                {
                    if (await userService.Delete(user.UserId))
                    {

                        MessageBox.Show("success");
                    }
                    else
                        throw new Exception("Failed");
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void TxtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(comboBox1.SelectedIndex == 0) 
            UI_Utilies.OnlyIntOnTextBox(sender, e);
        }
    }
}
