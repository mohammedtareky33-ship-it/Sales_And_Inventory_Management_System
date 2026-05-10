using BuisnessLayer;
using SharedLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smallInventory.Users.Forms
{
    public partial class ShowUsersScreen : Form
    {
        (List<UserReadDTO> users, int TotalUsersCount) users;
        UserService userService=new UserService();
        int TotalCount;

        public ShowUsersScreen()
        {
            InitializeComponent();
         
        }
        async Task LoadUsers(int pageNum)
        {
            users=(await userService.getUserList(pageNum,2,ClsGlobal.CurrentUser.Permissions));
           
        }
        private  void ShowUsers_Load(object sender, EventArgs e)
        {
            CbPages.Items.Add(1);
            CbPages.SelectedIndex = 0;
         

        }
        void FillCbPages()
        {
            CbPages.Items.Clear();
            int numberOfPages = (int)Math.Ceiling(TotalCount/2.0);
            for (int i = 1; i<=numberOfPages; i++)
            {
                CbPages.Items.Add(i);
            }
        }
        void DataViewFill()
        {
            dataGridView1.Rows.Clear();
            foreach (var item in users.users)
            {
                dataGridView1.Rows.Add(item.UserId, item.UserName, item.CreatedByUsername);
            }
        }
        void stopEventonSelectedPageChanged(int selectedIndex)
        {
            CbPages.SelectedIndexChanged-=ComboBox1_SelectedIndexChanged;
            CbPages.SelectedIndex=selectedIndex;
            CbPages.SelectedIndexChanged+=ComboBox1_SelectedIndexChanged;
        }
        private async void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
              
            int pageNum = CbPages.SelectedIndex+1;
           
            try
            {
                await LoadUsers(pageNum);
            }
            catch (Exception ex) {
            MessageBox.Show(ex.Message);
            }

            DataViewFill();

            if(users.TotalUsersCount==TotalCount) return;
            TotalCount = users.TotalUsersCount;
            FillCbPages();
            stopEventonSelectedPageChanged(pageNum-1);
        }
    }
}
