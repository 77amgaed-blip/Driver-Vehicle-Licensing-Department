using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace DVLD_DataAccess
{
    public class clsPersonData
    {
        public static bool GetPersonInfoByID(int PersonID, ref string FirstName, ref string SecondName
            , ref string ThirdName, ref string LastName, ref string NationalNo, ref short Gendor, ref string Address,
            ref string Phone, ref string Email, ref DateTime DateOfBirth,
            ref int NationalityCountryID, ref string ImagePath)
        {

            bool isFuond = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"Select * From People where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read()) {
                    isFuond = true;
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    if (reader["ThirdName"] != DBNull.Value)
                    {
                        ThirdName = (string)reader["ThirdName"];
                    }
                    else
                        ThirdName = "";

                    LastName = (string)reader["LastName"];
                    NationalNo = (string)reader["NationalNo"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (byte)reader["Gendor"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];

                    if (reader["Email"] != DBNull.Value)
                        Email = (string)reader["Email"];
                    else
                        Email = "";

                    if (reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)reader["ImagePath"];
                    else
                        ImagePath = "";

                    NationalityCountryID = (int)reader["NationalityCountryID"];
                }
                else { isFuond = false; }
                reader.Close();

            }
            catch (Exception ex)
            {

                isFuond = false;
            }
            finally
            {
                connection.Close();
            }
            return isFuond;

        }

        public static bool GetPersonInfoByNationalNo(string NationalNo, ref int PersonID, ref string FirstName, ref string SecondName,
            ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref short Gendor, ref string Address,
            ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFuond = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select * from People where NationalNo=@NationalNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read()) {
                    isFuond = true;
                    PersonID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    if (reader["ThirdName"] != DBNull.Value)
                    {
                        ThirdName = (string)reader["ThirdName"];
                    }
                    else
                        ThirdName = "";

                    LastName = (string)reader["LastName"];

                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (byte)reader["Gendor"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];

                    if (reader["Email"] != DBNull.Value)
                        Email = (string)reader["Email"];
                    else
                        Email = "";

                    if (reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)reader["ImagePath"];
                    else
                        ImagePath = "";

                    NationalityCountryID = (int)reader["NationalityCountryID"];


                }
                else { isFuond = false; }
                reader.Close();

            }
            catch (Exception ex)
            {

                isFuond = false;
            }
            finally { connection.Close(); }

            return isFuond;
        }

        public static int AddNewPerson(string FirstName, string SecondName, string ThirdName, string LastName,
            string NationalNo, DateTime DateOfBirth, short Gendor, string Address, string Phone, string Email
            , int NationalityCountryID, string ImagePath)
        {
            int PersonID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"INSERT INTO People (FirstName,SecondName,ThirdName,LastName,NationalNo,DateOfBirth,
              Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)
              VALUES(@FirstName,@SecondName,@ThirdName,@LastName,@NationalNo,@DateOfBirth,
              @Gendor,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath)
              SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);

            if (ThirdName != null && ThirdName != "")
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);

            if (Email != null && Email != "")
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", System.DBNull.Value);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (ImagePath != null && ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            try
            {
                connection.Open();
                object reselt = command.ExecuteScalar();
                if (reselt != null && int.TryParse(reselt.ToString(), out int insertID))
                {
                    PersonID = insertID;

                }

            }
            catch (Exception ex)
            {

                Console.WriteLine("Erorr " + ex.ToString());
            }
            finally { connection.Close(); }
            return PersonID;

        }

        public static bool UpdatePerson(int PersonID, string FirstName, string SecondName, string ThirdName, string LastName,
            string NationalNo, DateTime DateOfBirth, short Gendor, string Address, string Phone, string Email
            , int NationalityCountryID, string ImagePath)
        {
            int isUpdate = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"Update People
                           set FirstName=@FirstName,
                             SecondName=@SecondName,
                               ThirdName=@ThirdName,
                                LastName=@LastName,NationalNo=@NationalNo,DateOfBirth=@DateOfBirth
                                ,Gendor=@Gendor,Address=@Address,Phone=@Phone,Email=@Email,
                                NationalityCountryID=@NationalityCountryID,ImagePath=@ImagePath
                                 where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            if (ThirdName != null && ThirdName != "")
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            if (Email != null && Email != "")
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", System.DBNull.Value);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (ImagePath != null && ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);
            try
            {
                connection.Open();
                isUpdate = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Erorr: " + ex.ToString());
            }
            finally { connection.Close(); }

            return (isUpdate > 0);
        }

        public static DataTable GetAllPerson()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select People.PersonID,People.FirstName,People.SecondName,People.ThirdName,People.LastName,
             People.NationalNo,People.DateOfBirth,People.Gendor,
             CASE
              WHEN People.Gendor=0 THEN 'Male'
              ELSE  'Female'
              END as GendorCaption,
              People.Address,People.Phone,People.Email,People.NationalityCountryID,Countries.CountryName,People.ImagePath
              From People INNER JOIN
              Countries ON People.NationalityCountryID=Countries.CountryID
               Order By People.FirstName";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();


            }
            catch (Exception ex)
            {

                Console.WriteLine("Erorr: " + ex.ToString());
            }
            finally { connection.Close(); }
            return dt;

        }

        public static bool DeletePerson(int PersonID)
        {
            int isDelete = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "Delete People Where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                isDelete = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                Console.WriteLine("Erorr: " + ex.ToString());
            }
            finally { connection.Close(); }
            return (isDelete > 0);


        }

        public static bool IsPersonExist(int PersonID)
        {
            bool rowAffected= false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select Found=1 from People Where PersonID=@PersonID";
            SqlCommand command= new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID",PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                rowAffected = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {

                Console.WriteLine("Erorr: "+ex.ToString());
            }
            finally { connection.Close(); }
            return rowAffected;


        }


        public static bool IsPersonExist(string NationalNo)
        {
            bool rowAffected= false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select Fuond=1 From People Where NationalNo=@NationalNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo",NationalNo);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                rowAffected= reader.HasRows;
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Erorr: "+ex.ToString());

            }
            finally { connection.Close(); }
            return rowAffected;
        
        }





    }
}
