
using DVLD.Classes;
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

namespace DVLD.Applications
{
    public partial class frmEditApplicationType : Form
    {
        public enum enMode { AddNew=0,Update=1};
        private enMode _Mode;

        private int _ApplicationID;

        clsApplicationType _ApplicationTypeInfo;

        public frmEditApplicationType(int ApplicationID )
        {
            InitializeComponent();
            _ApplicationID = ApplicationID;
            _Mode = enMode.Update;

           

        }

        public frmEditApplicationType()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        private void _ResetDefultValue()
        {
            txtTitle.Text = "";
            txtFees.Text = "";
            lblApplicationTypeID.Text = "???";
        }
        private void _LoadData()
        {
            _ApplicationTypeInfo=clsApplicationType.Find(_ApplicationID);
            if(_ApplicationTypeInfo != null )
            {
                lblApplicationTypeID.Text=_ApplicationTypeInfo.ID.ToString();
                txtTitle.Text= _ApplicationTypeInfo.Title;
                txtFees.Text=_ApplicationTypeInfo.Fees.ToString();
            }
            else
            {
                MessageBox.Show("No Applecation with ID","Found ApplecationType",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();

            }

        }

        private void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            _ResetDefultValue();
            if (_Mode == enMode.Update)
            {
                _LoadData();
            }
          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
              
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _ApplicationTypeInfo.Title = txtTitle.Text.Trim();
            _ApplicationTypeInfo.Fees = Convert.ToSingle(txtFees.Text.Trim());


            if (_ApplicationTypeInfo.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Title cannot be empty!");
            }
            else
            {
                errorProvider1.SetError(txtTitle, null);
            }
            


        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Fees cannot be empty!");
            }
            else
            {
                errorProvider1.SetError(txtTitle, null);
            }

            if (!clsValidatoin.IsNumber(txtFees.Text.Trim()))
            {
                e.Cancel=true;

                errorProvider1.SetError(txtFees, "Plese Insert Fees Number");

            }

            else
            {
                errorProvider1.SetError(txtFees, null);
            }


        }

    }
}
