
using DVLD.Licenses.International_License;
using DVLD.People;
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

namespace DVLD.Drivers
{
    public partial class frmListDrivers : Form
    {

        private DataTable dtAllDrivers;


        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            dtAllDrivers=clsDriver.GetAllDrivers();
            dgvDrivers.DataSource= dtAllDrivers;
            lblRecordsCount.Text=dgvDrivers.Rows.Count.ToString();  
            if(dgvDrivers.Rows.Count > 0 )
            {
                dgvDrivers.Columns[0].HeaderText = "Driver ID";
                dgvDrivers.Columns[0].Width = 120;

                dgvDrivers.Columns[1].HeaderText = "Person ID";
                dgvDrivers.Columns[1].Width = 120;

                dgvDrivers.Columns[2].HeaderText = "National No.";
                dgvDrivers.Columns[2].Width = 140;

                dgvDrivers.Columns[3].HeaderText = "Full Name";
                dgvDrivers.Columns[3].Width = 320;

                dgvDrivers.Columns[4].HeaderText = "Date";
                dgvDrivers.Columns[4].Width = 170;

                dgvDrivers.Columns[5].HeaderText = "Active Licenses";
                dgvDrivers.Columns[5].Width = 100;


            }
          
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if(cbFilterBy.Text=="None")
                txtFilterValue.Enabled= false;
            else
                txtFilterValue.Enabled= true;
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColmun="";
            switch (cbFilterBy.Text)
            {
                case "Person ID":
                    FilterColmun = "PersonID";
                    break;
                case "Driver ID":
                    FilterColmun = "DriverID";
                    break;
                case "National No":
                    FilterColmun = "NationalNo";
                    break;
                case "Full Name":
                    FilterColmun = "FullName";
                    break;
                default:
                    FilterColmun = "None";
                    break;
            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColmun == "None")
            {
                dtAllDrivers.DefaultView.RowFilter = "";
                lblRecordsCount.Text=dgvDrivers.Rows.Count.ToString();
                return;
            }

            if (FilterColmun != "FullName" && FilterColmun != "NationalNo")
                dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColmun, txtFilterValue.Text.Trim());
            else
                dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'",FilterColmun,txtFilterValue.Text.Trim());


                lblRecordsCount.Text = dgvDrivers.Rows.Count.ToString();
            
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFilterBy.Text=="Person ID"||cbFilterBy.Text=="Driver ID")
                e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm=new frmShowPersonInfo((int)dgvDrivers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();

            frmListDrivers_Load(null,null);
        }

      
        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory frm=new frmShowPersonLicenseHistory((int)dgvDrivers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            
        }
    }
}
