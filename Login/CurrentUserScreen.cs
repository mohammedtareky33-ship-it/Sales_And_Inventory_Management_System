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

namespace smallInventory.Login
{
    public partial class CurrentUserScreen : Form
    {
        UserReadDTO _user;
        UserService _userService=new UserService();
        public CurrentUserScreen(UserReadDTO user)
        {
            InitializeComponent();
            _user = user;
        }

        private void CurrentUserScreen_Load(object sender, EventArgs e)
        {
            ctrlUserInfo1.User=_user;
            VisibleUpdatePassFields(false);
        }

        private  void BtnShowUpdate_Click(object sender, EventArgs e)
        {
            VisibleUpdatePassFields(true);
        }
        void VisibleUpdatePassFields(bool visible)
        {
            txtCurrentPassword.Visible=txtnewPassword.Visible=btnSave.Visible=label1.Visible=label2.Visible=visible;
        }
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            VisibleUpdatePassFields(false);
            try
            {
                if (await _userService.UpdatePassword(new UserUpdatePasswordDTO(_user.UserId, txtnewPassword.Text), txtCurrentPassword.Text))
                {
                    MessageBox.Show("updated is done");
                }
                else
                    throw new Exception("Update operation is failed");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void CtrlUserInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
