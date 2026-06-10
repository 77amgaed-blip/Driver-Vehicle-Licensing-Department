using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace DVLD_DataAccess
{
    public class clsUserData
    {

        public static bool GetUserInfoByUserID(int UserID,ref int PersonID,ref string UserName,ref string Password,ref bool IsActive)
        {
            bool isFound = false;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string qurey = "Select * From Users Where UserID=@UserID";
            SqlCommand command = new SqlCommand(qurey, connection);
            command.Parameters.AddWithValue("@UserID",UserID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    isFound = true;
                    PersonID = (int)reader["PersonID"];
                    UserName=(string)reader["UserName"];
                    Password=(string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                }
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: "+ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }
        public static bool GetUserInfoByPersonID( int PersonID, ref int UserID,ref string UserName,ref string Password,ref bool IsActive)
        {
            bool isFound = false;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string qurey = "Select * From Users Where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(qurey, connection);
            command.Parameters.AddWithValue("@PersonID",PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    isFound = true;
                    PersonID = (int)reader["UserID"];
                    UserName=(string)reader["UserName"];
                    Password=(string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                }
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: "+ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static bool GetUserInfoByUserNameAndPassword(string UserName,string Password,ref int UserID,ref int PersonID,ref bool IsActive)
        {
            bool isFound = false;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "Select * From Users Where UserName=@UserName and Password=@Password";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName",UserName);
            command.Parameters.AddWithValue("@Password",Password);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound=true;

                    PersonID = (int)reader["PersonID"];
                    UserID = (int)reader["UserID"];
                    IsActive = (bool)reader["IsActive"];

                }
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: "+ex.Message);

            }
            finally
            {
                connection.Close();
            }
            return isFound;

        }

        public static int AddNewUser(int PersonID,string UserName,string Password,bool IsActive)
        {
            int UserID = -1;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"INSERT INTO Users (PersonID,UserName,Password,IsActive)
                             VALUES (@PersonID, @UserName,@Password,@IsActive);
                             SELECT SCOPE_IDENTITY();"; ;


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int IDUserNew))
                {
                    UserID = IDUserNew;
                }


            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: " + ex.Message);
            }
            finally { connection.Close(); }
            return UserID;
            
        }

        public static bool UpdateUser(int UserID, int PersonID,  string UserName,  string Password, bool IsActive)
        {
            int isUpdate = 0;
            SqlConnection connection=new SqlConnection( clsDataAccessSettings.ConnectionString);
            string query = @"Update Users set PersonID=@PersonID,
                    UserName=@UserName,Password=@Password,IsActive=@IsActive
                    Where UserID=@UserID";
            SqlCommand command= new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            try
            {
                connection.Open();
                isUpdate = (int)command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: "+ex.Message);

            }
            finally { connection.Close(); }
            return (isUpdate > 0);
            
        }
        public static DataTable GetAllUsers()
        {
            DataTable dt= new DataTable();
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"SELECT  Users.UserID, Users.PersonID,
                            FullName = People.FirstName + ' ' + People.SecondName + ' ' + ISNULL( People.ThirdName,'') +' ' + People.LastName,
                             Users.UserName, Users.IsActive
                             FROM  Users INNER JOIN
                                    People ON Users.PersonID = People.PersonID";
            SqlCommand command= new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader=command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: "+ex.Message);
            }
            finally { connection.Close(); }
            return dt;
        }

        public static bool DeleteUser(int UserID)
        {
            int isDelete = 0;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "Delete Users Where UserID=@UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                isDelete=command.ExecuteNonQuery(); 
            }
            catch (Exception ex)
            {

                throw;
            }
            finally { connection.Close(); }
            return (isDelete > 0);
        }

        public static bool IsUserExist(int UserID)
        {
            bool rowAffected = false;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString) ;
            string query = "Select Find=1 From Users Where UserID=@UserID";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                rowAffected = reader.HasRows;
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: " + ex.Message) ;
            }
            finally { connection.Close(); }
            return rowAffected;
        }
        public static bool IsUserExist(string UserName)
        {
            bool rowAffected = false;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString) ;
            string query = "Select Find=1 From Users Where UserName=@UserName";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                rowAffected = reader.HasRows;
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: " + ex.Message) ;
            }
            finally { connection.Close(); }
            return rowAffected;
        }

        public static bool IsUserExistForPersonID(int  PersonID)
        {
            bool rowAffected=false;
            SqlConnection connection=new SqlConnection( clsDataAccessSettings.ConnectionString) ;
            string query = @"Select Find=1 From Users Where PersonID=@PersonID";

            SqlCommand command= new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                rowAffected = reader.HasRows;
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: "+ex.Message);
            }

            finally { connection.Close(); }
            return rowAffected;
            
        }

        public static bool ChangePassword(int UserID, string NewPassword)
        {
            int rowAffected=0;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString) ;
            string query = @"Update Users 
                       set Password=@NewPassword 
                          where UserID=@UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                rowAffected= command.ExecuteNonQuery();



            }
            catch (Exception ex)
            {

                Console.WriteLine("Errer: "+ex.Message);
            }
            finally { connection.Close(); }
            return (rowAffected > 0);
        }




    }
}
