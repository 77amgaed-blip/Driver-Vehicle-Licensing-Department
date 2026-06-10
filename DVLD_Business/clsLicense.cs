using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLicense
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 };

        public clsDriver DriverInfo;
        public clsLicenseClass LicenseClassInfo;

        public int LicenseID {  get; set; }

        public int ApplicationID {  get; set; }
        public int DriverID {  get; set; }
        public int LicenseClassID { get; set; }
        public string Notes {  get; set; }
        public float PaidFees {  get; set; }
        public DateTime IssueDate {  get; set; }
        public DateTime ExpirationDate {  get; set; }
        public int CreatedByUserID {  get; set; }
        public bool IsActive {  get; set; }

        public enIssueReason IssueReason { get; set; }

        public string IssueReasonText
        {
            get
            {
                return GetIssueReasonText(this.IssueReason);
            }
        }

        public clsDetainedLicense DetainedInfo { get; set; }
        public bool IsDetained
        {
            get
            {
                return clsDetainedLicense.IsLicenseDetained(this.LicenseID);
            }
        }




        public clsLicense()

        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClassID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = true;
            this.IssueReason = enIssueReason.FirstTime;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;

        }

        public clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID,
         DateTime IssueDate, DateTime ExpirationDate, string Notes,
         float PaidFees, bool IsActive, enIssueReason IssueReason, int CreatedByUserID)
        {
            this.LicenseID= LicenseID;
            this.ApplicationID= ApplicationID;
            this.DriverID= DriverID;
            this.LicenseClassID= LicenseClassID;
            this.IssueDate= IssueDate;
            this.ExpirationDate= ExpirationDate;
            this.Notes = Notes;
            this.IsActive=IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID= CreatedByUserID;

            this.DriverInfo=clsDriver.FindByDriverID(this.DriverID);
            this.LicenseClassInfo = clsLicenseClass.Find(this.LicenseClassID);
            this.DetainedInfo = clsDetainedLicense.FindByLicenseID(this.LicenseID);

            Mode = enMode.Update;
        }

        private bool _AddNewLicense()
        {
         
            this.LicenseID = clsLicenseData.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClassID,
               this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees,
               this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);


            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {  

            return clsLicenseData.UpdateLicense(this.ApplicationID, this.LicenseID, this.DriverID, this.LicenseClassID,
               this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees,
               this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);
        }

        public static clsLicense Find(int LicenseID)
        {
            int ApplicationID = -1; int DriverID=-1; int LicenseClassID = -1;
            DateTime IssueDate = DateTime.Now;DateTime ExpirationDate = DateTime.Now;
            string Notse = "";float PaidFees = 0;bool IsActive = false;int CreatedByUserID = 1;
            byte IssueReason = 1;

            if(clsLicenseData.GetLicenseInfoByID(LicenseID,ref  ApplicationID,ref DriverID,ref LicenseClassID,ref IssueDate,
                ref ExpirationDate, ref Notse, ref PaidFees,ref IsActive,ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicense(LicenseID,ApplicationID,DriverID,LicenseClassID,IssueDate,ExpirationDate,Notse
                    ,PaidFees,IsActive,(enIssueReason)IssueReason,CreatedByUserID);
            }
            else
                return null;
        }
        public static DataTable GetAllLicenses()
        {
            return clsLicenseData.GetAllLicenses();

        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateLicense();

            }

            return false;
        }

        public static bool IsLicenseExistByPersonID(int PersonID,int LicenseClassID)
        {
            return GetActiveLicenseIDByPersonID(PersonID, LicenseClassID) != -1;
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID,int LicenseClassID)
        {
            return clsLicenseData.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }

        public static DataTable GetDriverLicenses(int DriverID)
        {
            return clsLicenseData.GetDriverLicenses(DriverID);
        }

        public bool IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }

        public bool DeactivateCurrentLicense()
        {
            return (clsLicenseData.DeactivateLicense(this.LicenseID));
        }


        //our need Method DetanidLicense  
        public int DetainLicense(float PaidFees,int CreatedByUserID)
        {
            clsDetainedLicense NewDetained=new clsDetainedLicense();
            NewDetained.LicenseID = this.LicenseID;
            NewDetained.FineFees =Convert.ToSingle( PaidFees);
            NewDetained.CreatedByUserID = CreatedByUserID;
            NewDetained.DetainDate = DateTime.Now;

           if(!NewDetained.Save())
            {
                return -1;
            }
            return NewDetained.DetainID;

        }


        //our need Method ReleaseDetainedLicense

        public bool ReleaseDetainedLicense(int ReleasedByUserID,ref int ApplicationID)
        {
            clsApplication application = new clsApplication();
            application.ApplicantPersonID=this.DriverInfo.PersonID;
            application.ApplicationDate = DateTime.Now;
            application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).Fees;
            application.ApplicationTypeID=(int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense;
            application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            application.LastStatusDate = DateTime.Now;
            application.CreatedByUserID = ReleasedByUserID;

            if (!application.Save())
            {
                ApplicationID = -1;
                return false;

            }

            ApplicationID=application.ApplicationID;

            return DetainedInfo.ReleaseDetainedLicense(ReleasedByUserID, application.ApplicationID);

        }





        public clsLicense RenewLicense(string Notes, int CreatedByUserID)
        {
            clsApplication Application = new clsApplication();
            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RenewDrivingLicense;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).Fees;

            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }


            clsLicense NewLicense=new clsLicense();

            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID=this.DriverID;
            NewLicense.LicenseClassID= this.LicenseClassID;
            NewLicense.IssueDate= DateTime.Now;
            int DefaultValidityLength=this.LicenseClassInfo.DefaultValidityLength;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(DefaultValidityLength);

            NewLicense.Notes=Notes;
            NewLicense.PaidFees = this.LicenseClassInfo.ClassFees;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
            NewLicense.CreatedByUserID= CreatedByUserID;

            if(!NewLicense.Save()) { 
                return null; 
            }

            //we need to deactivate the old License.
            DeactivateCurrentLicense();

            return NewLicense;

        }

        public clsLicense Replace(enIssueReason IssueReason,int CreatedByUserID)
        {
            clsApplication Application = new clsApplication();
            Application.ApplicantPersonID= Application.ApplicantPersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID=(IssueReason ==enIssueReason.DamagedReplacement)?
                (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense:
                (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find(Application.ApplicationTypeID).Fees;
            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense ReplesLicense= new clsLicense();
            ReplesLicense.ApplicationID= Application.ApplicationID;
            ReplesLicense.DriverID=this.DriverID;
            ReplesLicense.LicenseClassID= this.LicenseClassID;
            ReplesLicense.IssueDate =DateTime.Now;
            ReplesLicense.ExpirationDate = this.ExpirationDate;
            ReplesLicense.Notes= this.Notes;
            ReplesLicense.IsActive = true;
            ReplesLicense.PaidFees = 0;//No paidFees bucase It,s Replese License
            ReplesLicense.IssueReason = IssueReason;
            ReplesLicense.CreatedByUserID= CreatedByUserID;

            if (!Application.Save())
            {
                return null;

            }
            DeactivateCurrentLicense();

            return ReplesLicense;

        }







        public static string GetIssueReasonText(enIssueReason IssueReason)
        {

            switch (IssueReason)
            {
                case enIssueReason.FirstTime:
                    return "First Time";
                case enIssueReason.Renew:
                    return "Renew";
                case enIssueReason.DamagedReplacement:
                    return "Replacement for Damaged";
                case enIssueReason.LostReplacement:
                    return "Replacement for Lost";
                default:
                    return "First Time";
            }
        }

    }
}
