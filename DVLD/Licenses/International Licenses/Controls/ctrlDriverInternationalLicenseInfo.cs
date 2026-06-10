
using DVLD.Classes;
using DVLD.Properties;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace DVLD.Licenses.International_Licenses.Controls
{
    public partial class ctrlDriverInternationalLicenseInfo : UserControl
    {
        private int _InternationalLicenseID;
        private clsInternationalLicense _InternationalLicense;
        public ctrlDriverInternationalLicenseInfo()
        {
            InitializeComponent();
        }

        public int InternationalLicenseID
        {
            get { return _InternationalLicenseID; }

        }
         
        private void LoadPersonImage()
        {
            if (_InternationalLicense.DriverInfo.PersonInfo.Gendor == 0)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;
            string ImgaePath = _InternationalLicense.DriverInfo.PersonInfo.ImagePath;
            if(ImgaePath != "")
            {
                if (File.Exists(ImgaePath))
                {
                    pbPersonImage.Load(ImgaePath);
                }
                else
                    MessageBox.Show("Could not find this image: = " + ImgaePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public void LoadInfo(int InternationalLicenseID)
        {
            _InternationalLicenseID = InternationalLicenseID;

            _InternationalLicense=clsInternationalLicense.Find(InternationalLicenseID);
            if (_InternationalLicense == null)
            {
                MessageBox.Show("Could not find Internationa License ID = " + _InternationalLicenseID.ToString(),
                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }

            lblFullName.Text = _InternationalLicense.DriverInfo.PersonInfo.FullName;
            lblInternationalLicenseID.Text=_InternationalLicenseID.ToString();
            lblLocalLicenseID.Text=_InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lblNationalNo.Text=_InternationalLicense.DriverInfo.PersonInfo.NationalNo;
            lblGendor.Text = _InternationalLicense.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
            lblIssueDate.Text=clsFormat.DateToShort(_InternationalLicense.IssueDate);
            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString ();
            lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = clsFormat.DateToShort(_InternationalLicense.DriverInfo.PersonInfo.DateOfBirth);
            lblDriverID.Text=_InternationalLicense.DriverID.ToString();

            lblExpirationDate.Text=clsFormat.DateToShort(_InternationalLicense.ExpirationDate);

            LoadPersonImage();

        }
        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void CtrlDriverInternationalLicenseInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
