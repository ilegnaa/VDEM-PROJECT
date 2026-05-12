using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.UWP.Dependency;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration;

[assembly: Dependency(typeof(AccessFileImplement))]


namespace VDEM.Mobile.UWP.Dependency
{
    public class AccessFileImplement : IAccessFileService
    {
        public void CreateFile(string filePath, Object obj, string fileName)
        {

            string path = System.Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData).ToString();  ///this location is of our app data files
            var filePathDir = Path.Combine(path, filePath);
            var doesExist = Directory.Exists(filePathDir);
            if (!doesExist)
            {
                Directory.CreateDirectory(filePathDir);
            }
            string file = Path.Combine(filePathDir, fileName);
            File.WriteAllBytes(file, (byte[])obj);
        }

        public ImageSource RetriveFile(string filepath)
        {
            filepath = filepath.Substring(1);           /// to remove the extra backslash from front
            filepath = filepath.Replace("\\", "/");
            string path = System.Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData).ToString();  ///this location is of our app data files
            var filePathDir = Path.Combine(path, filepath);
            Image image = new Image();
            byte[] source = File.ReadAllBytes(filePathDir);
            image.Source = ImageSource.FromStream(() => new MemoryStream(source));
            return image.Source;
        }
    }
}
