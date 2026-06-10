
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

namespace DVLD.Tests
{
    public partial class frmScheduleTest: Form
    {

        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        private int _TestAppointmentID = -1;
        public frmScheduleTest(int LocalDrivingLicenseapplicationID,clsTestType.enTestType TestTypeID,int TestAppointmentID=-1)
        {
            
            InitializeComponent();


            _LocalDrivingLicenseApplicationID= LocalDrivingLicenseapplicationID;
            _TestTypeID= TestTypeID;
            _TestAppointmentID= TestAppointmentID;
            
           

        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ctrlScheduleTest1.TestTypeID= _TestTypeID;
            ctrlScheduleTest1.LoadInfo(_LocalDrivingLicenseApplicationID,_TestAppointmentID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CtrlScheduleTest1_Load(object sender, EventArgs e)
        {

        }
    }
}
