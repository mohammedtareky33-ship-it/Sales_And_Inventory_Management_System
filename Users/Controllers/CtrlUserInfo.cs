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

namespace smallInventory.Users.Controllers
{
    public partial class CtrlUserInfo : UserControl
    {
     void setUser()
        {
            if (_User==null)
            {
                lblUserId.Text=lblUsername.Text=lblPermissions.Text=lblCreatedBy.Text="???";

            }
            else
            {
                lblUserId.Text = _User.UserId.ToString();
                lblUsername.Text = _User.UserName??"none";
                lblCreatedBy.Text=_User.CreatedByUsername??"none";
                lblPermissions.Text= $"[{string.Join(",", Permissions.getPermissionsStringList(_User.Permissions).ToArray())}]";
            }
        }
        UserReadDTO _User;
        public UserReadDTO User { get { return _User; } set { _User = value;setUser(); } }
      
        public CtrlUserInfo()
        {
            InitializeComponent();
        }

        private void CtrlUserInfo_Load(object sender, EventArgs e)
        {
            lblUserId.Text=lblUsername.Text=lblPermissions.Text=lblCreatedBy.Text="???";
        }

        private void LblPermissions_Click(object sender, EventArgs e)
        {

        }
    }
}
