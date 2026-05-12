using Android.App;
using Android.Content;
using Android.Views;
using Android.Views.InputMethods;
using Plugin.CurrentActivity;
using System;
using VDEM.Mobile.Droid.Dependency;
using VDEM.Mobile.Interfaces;

[assembly: Xamarin.Forms.Dependency(typeof(KeyboardDismissalService))]
namespace VDEM.Mobile.Droid.Dependency
{
    public class KeyboardDismissalService : IForceKeyboardDismissal
    {
        public void DismissKeyboard()
        {
            try
            {
                var activity = CrossCurrentActivity.Current.Activity;
                if (activity == null)
                    return;

                var imm = (InputMethodManager)activity.GetSystemService(Context.InputMethodService);
                if (imm == null)
                    return;

               
                var token = activity.CurrentFocus?.WindowToken ?? activity.Window.DecorView.WindowToken;

                if (token != null)
                {
                    imm.HideSoftInputFromWindow(token, HideSoftInputFlags.None);
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DismissKeyboard: " + ex.Message,
                                 ex.Source,
                                 GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
    }
}
