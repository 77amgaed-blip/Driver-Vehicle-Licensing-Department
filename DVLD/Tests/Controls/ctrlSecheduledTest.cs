using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Business;
using DVLD.Properties;
using DVLD.Classes;


namespace DVLD.Tests
{
    public partial class ctrlSecheduledTest: UserControl
    {
        private clsTestType.enTestType _TestTypeID;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private clsTestAppointment _TestAppointmentInfo;
        private int _TestAppointmentID=-1;
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _TestID;

        public int TestAppointmentID
        {
            get { return _TestAppointmentID; }
        }
        public int TestID
        {
            get { return _TestID; }
        }
        public clsTestType.enTestType TestTypeID
        {
            get { return _TestTypeID; }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {
                    case clsTestType.enTestType.VisionTest:
                        {
                            pbTestTypeImage.Image = Resources.Vision_512;
                            gbTestType.Text = "Vision Test ";
                            
                            break;
                        }
                    case clsTestType.enTestType.WrittenTest:
                        {
                            pbTestTypeImage.Image = Resources.Vision_512;
                            gbTestType.Text = "Vision Test ";

                            break;
                        }
                    case clsTestType.enTestType.StreetTest:
                        {
                            pbTestTypeImage.Image = Resources.Vision_512;
                            gbTestType.Text = "Vision Test ";

                            break;
                        }
                   
                }
            }
        }

        public void LoadInfo(int TestAppointmentID)
        {
            _TestAppointmentID = TestAppointmentID;
            _TestAppointmentInfo = clsTestAppointment.Find(TestAppointmentID);

            if( _TestAppointmentInfo == null )
            {
                MessageBox.Show("Error: No  Appointment ID = " + _TestAppointmentID.ToString(),
                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _TestAppointmentID = -1;
                return;
            }
            _TestID = _TestAppointmentInfo.TestID;
            _LocalDrivingLicenseApplicationID = _TestAppointmentInfo.LocalDrivingLicenseApplicationID;
            _LocalDrivingLicenseApplication=clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _LocalDrivingLicenseApplicationID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblLocalDrivingLicenseAppID.Text=_LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            lblFullName.Text=_LocalDrivingLicenseApplication.PersonFullName;
            lblTrial.Text=_LocalDrivingLicenseApplication.TotalTrialsPerTest(TestTypeID).ToString();

            lblDate.Text = clsFormat.DateToShort(_TestAppointmentInfo.AppointmentDate);
            lblFees.Text=_TestAppointmentInfo.PaidFees.ToString();
            lblTestID.Text = (_TestAppointmentInfo.TestID == -1) ? "Not Taken Yet" : _TestAppointmentInfo.TestID.ToString();



        }




        public ctrlSecheduledTest()
        {
            InitializeComponent();
        }

        private void GbTestType_Enter(object sender, EventArgs e)
        {

        }

        private void CtrlSecheduledTest_Load(object sender, EventArgs e)
        {

        }
    }
}
