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
    public partial class UsersMainScreen : Form
    {
        public UsersMainScreen()
        {
            InitializeComponent();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Add_UpdateScreen add_Update_ReadScreen = new Add_UpdateScreen();
            add_Update_ReadScreen.ShowDialog();
        }

        private void BtnFind_Click(object sender, EventArgs e)
        {
            FindUserScreen find_UserScreen = new FindUserScreen();
            find_UserScreen.ShowDialog();
        }

        private void BtnShowUsers_Click(object sender, EventArgs e)
        {
            ShowUsersScreen showUsersScreen = new ShowUsersScreen();
            showUsersScreen.ShowDialog();
        }
    }
}
