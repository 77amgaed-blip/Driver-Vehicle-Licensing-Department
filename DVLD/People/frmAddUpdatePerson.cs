using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.ConstrainedExecution;
using DVLD_Business;
using DVLD.Properties;
using DVLD.Classes;
using System.IO;

namespace DVLD.People
{
    public partial class frmAddUpdatePerson : Form
    {
        public delegate void DataBackEventHandler(object sender,int PersonID);
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew=0, Update=1}
        public enum enGendor { Male=0, Female=1}

        private enMode _Mode;
        private int _PersonID=-1;
        clsPerson _Person;



       

        public frmAddUpdatePerson()
        {
            InitializeComponent();
            _Mode= enMode.AddNew;
        }
        public frmAddUpdatePerson(int PersonID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _PersonID= PersonID;
        }
        private void _FillCountriesInComoboBox()
        {
            DataTable dtCountry=clsCountry.GetAllCountries();
            foreach (DataRow row in dtCountry.Rows)
            {
                cbCountry.Items.Add(row["CountryName"]);
            }
        }
        private void _ResetDefualtValues()
        {
            _FillCountriesInComoboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Person";
                _Person=new clsPerson();
            }
            else
                lblTitle.Text = "Update Person";


            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            rbMale.Checked = true;
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtNationalNo.Text = "";

            cbCountry.SelectedIndex = cbCountry.FindString("Yemen");
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;

            if (rbMale.Checked)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            llRemoveImage.Visible=(pbPersonImage.ImageLocation != null);




        }
        private void __LoadData()
        {
            _Person=clsPerson.Find(_PersonID);

            if ( _Person == null)
            {
                MessageBox.Show("No Person with ID"+_PersonID, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //this.Close();
                return;
            }
            lblPersonID.Text= _PersonID.ToString();
            txtFirstName.Text= _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text= _Person.LastName;
            txtAddress.Text= _Person.Address;
            txtPhone.Text= _Person.Phone;
            txtEmail.Text= _Person.Email;
            txtNationalNo.Text= _Person.NationalNo;
            dtpDateOfBirth.Value=_Person.DateOfBirth;
            cbCountry.SelectedIndex = cbCountry.FindString(_Person.CountryInfo.CountryName);

            if (_Person.Gendor == 0)
                rbMale.Checked = true;
            else
                rbFemale.Checked = true;

            if (_Person.ImagePath != "")
                pbPersonImage.ImageLocation = _Person.ImagePath ;

            llRemoveImage.Visible = (_Person.ImagePath != "");
        }

        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            if(_Mode==enMode.Update)
                __LoadData();
        }

        private bool _HandlePersonImage()
        {
            if (_Person.ImagePath != pbPersonImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    try
                    {
                        File.Delete(_Person.ImagePath);

                    }
                    catch (Exception)
                    {
                        //We could not delete the file
                        //log it leter
                    }
                }

                if (pbPersonImage.ImageLocation != null)
                {
                    string SourceImageFile=pbPersonImage.ImageLocation.ToString();
                    if(clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbPersonImage.ImageLocation=SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Erorr Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                
            }
            return true;
        }

  

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Pleas Insert All Box", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            if (!_HandlePersonImage())
            {
                MessageBox.Show( "Error Proessting is Photo ","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
              




            int NationalityCountryID = clsCountry.Find(cbCountry.Text).CountryID;


 
            _Person.FirstName=txtFirstName.Text.Trim();
            _Person.SecondName=txtSecondName.Text.Trim();
            _Person.LastName=txtLastName.Text.Trim();
            _Person.ThirdName=txtThirdName.Text.Trim();
            _Person.LastName= txtLastName.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.NationalityCountryID= NationalityCountryID;
            _Person.Address = txtAddress.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();

            if (rbMale.Checked)
            {
                _Person.Gendor = (short)enGendor.Male;
            }
            else 
                _Person.Gendor=(short)enGendor.Female;

            if (pbPersonImage.ImageLocation != null)
                _Person.ImagePath = pbPersonImage.ImageLocation.ToString();
            else
                _Person.ImagePath = "";
            if (_Person.Save())
            {
                lblPersonID.Text = _Person.PersonID.ToString();
                lblTitle.Text = "Update Person";
                _Mode = enMode.Update;
                MessageBox.Show("تم الحفظ بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //****
                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
                MessageBox.Show("لم يتم الحفظ ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image File|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                pbPersonImage.Load(selectedFilePath);
                llRemoveImage.Visible = true;
            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;

            if(rbMale.Checked) 
                pbPersonImage.Image=Resources.Male_512;
            else
                pbPersonImage.Image=Resources.Female_512;

            llRemoveImage.Visible=false;
           
        }

        private void rbFemale_Click(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null) {
                pbPersonImage.Image = Resources.Female_512;
            }
        }

        private void rbMale_Click(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
        }

        private void ValidateEmptyTextBox(object sender,CancelEventArgs e)
        {
           TextBox Temp = (TextBox)sender;
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This faild is requird");

            }
            else
                errorProvider1.SetError(Temp, null);

        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmail.Text.Trim() == "")
                return;

            if (!clsValidatoin.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Invalid Email Address Format!");

            }
            else
            {
                //e.Cancel=false;
                errorProvider1.SetError(txtEmail, null);
            }

        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This field is required");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtNationalNo, null);
            }

            if (txtNationalNo.Text.Trim() != _Person.NationalNo && clsPerson.isPersonExist(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "National is has for anothoer Person");

            }
            else
                errorProvider1.SetError(txtNationalNo, null);

        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void RbMale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void RbFemale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TxtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
        }
    }
}
