using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Classes
{
    public class clsUtil
    {
        public static string GenetateGUID()
        {
            Guid newguid = Guid.NewGuid();
            return newguid.ToString();
        }

        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            
            FileInfo fi= new FileInfo(sourceFile);//Access Propertis for file

            return (GenetateGUID() + fi.Extension.ToString());
        }
        public static bool CreateFolderIfDoseNotExit(string FilePath)
        {
            try
            {
                if (!Directory.Exists(FilePath))
                {
                    Directory.CreateDirectory(FilePath);
                    return true;
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show("Error creating folder: "+ex.Message);
                return false;
            }
           return true;

        }

        public static bool CopyImageToProjectImagesFolder(ref string SourceFile)
        {
            string DestinationFolder = @"C:\DVLD-People-Images\";
            if (!CreateFolderIfDoseNotExit(DestinationFolder))
            {
                return false;
            }
            string destinationFile=DestinationFolder+ReplaceFileNameWithGUID(SourceFile);
            try
            {
                File.Copy(SourceFile,destinationFile,true);
               SourceFile = destinationFile;
                return true;


            }
            catch (IOException ios)
            {

                MessageBox.Show(ios.Message,"Erorr",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return false;
            }

           
        }

    }
}
