using System;

using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.OS;
//using Android.Support.V4.Content;
using AndroidX.Core.App;
using Android;
using Android.Media;
using static Android.Provider.Settings;
using Acr.UserDialogs;
using Plugin.CurrentActivity;
using AndroidX.Core.Content;
using FFImageLoading.Forms.Platform;
using Plugin.FirebasePushNotification;

namespace VDEM.Mobile.Droid
{
    [Activity(Label = "VDEM", Icon = "@drawable/VDEM_logo", Theme = "@style/MainTheme",
        MainLauncher = true, ScreenOrientation = Android.Content.PM.ScreenOrientation.Portrait, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize )]  // ScreenOrientation = Android.Content.PM.ScreenOrientation.Landscape
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        public static MainActivity Instance { get; set; }
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            ZXing.Net.Mobile.Forms.Android.Platform.Init();
            Rg.Plugins.Popup.Popup.Init(this, savedInstanceState);
            UserDialogs.Init(this);
            Instance = this;
            CrossCurrentActivity.Current.Init(Application);
            GlobalSettings.Instance.VersionNumber = Application.Context.PackageManager.GetPackageInfo(Application.Context.PackageName, PackageInfoFlags.MetaData).VersionName;
            GlobalSettings.Instance.Android_ID = Secure.GetString(ContentResolver, Secure.AndroidId);
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            global::Xamarin.Forms.Forms.Init(this, savedInstanceState);
            ZXing.Mobile.MobileBarcodeScanner.Initialize(Application);
            CachedImageRenderer.Init(true);
            if (Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.O)
            {
                ////Change for your default notification channel id here
                FirebasePushNotificationManager.DefaultNotificationChannelId = "FirebasePushNotificationChannel";

                ////Change for your default notification channel name here
                FirebasePushNotificationManager.DefaultNotificationChannelName = "General";
                var channelId = "FirebasePushNotificationChannel";
                var channelName = "General";
                var importance = NotificationImportance.High;
                var notificationChannel = new NotificationChannel(channelId, channelName, importance);
                notificationChannel.EnableVibration(true);
                notificationChannel.SetVibrationPattern(new long[] { 0, 500, 500, 500 });
                var notificationManager = (NotificationManager)GetSystemService(NotificationService);
                notificationManager.CreateNotificationChannel(notificationChannel);
            }


            //If debug you should reset the token each time.
#if DEBUG
            FirebasePushNotificationManager.Initialize(this, true);
#else
                                      FirebasePushNotificationManager.Initialize(this,false);
#endif



            //Handle notification when app is closed here
            CrossFirebasePushNotification.Current.OnNotificationReceived += (s, p) =>
            {
                System.Diagnostics.Debug.WriteLine("Received notification");
                var title = p.Data.ContainsKey("title") ? p.Data["title"].ToString() : "Default Title";
                var body = p.Data.ContainsKey("body") ? p.Data["body"].ToString() : "Default Body";

                // Create the notification
                var notificationManager = NotificationManagerCompat.From(Android.App.Application.Context);
                var notificationId = new Random().Next();
                var notificationBuilder = new NotificationCompat.Builder(Android.App.Application.Context, "FirebasePushNotificationChannel")
                    .SetSmallIcon(Resource.Drawable.VDEM_logo) // Set your own icon here
                    .SetContentTitle(title)
                    .SetContentText(body)
                    .SetAutoCancel(true)
                    .SetPriority(NotificationCompat.PriorityMax) // Ensure high priority for heads-up notifications
                .SetDefaults(NotificationCompat.DefaultAll) // Use default sound, vibration, and lights
                .SetVisibility(NotificationCompat.VisibilityPublic) // Make the notification visible on the lock screen
                .SetSound(RingtoneManager.GetDefaultUri(RingtoneType.Notification)) // Set notification sound
                .SetVibrate(new long[] { 0, 500, 500, 500 }) // Vibration pattern
                .SetCategory(NotificationCompat.CategoryMessage);

                // Show the notification
                notificationManager.Notify(notificationId, notificationBuilder.Build());

            };
            LoadApplication(new App());
            FirebasePushNotificationManager.ProcessIntent(this, Intent);

        }
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            if (ContextCompat.CheckSelfPermission(this, Manifest.Permission.Camera) != (int)Permission.Granted)
            {
                RequestPermissions(new string[] { Manifest.Permission.Camera, Manifest.Permission.WriteExternalStorage, Manifest.Permission.ReadExternalStorage }, 0);
            }
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);
            global::ZXing.Net.Mobile.Android.PermissionsHandler.OnRequestPermissionsResult(requestCode, permissions, grantResults);
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
        private bool appInstalledOrNot(String uri)
        {
            var pm = Application.Context.PackageManager.GetApplicationInfo("",0);
            try
            {
               // pm.getPackageInfo(uri, PackageManager.GET_ACTIVITIES);
                return true;
            }
            catch (PackageManager.NameNotFoundException e)
            {
            }

            return false;
        }

        public override void OnBackPressed()
        {
            if (Rg.Plugins.Popup.Services.PopupNavigation.Instance.PopupStack.Count > 0)
            {
                // Close popup instead of leaving page
                Xamarin.Forms.Device.BeginInvokeOnMainThread(async () =>
                {
                    await Rg.Plugins.Popup.Services.PopupNavigation.Instance.PopAsync();
                });
            }
            else
            {
                base.OnBackPressed(); // Normal back navigation
            }
        }
    }
}