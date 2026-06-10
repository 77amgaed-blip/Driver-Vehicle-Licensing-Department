
using DVLD.People;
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
using System.Xml.Linq;


namespace DVLD.Controls
{
    public partial class ctrlPersonCard : UserControl
    {
      private  clsPerson _Person;
        private int _PersonID=-1;

        public int PersonID
        {
            get { return _PersonID;}
        }
        public clsPerson SelectedPersonInfo
        {
            get { return _Person; }
        }

        public void ResetPersonInfo()
        {
            _PersonID = -1;
            lblPersonID.Text = "[????]";
            lblFullName.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblGendor.Text = "[????]";
            lblAddress.Text = "[????]";
            lblDateOfBirth.Text = "[????]";
            lblCountry.Text = "[????]";
            lblPhone.Text = "[????]";
            lblEmail.Text = "[????]";
            pbGendor.Image = Resources.Male_512;
            pbPersonImage.Image = Resources.Male_512 ;
        }
        private void _LoadPersonImage()
        {
            if (_Person.Gendor == 0)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }
            string ImagePath=_Person.ImagePath;
            if (ImagePath != "")
            {
                if(File.Exists(ImagePath)) 
                pbPersonImage.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Find this image: "+ImagePath,"Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void _FillPersonInfo()
        {
            llEditPersonInfo.Enabled = true;
            _PersonID = _Person.PersonID;
            lblPersonID.Text=_Person.PersonID.ToString();
            lblFullName.Text = _Person.FullName;
            lblNationalNo.Text= _Person.NationalNo;
            lblGendor.Text = _Person.Gendor == 0 ? "Male" : "Female";
            lblAddress.Text = _Person.Address;
            lblPhone.Text= _Person.Phone;
            lblEmail.Text= _Person.Email;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lblCountry.Text = clsCountry.Find(_Person.NationalityCountryID).CountryName;
            _LoadPersonImage();

        }
        public void LoadPersonInfo(int PersonID)
        {
            _PersonID=PersonID;
            _Person=clsPerson.Find(PersonID);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person With ID: "+PersonID.ToString(),"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            _FillPersonInfo();

        }
        public void LoadPersonInfo(string NationalNo)
        {

            _Person = clsPerson.Find(NationalNo);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person With NationalNo: " + NationalNo, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillPersonInfo();
        }

       
        public ctrlPersonCard()
        {
            InitializeComponent();
        }

        
        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson frm=new frmAddUpdatePerson(_PersonID);
            frm.ShowDialog();

            //refresh
            LoadPersonInfo(_PersonID);
           
        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
