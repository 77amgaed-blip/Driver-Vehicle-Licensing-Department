
using DVLD.Properties;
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
using static DVLD_Business.clsTestType;


namespace DVLD.Tests
{
    public partial class frmListTestAppointments: Form
    {
        private DataTable _dtLicenseTestAppointments;
        private int _LocalDrivingLicenseAppointmentID;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        

        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestTypeID)
            {
                case enTestType.VisionTest:
                    {
                        pbTestTypeImage.Image = Resources.Vision_512;
                        lblTitle.Text = "Vision Test Appointment";
                        this.Text = lblTitle.Text;
                        break;
                    }
                case enTestType.WrittenTest:
                    {
                        pbTestTypeImage.Image = Resources.Written_Test_512;
                        lblTitle.Text = "Written Test Appointment";
                        this.Text = lblTitle.Text;
                        break;
                    }
                case enTestType.StreetTest:
                    {
                        pbTestTypeImage.Image = Resources.driving_test_512;
                        lblTitle.Text = "street Test Appointment";
                        this.Text = lblTitle.Text;
                        break;
                    }
               
            }
        }

        public frmListTestAppointments(int LocalDrivingLicenseApplicationID,clsTestType.enTestType TestTypeID)
        {
            InitializeComponent();
            _LocalDrivingLicenseAppointmentID = LocalDrivingLicenseApplicationID;
            _TestTypeID = TestTypeID;
           

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           this.Close();
        }

       
        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();

            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoLocalDrivingApplicationID(_LocalDrivingLicenseAppointmentID);
            _dtLicenseTestAppointments=clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseAppointmentID,_TestTypeID);

            dgvLicenseTestAppointments.DataSource = _dtLicenseTestAppointments;
            lblRecordsCount.Text=dgvLicenseTestAppointments.Rows.Count.ToString();

            if(dgvLicenseTestAppointments.Rows.Count>0 )
            {
                dgvLicenseTestAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvLicenseTestAppointments.Columns[0].Width = 150;

                dgvLicenseTestAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvLicenseTestAppointments.Columns[1].Width = 200;

                dgvLicenseTestAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvLicenseTestAppointments.Columns[2].Width = 150;

                dgvLicenseTestAppointments.Columns[3].HeaderText = "Is Locked";
                dgvLicenseTestAppointments.Columns[3].Width = 100;
            }


        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseAppointmentID);
            if (localDrivingLicenseApplication.IsThereAnActiveScheduledTest(_TestTypeID))
            {
                MessageBox.Show("Person Already have an active appointment for this test, You cannot add new appointment", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTests LastTest = localDrivingLicenseApplication.GetLastTestPerTestType(_TestTypeID);

            if (LastTest == null)
            {
                frmScheduleTest frm1 = new frmScheduleTest(_LocalDrivingLicenseAppointmentID, _TestTypeID);
                frm1.ShowDialog();
                frmListTestAppointments_Load(null, null);
                return;
            }

            //if person already passed the test he cannot retak it.
            if (LastTest.TestResult == true)
            {
                MessageBox.Show("This person already passed this test before, you can only retake faild test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmScheduleTest frm2 = new frmScheduleTest
                (LastTest.TestAppointmentInfo.LocalDrivingLicenseApplicationID, _TestTypeID);
            frm2.ShowDialog();
            frmListTestAppointments_Load(null, null);


        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID=(int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;
            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseAppointmentID, _TestTypeID, TestAppointmentID);
            frm.ShowDialog();
            frmListTestAppointments_Load(null, null);

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;

            frmTakeTest frm = new frmTakeTest(TestAppointmentID,_TestTypeID);
            frm.ShowDialog();
            frmListTestAppointments_Load(null, null);
        }

        private void CtrlDrivingLicenseApplicationInfo1_Load(object sender, EventArgs e)
        {

        }

        private void LblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
