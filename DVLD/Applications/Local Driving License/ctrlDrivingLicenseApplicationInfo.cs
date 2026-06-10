using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using DVLD_Business;
using DVLD.DriverLicense;

namespace DVLD.Controls.ApplicationControls
{
    public partial class ctrlDrivingLicenseApplicationInfo: UserControl
    {
        private clsLocalDrivingLicenseApplication _localDrivingLicenseApplication;

        private int _localDrivingLicenseApplicationID = -1;
        private int _LicenseID;

        public int LocalDrivingLicenseApplicationID
        {
            get {  return _localDrivingLicenseApplicationID;}
        }
       
        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        
        private void _ResetLocalDrivingLicenseApplicationInfo()
        {
            _localDrivingLicenseApplicationID = -1;
            ctrlApplicationBasicInfo1.ResetApplicationInfo();
            lblLocalDrivingLicenseApplicationID.Text = "[????]";
            lblAppliedFor.Text = "[????]";


        }

       
        private void _FillLocalDrivingLicenseApplicationInfo()
        {
            _LicenseID = _LicenseID = _localDrivingLicenseApplication.GetActiveLicenseID();

            llShowLicenceInfo.Enabled=(_LicenseID!=-1);
            lblLocalDrivingLicenseApplicationID.Text=_localDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblPassedTests.Text = _localDrivingLicenseApplication.GetPassedTestCount().ToString()+"/3";
            lblAppliedFor.Text = clsLicenseClass.Find( _localDrivingLicenseApplication.LicenseClassID).ClassName ;
            
             ctrlApplicationBasicInfo1.LoadApplicationInfo(_localDrivingLicenseApplication.ApplicationID);


        }

        public void LoadApplicationInfoLocalDrivingApplicationID(int LocalDrivingLicenseAppLicationID)
        {
            _localDrivingLicenseApplication=clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseAppLicationID);
            if (_localDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();
                MessageBox.Show("No Application with LocalDrivingLicenseAppLicationID = " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillLocalDrivingLicenseApplicationInfo();
        }
        public void LoadApplicationInfoByApplicationID(int ApplicationID)
        {
            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(ApplicationID);

            if( _localDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();
                MessageBox.Show("No Application with ApplicationID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillLocalDrivingLicenseApplicationInfo();
        }




        

        private void llShowLicenceInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm=new frmShowLicenseInfo(_localDrivingLicenseApplication.GetActiveLicenseID());
            frm.ShowDialog();

        }

        private void CtrlApplicationBasicInfo1_Load(object sender, EventArgs e)
        {

        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void CtrlDrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
