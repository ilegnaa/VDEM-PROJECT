using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.UWP.Dependency;
using Windows.Storage;
using Xamarin.Forms;

[assembly: Dependency(typeof(SqlConnection))]
namespace VDEM.Mobile.UWP.Dependency
{
    public class SqlConnection : ISqlConnection
    {
        public SQLiteConnection Connection()
        {
            var path = FileAccessHelper.GetLocalFilePath("VDEMLocalDB.db");
            return new SQLiteConnection(path);
        }
        public class FileAccessHelper
        {
            public static string GetLocalFilePath(string filename)
            {
                string path = System.Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData); //this line helps to get the path of our application data file
                string dbPath = Path.Combine(path, filename);
                CopyDatabaseIfNotExists(dbPath);//if database file does not exist then it will copy the database file into that folder
                return dbPath;
            }
        }
        private async static void CopyDatabaseIfNotExists(string dbPath)
        {
            try
            {
                if (!File.Exists(dbPath) || GlobalSettings.Instance.IsFirstLaunch)
                {
                    StorageFile dbFile = (StorageFile)await ApplicationData.Current.LocalFolder.TryGetItemAsync("VDEMLocalDB.db");
                    var localFolder =  ApplicationData.Current.LocalFolder;
                    var originalDbFileUri = new Uri("ms-appx:///Assets/VDEMMobile_DB.db");
                    StorageFile file = await StorageFile.GetFileFromApplicationUriAsync(originalDbFileUri);
                    if (null != file)
                    {
                        dbFile = await file.CopyAsync(localFolder, "VDEMLocalDB.db", NameCollisionOption.ReplaceExisting);
                    }
                }
            }
            catch (Exception ex)
            { }
        }
    }
}
