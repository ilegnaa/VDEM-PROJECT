using Android.App;
using VDEM.Mobile.Droid.Dependency;
using VDEM.Mobile.Interfaces;
using Xamarin.Forms;

[assembly: Dependency(typeof(CloseApplication))]
namespace VDEM.Mobile.Droid.Dependency
{
    public class CloseApplication : ICloseApplication
    {
        public void CloseApp()
        {
            //Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
            //Java.Lang.JavaSystem.Exit(0);
            var activity = MainActivity.Instance as Activity;
            activity.Finish();
        }
    }
}