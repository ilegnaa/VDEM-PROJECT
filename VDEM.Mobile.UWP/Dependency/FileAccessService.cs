using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.UWP.Dependency;
using Xamarin.Forms;

[assembly: Dependency(typeof(FileAccessService))]
namespace VDEM.Mobile.UWP.Dependency
{
    public class FileAccessService : IAccessFileService
    {
        public void CreateFile(string filePath, Object obj, string fileName)
        {
            string path = System.Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);  ///this location is of our app data files
            var filePathDir = Path.Combine(path, filePath);
            var doesExist = Directory.Exists(filePathDir);
            if (!doesExist)
            {
                Directory.CreateDirectory(filePathDir);
            }
            string file = Path.Combine(filePathDir, fileName);
            File.WriteAllBytes(file, (byte[])obj);
        }

        public string LocalPath()
        {
            return System.Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            //Android.App.Application.Context.GetExternalFilesDir(null).ToString();
        }

        public ImageSource RetriveFile(string filepath)
        {
            try
            {
                filepath = filepath.Substring(1);           /// to remove the extra backslash from front
                filepath = filepath.Replace("\\", "/");
                string path = System.Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);  ///this location is of our app data files
                var filePathDir = Path.Combine(path, filepath);
                Image image = new Image();
                byte[] source = File.ReadAllBytes(filePathDir);
                image.Source = ImageSource.FromStream(() => new MemoryStream(source));
                return image.Source;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public string WriteLog()
        {
            return System.Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        }
    }
}
