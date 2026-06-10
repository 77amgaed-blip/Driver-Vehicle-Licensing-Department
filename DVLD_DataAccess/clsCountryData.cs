using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace DVLD_DataAccess
{
    public class clsCountryData
    {
        public static bool GetCountryInfoByID(int CountryID,ref string CountryName)
        {
         bool IsFound=false;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select * from Countries where CountryID=@CountryID";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryID",CountryID);
            try
            {
                connection.Open();
                SqlDataReader reader=command.ExecuteReader();
                if (reader.Read()) {
                    IsFound=true;
                    CountryName = (string)reader["CountryName"];
                }
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Erorr: "+ex.ToString());
            }
            finally {connection.Close();}

            return IsFound;
           

        }
        public static bool GetCountryInfoByName(string CountryName, ref int CountryID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select * from Countries where CountryName=@CountryName ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName",CountryName);
            try
            {
                connection.Open();
                SqlDataReader reader=command.ExecuteReader();
                if (reader.Read()) {
                    IsFound=true;
                    CountryID = (int)reader["CountryID"];
                }
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Erorr: "+ex.ToString());
            }
            finally {connection.Close();}
            return IsFound;

        }
        public static DataTable GetAllCountries()
        {
            DataTable dt=new DataTable();
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select * From Countries";
            SqlCommand command=new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows) {
                    dt.Load(reader);
                }
                reader.Close();

            }
            catch (Exception ex)
            {

                Console.WriteLine("Erorr: "+ex.ToString());
            }
            finally {connection.Close();}
            return dt;

        }



    }
}
