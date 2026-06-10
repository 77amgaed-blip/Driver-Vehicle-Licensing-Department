
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Controls
{
    public partial class ctrlUserCard : UserControl
    {

      private  int _UserID = -1;
        public int UserID
        {
            get { return _UserID; }
        }


        private clsUser _UserInfo;
       
        public void ResetUserInfo()
        {
            _UserID = -1;
            lblUserID.Text = "???";
            lblUserName.Text = "???";
            lblIsActive.Text = "???";

        }
        private void FillUserInfo()
        {
            _UserID = _UserInfo.UserID;
            lblUserID.Text = _UserInfo.UserID.ToString();
            lblUserName.Text = _UserInfo.UserName;
            if (_UserInfo.IsActive)
                lblIsActive.Text = "Yes";
            else
                lblIsActive.Text = "No";

            ctrlPersonCard1.LoadPersonInfo(_UserInfo.PersonID);

            
         }
        public void LoadUserInfo(int UserID)
        {
            _UserID=UserID;
            _UserInfo = clsUser.FindUserByUserID(UserID);
            if (_UserInfo == null) {
                ResetUserInfo();
                MessageBox.Show("No User With ID [" + UserID + "]", "Found User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FillUserInfo();
        }



        public ctrlUserCard()
        {
            InitializeComponent();
          
        }

       
       

        private void CtrlPersonCard1_Load(object sender, EventArgs e)
        {

        }

        private void CtrlUserCard_Load(object sender, EventArgs e)
        {
          


        }
    }
}
