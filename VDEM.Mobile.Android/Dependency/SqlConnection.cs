using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Java.Util.Zip;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using VDEM.Mobile.Droid.Dependency;
using VDEM.Mobile.Interfaces;
using Xamarin.Forms;

[assembly: Dependency(typeof(SqlConnection))]
namespace VDEM.Mobile.Droid.Dependency
{
    public class SqlConnection : ISqlConnection
    {
        public SQLiteConnection Connection()
        {
            string path1 = Android.App.Application.Context.GetExternalFilesDir(null).ToString();
            string assetPath = Path.Combine(path1, "VDEM");
            if (!Directory.Exists(assetPath))
                UnZipAssets("VDEM.zip", path1);
            var path = FileAccessHelper.GetLocalFilePath("VDEMLocalDB.db");
            return new SQLiteConnection(path);
        }

        public class FileAccessHelper
        {
            public static string GetLocalFilePath(string filename)
            {
                string path = Android.App.Application.Context.GetExternalFilesDir(null).ToString(); //this line helps to get the path of our application data file
                string dbPath = Path.Combine(path, filename);

                CopyDatabaseIfNotExists(dbPath);//if database file does not exist then it will copy the database file into that folder
                return dbPath;
            }
        }

        private static void CopyDatabaseIfNotExists(string dbPath)
        {
            try
            {
                if (!File.Exists(dbPath) || GlobalSettings.Instance.IsFirstLaunch)
                {
                    using (var br = new BinaryReader(Android.App.Application.Context.Assets.Open("VDEMMobile_DB.db")))
                    {
                        using (var bw = new BinaryWriter(new FileStream(dbPath, FileMode.Create)))
                        {
                            byte[] buffer = new byte[2048];
                            int length = 0;
                            while ((length = br.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                bw.Write(buffer, 0, length);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            { }
        }
        public static void UnZipAssets(string assetName, string destPath)
        {
            byte[] buffer = new byte[1024];
            int byteCount;

            var destPathDir = new Java.IO.File(destPath);
            destPathDir.Mkdirs();

            using (var assetStream = Android.App.Application.Context.Assets.Open(assetName, Android.Content.Res.Access.Streaming))
            using (var zipStream = new ZipInputStream(assetStream))
            {
                ZipEntry zipEntry;
                while ((zipEntry = zipStream.NextEntry) != null)
                {
                    if (zipEntry.IsDirectory)
                    {
                        var zipDir = new Java.IO.File(Path.Combine(destPath, zipEntry.Name));
                        zipDir.Mkdirs();
                        continue;
                    }

                    // Note: This is deleting existing entries(!!!) for debug purposes only...
#if DEBUG
                    if (File.Exists(Path.Combine(destPath, zipEntry.Name)))
                        File.Delete(Path.Combine(destPath, zipEntry.Name));
#endif

                    using (var fileStream = new FileStream(Path.Combine(destPath, zipEntry.Name), FileMode.CreateNew))
                    {
                        while ((byteCount = zipStream.Read(buffer)) != -1)
                        {
                            fileStream.Write(buffer, 0, byteCount);
                        }
                    }
                    //Log.Debug("UnZipAssets", zipEntry.Name);
                    zipEntry.Dispose();
                }
            }
        }
    }
}
