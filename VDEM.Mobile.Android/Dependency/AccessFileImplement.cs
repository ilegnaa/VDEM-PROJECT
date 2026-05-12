using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Droid.Dependency;
using VDEM.Mobile.Interfaces;
using Xamarin.Forms;

[assembly: Dependency(typeof(AccessFileImplement))]

namespace VDEM.Mobile.Droid.Dependency
{
    public class AccessFileImplement : IAccessFileService
    {
        public void CreateFile(string filePath, Object obj, string fileName)
        {
            string path = Android.App.Application.Context.GetExternalFilesDir(null).ToString();  ///this location is of our app data files
            var filePathDir = Path.Combine(path, filePath);
            var doesExist = Directory.Exists(filePathDir);
            if (!doesExist)
            {
                Directory.CreateDirectory(filePathDir);
            }
            string file = Path.Combine(filePathDir, fileName);
            File.WriteAllBytes(file, (byte[])obj);
        }
        public void DeleteExistingAPKFile(bool IsApkDelete)
        {
            try
            {
                var context = Android.App.Application.Context;
                var path = context.GetExternalFilesDir(null); // App-private external storage

                if (path == null || !path.Exists())
                    return;

                var fileList = path.ListFiles();
                if (fileList == null || fileList.Length == 0)
                    return;

                foreach (var file in fileList)
                {
                    var name = file?.Name;

                    if (string.IsNullOrEmpty(name))
                        continue;

                    // Delete all .apk files
                    if (IsApkDelete)
                    {
                        if (!file.IsDirectory && name.EndsWith(".apk", StringComparison.OrdinalIgnoreCase))
                        {
                            file.Delete();
                        }


                    }
                    else
                    {
                        // Delete specific database file (exact match or ends with .db)
                        if (!file.IsDirectory &&
                            (name.Equals("VDEMLocalDB", StringComparison.OrdinalIgnoreCase) ||
                             name.EndsWith(".db", StringComparison.OrdinalIgnoreCase)))
                        {
                            file.Delete();
                        }

                        // Delete folder named VDEM (case-insensitive)
                        if (file.IsDirectory && name.Equals("VDEM", StringComparison.OrdinalIgnoreCase))
                        {
                            DeleteDirectoryRecursive(file);
                        }

                    }


                }

            }
            catch (Exception ex)
            {

            }

        }
        private void DeleteDirectoryRecursive(Java.IO.File dir)
        {
            try
            {
                if (dir != null && dir.IsDirectory)
                {
                    var children = dir.ListFiles();
                    if (children != null)
                    {
                        foreach (var child in children)
                        {
                            if (child.IsDirectory)
                            {
                                DeleteDirectoryRecursive(child);
                            }
                            else
                            {
                                child.Delete();
                            }
                        }
                    }

                    // Delete the folder itself after contents are cleared
                    dir.Delete();
                }
            }
            catch (Exception ex)
            {
                Android.Util.Log.Error("DeleteDir", $"Failed to delete directory {dir?.Name}: {ex.Message}");
            }
        }

        public ImageSource RetriveFile(string filepath)
        {
            try
            {
                filepath = filepath.Substring(1);           /// to remove the extra backslash from front
                filepath = filepath.Replace("\\", "/");
                string path = Android.App.Application.Context.GetExternalFilesDir(null).ToString();  ///this location is of our app data files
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
        public byte[] RetriveFileAsBytes(string filepath)
        {
            try
            {
                filepath = filepath.Substring(1);           /// to remove the extra backslash from front
                filepath = filepath.Replace("\\", "/");
                string path = Android.App.Application.Context.GetExternalFilesDir(null).ToString();  ///this location is of our app data files
                var filePathDir = Path.Combine(path, filepath);
                Image image = new Image();
                byte[] source = File.ReadAllBytes(filePathDir);
                return source;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public string WriteLog()
        {
            return Android.App.Application.Context.GetExternalFilesDir(null).ToString();
        }
        public bool HandleLogFile()
        {
            bool returnValue = false;
            try
            {
                var path = Android.App.Application.Context.GetExternalFilesDir(null);
                var fileList = path.ListFiles().Where(x => x.Name.EndsWith(".txt")).ToList();

                if (fileList.Count > 0)
                {
                    foreach (var i in fileList)
                    {
                        //if (i.Name.EndsWith(".txt"))
                        //{
                        FileInfo logfile = new FileInfo(Path.Combine(path.ToString(), i.Name));
                        var fileName = i.Name.Split(".");
                        var fileDate = fileName[1].Substring(4).Replace('-', '_');
                        if ((DateTime.ParseExact(fileDate, "dd_MM_yyyy", CultureInfo.InvariantCulture).AddDays(5) < DateTime.Today.Date) ||
                            logfile.Length > 5000000)
                        {
                            File.Delete(i.ToString());
                            returnValue = true;
                        }
                        //}
                    }
                }
                else
                {
                    returnValue = true;
                }

            }
            catch (Exception ex)
            {

            }
            return returnValue;
        }

        [Obsolete]
        public string LocalPath()
        {
            return Android.App.Application.Context.GetExternalFilesDir(null).ToString();
        }

        public Dictionary<string, int> GetImageCountPerFolder()
        {

            var result = new Dictionary<string, int>();
            int count = 0;

            string rootPath = Path.Combine(
                                Android.App.Application.Context.GetExternalFilesDir(null).AbsolutePath,
                                "VDEM",
                                "VDEMImages",
                                "MasterImages"
                            );

            if (!Directory.Exists(rootPath))
                return result;

            // Loop all folders inside MasterImages
            foreach (var folder in Directory.GetDirectories(rootPath))
            {
                try
                {
                    string folderName = Path.GetFileName(folder);

                    if (folderName == "Line Name")
                    {
                        string rootPath1 = Path.Combine(Android.App.Application.Context.GetExternalFilesDir(null).AbsolutePath, "VDEM", "VDEMImages", "MasterImages", "Line Name");
                        if (!Directory.Exists(rootPath1))
                            return result;

                        foreach (var folder1 in Directory.GetDirectories(rootPath1))
                        {
                            count = Directory.GetFiles(folder1, "*.*")
                                       .Count(f => f.EndsWith(".png") ||
                                                   f.EndsWith(".jpg") ||
                                                   f.EndsWith(".jpeg") ||
                                                   f.EndsWith(".bmp") ||
                                                   f.EndsWith(".gif"));
                            string folderName1 = Path.GetFileName(folder1);
                            result[folderName1] = count;
                        }
                    }
                    else
                    {
                        count = Directory.GetFiles(folder, "*.*")
                                            .Count(f => f.EndsWith(".png") ||
                                                        f.EndsWith(".jpg") ||
                                                        f.EndsWith(".jpeg") ||
                                                        f.EndsWith(".bmp") ||
                                                        f.EndsWith(".gif"));
                        result[folderName] = count;
                    }
                }
                catch { }
            }
            return result;
        }
    }
}