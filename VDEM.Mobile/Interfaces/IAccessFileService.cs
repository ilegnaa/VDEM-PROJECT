using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace VDEM.Mobile.Interfaces
{
    public interface IAccessFileService
    {
        void CreateFile(string filePath, Object obj, string fileName);
        string WriteLog();
        string LocalPath();
        void DeleteExistingAPKFile(bool isApkDelete);
        ImageSource RetriveFile(string filepath);
        byte[] RetriveFileAsBytes(string filepath);
        bool HandleLogFile();
        Dictionary<string, int> GetImageCountPerFolder();

    }
}
