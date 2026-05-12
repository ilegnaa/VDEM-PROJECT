using Microsoft.AppCenter;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Plugin.FirebasePushNotification;
using Prism;
using Prism.Ioc;
using Prism.Unity;
using System;
using System.Threading.Tasks;
using VDEM.Mobile.Database;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;
using VDEM.Mobile.ViewModels;
using VDEM.Mobile.Views;
using VDEM.Mobile.Views.Hamburger;
using VDEM.Mobile.Views.Popup;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Linq;
using VDEM.Lib.Interface.HenkatenManagement;
using Rg.Plugins.Popup.Services;
using Prism.Navigation;


[assembly: ExportFont("Poppins-ExtraBoldItalic.ttf", Alias = "Poppins")]

namespace VDEM.Mobile
{
    public partial class App : PrismApplication
    {
        private bool timerRunning = false;
        public static WebSocketClient WebSocketClient;
        static LogUtils writeLog;
        private IVDEMServices _vDEMServices;
        public static LogUtils WriteLog
        {
            get
            {
                try
                {
                    if (writeLog == null) writeLog = new LogUtils();
                    return writeLog;
                }
                catch(Exception ex)
                {
                    writeLog = new LogUtils();
                }
                return writeLog;
            }
        }

        static DBConnection database;
        public static DBConnection Database
        {
            get
            {
                try
                {
                    if (database == null)
                    {
                        database = new DBConnection();
                    }
                    return database;
                }
                catch (Exception ex)
                {
                    database = new DBConnection();
                }
                return database;
            }
        }

