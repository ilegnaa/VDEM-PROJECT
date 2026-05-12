using Acr.UserDialogs;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Droid.Dependency;
using VDEM.Mobile.Interfaces;
using Xamarin.Forms;

[assembly: Dependency(typeof(AppUpdater))]

namespace VDEM.Mobile.Droid.Dependency
{
    public class AppUpdater : IAppUpdater
    {
        public async Task<bool> InstallAPKAsync(string fileName)
        {
            try
            {
                var apkPath = Path.Combine(DependencyService.Get<IAccessFileService>().LocalPath(), fileName);

                Java.IO.File file = new Java.IO.File(apkPath);
                Intent install = new Intent(Intent.ActionView);

                if (Android.OS.Build.VERSION.SdkInt < BuildVersionCodes.N)
                {
                    install.SetFlags(ActivityFlags.NewTask | ActivityFlags.GrantReadUriPermission);
                    install.SetDataAndType(Android.Net.Uri.FromFile(file), "application/vnd.android.package-archive"); //mimeType
                }
                else
                {
                    Android.Net.Uri apkURI = Android.Support.V4.Content.FileProvider.GetUriForFile(Forms.Context, Forms.Context.ApplicationContext.PackageName + ".fileprovider", file);
                    install.SetDataAndType(apkURI, "application/vnd.android.package-archive");
                    install.AddFlags(ActivityFlags.NewTask);
                    install.AddFlags(ActivityFlags.GrantReadUriPermission);
                }

                Forms.Context.StartActivity(install);
                return true;
            }
            catch(Exception ex)
            {
                DependencyService.Get<IToastMessage>().Show("Installation failed !\n" + ex.Message);
                return false;
            }


        }

        public bool DownloadAPKAsync(string apkurl)
        {
            throw new NotImplementedException();
        }
        public string GetPackageVersion()
        {
            //var context = ;
            return Android.App.Application.Context.PackageManager.GetPackageInfo(Android.App.Application.Context.PackageName, Android.Content.PM.PackageInfoFlags.MetaData).VersionName;
        }
    }
}