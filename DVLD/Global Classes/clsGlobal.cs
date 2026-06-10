using DVLD_Business;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace DVLD.Classes
{
    internal static  class clsGlobal
    {
        public static clsUser  CurrentUser;
        public static bool RememberUserNameAndPassword(string username, string password)
        {
            try
            {
                string CurrintDirectory = System.IO.Directory.GetCurrentDirectory();
                string FailPath = CurrintDirectory + "\\data.txt";

                if (username == null && File.Exists(FailPath))
                {
                    File.Delete(FailPath);
                    return true;
                }

                string dataToSave = username + "#\\#" + password;
                using (StreamWriter writer = new StreamWriter(FailPath))
                {
                    writer.WriteLine(dataToSave);
                    return true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }



         }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            try
            {
                string CurrentDirectory = System.IO.Directory.GetCurrentDirectory();
                string FilePath = CurrentDirectory + "\\data.txt";

                if(File.Exists(FilePath))
                {
                    using(StreamReader reader = new StreamReader(FilePath))
                    {
                        string line;
                        while((line = reader.ReadLine())!=null)
                        {
                            string[] result = line.Split(new string[] { "#\\#" }, StringSplitOptions.None);
                           
                            Username = result[0];
                            Password = result[1];

                        }
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }



        }



    }
}
