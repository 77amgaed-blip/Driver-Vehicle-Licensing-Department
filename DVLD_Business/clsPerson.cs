using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;


namespace DVLD_Business
{
    public class clsPerson
    {
        public enum enMode { AddNew=0, UpdateNew=1}
        public enMode Mode=enMode.AddNew;

        public int PersonID {  get; set; }
        public string FirstName {  get; set; }
        public string SecondName {  get; set; }
        public string ThirdName {  get; set; }

        public string LastName { get; set; }

        public string FullName
        {
            get { return FirstName+" "+SecondName + " " + ThirdName + " " + LastName; }
        }
        public string NationalNo { get; set; }
        public DateTime DateOfBirth {  get; set; }
        public short Gendor {  get; set; }
        public string Address {  get; set; }
        public string Phone {  get; set; }
        public string Email {  get; set; }
        public int NationalityCountryID { get; set; }

        private string _ImagePath;

        public string ImagePath {
            get { return _ImagePath; }
            set { _ImagePath = value; }
        }
        public clsCountry CountryInfo;

        public clsPerson()
        {
            this.PersonID = -1;
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.NationalNo = "";
            this.Gendor = 0;
            this.DateOfBirth = DateTime.Now;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";
            Mode = enMode.AddNew;

           
        }

        private clsPerson(int PersonID,string FirstName,string SecondName,string ThirdName,string LastName,string NationalNo,
            DateTime DateOfBirth,short Gendor,string Address,string Phone,string Email,int NationalityCountryID,
            string ImagePath)
        {
            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.NationalNo = NationalNo;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            this.CountryInfo= clsCountry.Find(NationalityCountryID);
            Mode = enMode.UpdateNew;
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonData.AddNewPerson(this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.NationalNo,
                this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
            return (this.PersonID !=-1);
                
        }

        private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(this.PersonID, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.NationalNo,
              this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
        }

        public static clsPerson Find(int PersonID)
        {
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", NationalNo = "", Address = "", Phone = "",
                Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int NationalityCountryID = -1;
            short Gendor = 0;
            bool IsFound = clsPersonData.GetPersonInfoByID(PersonID, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                 ref NationalNo, ref Gendor, ref Address, ref Phone, ref Email, ref DateOfBirth,
                 ref NationalityCountryID, ref ImagePath);

            if (IsFound) {
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName, NationalNo,
                    DateOfBirth,Gendor,Address,Phone,Email,NationalityCountryID, ImagePath);
            }
            else
                return null;


        }

        public static clsPerson Find(string NationalNo)
        {
            int PersonID = -1;
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "",  Address = "", Phone = "",
                Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int NationalityCountryID = -1;
            short Gendor = 0;
            bool IsFound = clsPersonData.GetPersonInfoByNationalNo(NationalNo,ref PersonID,ref FirstName,ref SecondName,
                ref  ThirdName, ref LastName,ref DateOfBirth,ref Gendor,ref Address,ref Phone,ref Email,ref NationalityCountryID,ref ImagePath);

            if (IsFound)
            {
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName, NationalNo,
                    DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else
                return null;


        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.UpdateNew;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                    break;
                case enMode.UpdateNew:
                    return _UpdatePerson();

                    default:
                    return false;
            }
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPerson();
        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }

        public static bool isPersonExist(int PersonID)
        {
            return clsPersonData.IsPersonExist(PersonID);
        }
        public static bool isPersonExist(string NationalNo)
        {
            return clsPersonData.IsPersonExist(NationalNo);
        }

    }
}
