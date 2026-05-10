using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedLayer;
using System.Windows.Forms;
using BuisnessLayer;
namespace smallInventory.Users.Forms
{
    public partial class Add_UpdateScreen : Form
    {
        enMode _Mode;
       bool isUpdateOperationFirstInForm=false;
        int UserId;
        UserAddDTO _UserAdd;
        UserService userService = new UserService();
        UserUpdatePermissionDTO _UserUpdatePermission;
        UserReadDTO _UserRead;
        
        public Add_UpdateScreen()
        {
            InitializeComponent();
            _Mode = enMode.Add;

            UserId=-1;
        }
        public Add_UpdateScreen(UserReadDTO user)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            isUpdateOperationFirstInForm = true;
            _UserRead = user;
        }
        void setCheckBoxes()
        {
            Queue<KeyValuePair<Permissions.enPermissions, string>> permissions = new Queue<KeyValuePair<Permissions.enPermissions, string>>();
            foreach (var item in Permissions.PermissionsMap)
            {
                permissions.Enqueue(item);
            }
            foreach (var control in groupBox1.Controls)
            {
                if (control is CheckBox) {
                var permisssionItem=permissions.Dequeue();
                    var currentbox = (CheckBox)control;
                    currentbox.Name="chk"+permisssionItem.Key.ToString();
                    currentbox.Text=permisssionItem.Value;
                    currentbox.Tag=(int)permisssionItem.Key;
                        
                   }
            }
        }
        void setAddMode()
        {
            lblTitle.Text="Add Mode";
            lblUserId.Text="User Id=???";
        
            
        }
        void setUpdateMode()
        {
            lblTitle.Text="Update Mode";
            lblUserId.Text="User Id="+_UserRead.UserId.ToString();
            txtUsername.Text=_UserRead.UserName;
            txtPass.Enabled = false;
            txtConfirmPass.Enabled = false;
            txtPass.Visible = false;
            txtConfirmPass.Visible = false;
            txtUsername.Enabled = false;

            if (isUpdateOperationFirstInForm)
            {
                
                foreach (var ctrl in groupBox1.Controls)
                {
                    if(ctrl is CheckBox)
                    {
                        var currenCheckBox =ctrl as CheckBox;
                        if((_UserRead.Permissions&Convert.ToInt32(currenCheckBox.Tag))!=0)
                            currenCheckBox.Checked = true;
                        
                    }
                }
            }

        }

        void setMode() {
            groupBox1.Enabled = false;
            setCheckBoxes();
            switch (_Mode) {
                case enMode.Add:

                    setAddMode();
                    break;
                    case enMode.Update:
                    setUpdateMode();
                    break;
            }
        
        }
        int CalculatePermissions()
        {
            int permission = 0;
            if (rbAll.Checked) {
                return (int)Permissions.enPermissions.All;
            }
            if (rbNone.Checked)
            {
                return 0;
            }
            foreach (var control in groupBox1.Controls)
            {
                if (control is CheckBox)
                {
                    var currentChk=(CheckBox)control;
                    
                    if (currentChk.Checked)
                    permission+=Convert.ToInt32(currentChk.Tag);
                }
            }
            return permission;
        }

        private void Add_Update_ReadScreen_Load(object sender, EventArgs e)
        {
            setMode();
        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (_Mode==enMode.Add)
            {
               
                _UserAdd =new UserAddDTO(txtUsername.Text.Trim(), txtPass.Text,ClsGlobal.CurrentUser.UserId, CalculatePermissions());
                try
                {
                    UserId=await userService.Add(_UserAdd,ClsGlobal.CurrentUser.Permissions);
                    _UserRead=new UserReadDTO(UserId, _UserAdd.UserName, ClsGlobal.CurrentUser.CreatedByUserId, ClsGlobal.CurrentUser.UserName, _UserAdd.Permissions);
                    _Mode=enMode.Update;
                    setMode();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            if (_Mode==enMode.Update)
            {
                _UserUpdatePermission=new UserUpdatePermissionDTO(_UserRead.UserId,CalculatePermissions());
                try
                {
                    if (!await userService.UpdatePermissions(_UserUpdatePermission,ClsGlobal.CurrentUser.Permissions))
                        throw new Exception("Updated Failed");
                    MessageBox.Show("UpdatedDone");
                    isUpdateOperationFirstInForm=false;
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void RbAll_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Enabled = false;
        }

        private void RbNone_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Enabled=false;
        }

        private void RbChose_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Enabled=true;
        }
    }
}