        public App()
        {

            CrossFirebasePushNotification.Current.OnTokenRefresh += (s, p) =>
            {

                System.Diagnostics.Debug.WriteLine($"[Push Notification] Token Refreshed: {p.Token}");
                GlobalSettings.Instance.FirebaseToken = p.Token;
                App.WriteLog.Log(p.Token, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode, "");
                // Save the token or send it to your server

            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>

            {

                var ex = (Exception)e.ExceptionObject;

            };



            TaskScheduler.UnobservedTaskException += (s, e) =>

            {
                
                e.SetObserved();

            };



            Android.Runtime.AndroidEnvironment.UnhandledExceptionRaiser += (s, e) =>

            {

                e.Handled = true;

            };

        }
        public App(IPlatformInitializer platformInitializer): base(platformInitializer)
        {

        }
        protected override async void OnInitialized()
        {
            InitializeComponent();
            try
            {
                GlobalSettings.Instance.AppVersion = DependencyService.Get<IAppUpdater>().GetPackageVersion();

                if (VersionTracking.IsFirstLaunchEver)
                {
                    GlobalSettings.Instance.IsFirstLaunch = true;
                }
                AppCenter.Start("002b6b5b-b9c8-47ae-90bf-cc1f7acf993a", typeof(Analytics), typeof(Crashes));
                DBInitialisation();
                writeLog = new LogUtils();
                _vDEMServices = DependencyService.Get<IVDEMServices>();
                GlobalSettings.Instance.Device_ID = Xamarin.Forms.Device.RuntimePlatform == Xamarin.Forms.Device.Android ? GlobalSettings.Instance.Android_ID : GlobalSettings.Instance.Windows_ID; 
                await NavigationService.NavigateAsync("NavigationPage/LoginPage"); //VDEM.Mobile://HBPage/NavigationPage/VehicleInspectionSummaryPage


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<NavigationPage>();
            containerRegistry.RegisterForNavigation<LoginPage, LoginPageViewModel>();
            containerRegistry.RegisterForNavigation<PasswordChangePage, PasswordChangeViewModel>();
            containerRegistry.RegisterForNavigation<ProcessScanPage, ProcessScanViewModel>();
            containerRegistry.RegisterForNavigation<ProcessSelectionPage, ProcessSelectionViewModel>();
            containerRegistry.RegisterForNavigation<ProcessListPage, ProcessListViewModel>();
            containerRegistry.RegisterForNavigation<UserAuthorizationPage, UserAuthorizationViewModel>();
            containerRegistry.RegisterForNavigation<FunctionSelectionPage, FunctionSelectionViewModel>();
            containerRegistry.RegisterForNavigation<InspectionMissedVehiclesPage, InspectionMissedVehiclesViewModel>();
            containerRegistry.RegisterForNavigation<ProcessSelectionPage, ProcessSelectionViewModel>();
            containerRegistry.RegisterForNavigation<VehicleScanPage, VehicleScanViewModel>();
            containerRegistry.RegisterForNavigation<TotalDefectSummaryPage, TotalDefectSummaryViewModel>();
            containerRegistry.RegisterForNavigation<TotalPendingSummaryPage, TotalPendingSummaryViewModel>();
            containerRegistry.RegisterForNavigation<VehicleInspectionSummaryPage, VehicleInspectionSummaryViewModel>();
            containerRegistry.RegisterForNavigation<VehicleInspectionCheckPage, VehicleInspectionCheckViewModel>();
            containerRegistry.RegisterForNavigation<AddDefectPage, AddDefectViewModel>();
            containerRegistry.RegisterForNavigation<DefectRepairStatusPage, DefectRepairStatusViewModel>();
            containerRegistry.RegisterForNavigation<HenkatenStartVehicleConfirmationPage, HenkatenStartVehicleConfirmationVM>();
            containerRegistry.RegisterForNavigation<HenkatenDetailsPage, HenkatenDetailsViewModel>();
            containerRegistry.RegisterForNavigation<HenkatenActionDetailsPage, HenkatenActionDetailsVM>();
            containerRegistry.RegisterForNavigation<HenkatenCheckItemPage, HenkatenCheckItemVM>();
            containerRegistry.RegisterForNavigation<HenkatenVehicleDetailsPage, HenkatenVehicleDetailsVM>();
            containerRegistry.RegisterForNavigation<ShopDefectCountPage, ShopDefectCountViewModel>();
            containerRegistry.RegisterForNavigation<PendingSummaryPage, PendingSummaryViewModel>();
            containerRegistry.RegisterForNavigation<DefectSummaryPage, DefectSummaryViewModel>();
            containerRegistry.RegisterForNavigation<DefectDetailsPage, DefectDetailsViewModel>();
            containerRegistry.RegisterForNavigation<FilterDefectSummaryPage, FilterDefectSummaryViewModel>();
            containerRegistry.RegisterForNavigation<FilterPendingSummaryPage, FilterPendingSummaryViewModel>();
            containerRegistry.RegisterForNavigation<CaptureDefectPage, CaptureDefectVM>();
            containerRegistry.RegisterForNavigation<CheckItemPage, CheckItemPageViewModel>();
            containerRegistry.RegisterForNavigation<CheckListPage, CheckListPageViewModel>();
            containerRegistry.RegisterForNavigation<ManagementPage, ManagementViewModel>();
            containerRegistry.RegisterForNavigation<GeneralAppearancePage, GeneralAppViewmodel>();
            containerRegistry.RegisterForNavigation<PendingReasonPopupPage>();
            containerRegistry.RegisterForNavigation<VehicleInfoPage, VehicleInfoViewModel>();
            containerRegistry.RegisterForNavigation<HamburgerMenuPage, HamburgerMenuViewModel>();
            containerRegistry.RegisterForNavigation<ReInspectionPage, ReInspectionViewModel>();
            containerRegistry.RegisterForNavigation<AbortActionPopup>();
            containerRegistry.RegisterForNavigation<HenkatenAddProcessPopup>();
            containerRegistry.RegisterForNavigation<PreviousHenkatenMapPopup>();
            containerRegistry.RegisterForNavigation<HenkatenConfirmationPopup>();
            containerRegistry.RegisterForNavigation<HenkatenVehicleConfirmationPopup>();
            containerRegistry.RegisterForNavigation<HenkatenRandomVehicleConfirmationPopup>();
            containerRegistry.RegisterForNavigation<HenkatenAlertPopup>();
            containerRegistry.Register<IVDEMServices, VDEMServices>();
            containerRegistry.Register<IRequestProvider, RequestProvider>();
            containerRegistry.RegisterForNavigation<ProgressPopup>();
            containerRegistry.RegisterForNavigation<DefectPendingPopupPage>();
            containerRegistry.RegisterForNavigation<HenkatenListPage, HenkatenListViewModel>();
            containerRegistry.RegisterForNavigation<CaptureHenkatenPage, CaptureHenkatenViewModel>();
            containerRegistry.RegisterForNavigation<SubAssemblyMarriagePage, SubAssemblyMarriageVM>();
            containerRegistry.RegisterForNavigation<HenkatenSelectionCriteriaPage, HenkatenSelectionCriteriaViewModel>();
            containerRegistry.RegisterForNavigation<ImageCountPopup>();
        }
        public void DBInitialisation()
        {
            database = new DBConnection();
        }
        public void StartHenkatenTimer()
        {
            if (timerRunning) return; // Prevent multiple timers

            timerRunning = true;

            Xamarin.Forms.Device.StartTimer(TimeSpan.FromMinutes(30), () =>
            {
                
                if (timerRunning)
                {
                    Task.Run(async () =>
                    {
                        if(GlobalSettings.Instance.FunctionalAccess == "Henkaten Management" || GlobalSettings.Instance.IsHenkatenManagement)
                        {

                            var henkatenprocessdetailsIP = new GetProcessListIP { userId = GlobalSettings.Instance.GlobalUserID, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };
                            bool IS_HENKATEN_MANDATORY = false;
                            if (GlobalSettings.Instance.IsLineScanned)
                            {
                                henkatenprocessdetailsIP.lineID = Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                                IS_HENKATEN_MANDATORY = App.Database.GetLineIsHenkatenMandatory(Convert.ToDecimal(henkatenprocessdetailsIP.lineID));
                            }
                            else if (GlobalSettings.Instance.IsGroupScanned)
                            {
                                henkatenprocessdetailsIP.groupID = Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                                IS_HENKATEN_MANDATORY = App.Database.GetGroupIsHenkatenMandatory(Convert.ToDecimal(henkatenprocessdetailsIP.groupID));
                            }
                            else
                            {
                                henkatenprocessdetailsIP.processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                                IS_HENKATEN_MANDATORY = App.Database.GetProcessIsHenkatenMandatory(Convert.ToDecimal(henkatenprocessdetailsIP.processID));
                            }
                            henkatenprocessdetailsIP.Functional_Access = GlobalSettings.Instance.FunctionalAccess;
                            if(IS_HENKATEN_MANDATORY)
                            {
                                bool hasUpdated = false;
                                _vDEMServices = Container.Resolve<IVDEMServices>();
                                var response = await _vDEMServices.GetHenkatenProcessDetails(henkatenprocessdetailsIP);
                                if (response != null)
                                {
                                    if (response.returnValue >= 0)
                                    {
                                        if (response.henkatenProcessDetails != null && response.henkatenProcessDetails.Count > 0)
                                        {
                                            hasUpdated = response.henkatenProcessDetails.Any(defect => defect.Henkaten_Status == "Henkaten Not Declared");
                                        }
                                    }
                                }

                                if (hasUpdated && AppIsInForeground())
                                {

                                    await ShowGlobalPopup();
                                }
                            }
                        }
                        else
                        {
                            StopHenkatenTimer();
                        }
                        
                    });
                }

                return timerRunning; // Continue the timer
            });
        }
        private async Task ShowGlobalPopup()
        {
            try
            {
                if (PopupNavigation.Instance.PopupStack.Any(p => p is HenkatenAlertPopup))
                    return;
                else
                {
                    var navigationService = Container.Resolve<INavigationService>();
                    var popupPage = new HenkatenAlertPopup(navigationService);
                    await PopupNavigation.Instance.PushAsync(popupPage);
                }

                
            }
            catch (Exception ex) { }

        }
           
        private bool AppIsInForeground()
        {
            try
            {
                var activityManager = Android.App.Application.Context.GetSystemService(Android.Content.Context.ActivityService) as Android.App.ActivityManager;
                var appProcesses = activityManager.RunningAppProcesses;

                var process = appProcesses.FirstOrDefault(p => p.ProcessName == Android.App.Application.Context.PackageName);
                return process?.Importance == Android.App.Importance.Foreground;
            }
            catch (Exception ex)
            {
                return false;
            }
            

           
        }
        public void StopHenkatenTimer()
        {
            timerRunning = false; 
        }
    }
}
