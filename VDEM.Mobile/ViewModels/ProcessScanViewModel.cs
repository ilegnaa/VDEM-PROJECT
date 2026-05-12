using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using VDEM.Mobile.Views;
using Xamarin.Forms;
using ZXing;
using VDEM.Mobile.Services;
using System.Threading.Tasks;
using ZXing.Mobile;
using Acr.UserDialogs;
using static Android.Icu.Text.CaseMap;
using VDEM.Lib.Interface.Notification;
using Plugin.FirebasePushNotification;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Interfaces;

namespace VDEM.Mobile.ViewModels
{
    public class ProcessScanViewModel : ViewModelBase
    {
        #region Properties

        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }

        private string _shiftName;
        public string ShiftName
        {
            get { return _shiftName; }
            set { _shiftName = value; }
        }

        private string _title;
        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }
        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }


        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }

        private string barcode = string.Empty;
        public string Barcode
        {
            get { return barcode; }
            set { barcode = value; }
        }

        private bool _isAnalyzing = true;
        public bool IsAnalyzing
        {
            get { return _isAnalyzing; }
            set
            {
                if (!Equals(_isAnalyzing, value))
                {
                    _isAnalyzing = value;
                }
            }
        }

        private bool _isScanning = true;
        public bool IsScanning
        {
            get { return _isScanning; }
            set
            {
                if (!Equals(_isScanning, value))
                {
                    _isScanning = value;
                }
            }
        }
        private string _lineCode;
        public string LineCode
        {
            get { return _lineCode; }
            set { _lineCode = value; }
        }
        private string _lineName;
        public string LineName
        {
            get { return _lineName; }
            set { _lineName = value; }
        }
        private string _grpCode;
        public string GroupCode
        {
            get { return _grpCode; }
            set { _grpCode = value; }
        }
        private string _grpName;
        public string GroupName
        {
            get { return _grpName; }
            set { _grpName = value; }
        }
        private string _firebaseToken;
        public string FirebaseToken
        {
            get { return _firebaseToken; }
            set { _firebaseToken = value; }
        }
        public Result Result { get; set; }


        public DateTime _date = DateTime.Now;
        public DateTime Date
        {
            get { return _date; }
        }
        private string _processlabel;
        public string ProcessLabel
        {
            get { return _processlabel; }
            set { _processlabel = value; }
        }
        private string _placeHolder;
        public string PlaceHolder
        {
            get { return _placeHolder; }
            set { _placeHolder = value; }
        }
        private string _functionalAccess;
        public string FunctionalAccess
        {
            get { return _functionalAccess; }
            set { _functionalAccess = value; }
        }
        #endregion

        #region Commands

        public ICommand CancelCommand { get; }

        //public ICommand ScanCommand => new Command<ZXing.Result>(async(x) => await ScanConnection(x));

        public ICommand GoCommand { get; }

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessScanViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="pageDialogService">The page dialog service.</param>
        /// <param name="vDEMServices">The v dem services.</param>
        public ProcessScanViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CancelCommand = new Command(async () => await OnCancel());
            if (GlobalSettings.Instance.FunctionalAccess == "Quality Inspection" || GlobalSettings.Instance.FunctionalAccess == "Quality Gate")
            {
                ProcessLabel = "Scan Process";
                PlaceHolder = "Scan Process";
                Title = "Process";
            }
            else
            {
                ProcessLabel = "Scan\nLine/Group/Process";
                PlaceHolder = "Scan Line/Group/Process";
                Title = "Line/Group/Process";
            }
            FunctionalAccess = GlobalSettings.Instance.FunctionalAccess;

        }
        
        #region Methods
        /// <summary>
        /// Should navigate to login screen on click of cancel
        /// </summary>
        async Task OnCancel()
        {
            try
            {
                var isSignout = await Application.Current.MainPage.DisplayAlert(StringResource.SignOutText, StringResource.SignOutFromApp, StringResource.YesText, StringResource.NoText);


                if (isSignout) 
                {
                    GlobalSettings.Instance.GlobalUserID = string.Empty;
                    GlobalSettings.Instance.GlobalShiftID = string.Empty;
                    GlobalSettings.Instance.GlobalShiftName = string.Empty;
                    GlobalSettings.Instance.AccessToken = string.Empty;
                    GlobalSettings.Instance.GlobalPlantCode = string.Empty;
                    GlobalSettings.Instance.GlobalProcessCode = string.Empty;
                    GlobalSettings.Instance.GlobalProcessName = string.Empty;
                    GlobalSettings.Instance.UserRoleID = 0;
                    GlobalSettings.Instance.GlobalVehicleID = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleBodyNo = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleSuffix = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleVIN = string.Empty;
                    GlobalSettings.Instance.GlobalSubAssyPart = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleURN = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleColorCode = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleEngine = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleEntry = 0;
                    GlobalSettings.Instance.RoleName = string.Empty;
                    GlobalSettings.Instance.GlobalLineCode = string.Empty;
                    GlobalSettings.Instance.GlobalGroupCode = string.Empty;
                    App.Database.ClearAllDefects();
                    App.Database.DeletePendingVehicleMiss();
                    App.Database.ClearAllDefectForInlineRepair();
                    DependencyService.Get<IToastMessage>().Show("Signed Out !");
                    await NavigationService.NavigateAsync("VDEM.Mobile:///LoginPage");
                }
                
                
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Process Scan: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }


        // This method will be called when the token is refreshed
        public async Task UpdateDeviceToken()
        {
            try
            {
                // Use the token and perform your logic, e.g., updating it on your server
               
                    var deviceTokenIP = new DeviceTokenIP
                    {
                        userId = GlobalSettings.Instance.GlobalUserID,
                        deviceId = GlobalSettings.Instance.Device_ID,
                        source = "mobile",
                        divisionId = GlobalSettings.Instance.UserDivId,
                        deviceToken =  Guid.NewGuid().ToString(),
                        shopId = GlobalSettings.Instance.UserShopId,
                    };
                    if (GlobalSettings.Instance.FunctionalAccess == "Quality Inspection" || GlobalSettings.Instance.FunctionalAccess == "Quality Gate")
                    {
                        deviceTokenIP.is_Active = false;
                    }
                     else if (GlobalSettings.Instance.IsPendingInspectionMain)
                    {
                        deviceTokenIP.is_Qg_Pending = true;
                        deviceTokenIP.is_Active = true;

                    }
                    else
                    {
                        deviceTokenIP.is_Active = true;
                    }
                    if (GlobalSettings.Instance.IsLineScanned)
                    {
                        deviceTokenIP.lineId = Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                    }
                    else if (GlobalSettings.Instance.IsGroupScanned)
                    {
                        deviceTokenIP.grpId = Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                    }
                    else
                    {
                        deviceTokenIP.processId = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                    }

                    var response = await _vDEMServices.UpdateDeviceToken(deviceTokenIP);
                if (response != null && response.returnValue < 0)
                {
                    await _pageDialogService.DisplayAlertAsync(string.Empty, response.returnMessage, "OK");
                }
                else
                {
                    //string serverUri = GlobalSettings.Instance.Socket;
                    //App.WebSocketClient = WebSocketClient.GetInstance(serverUri);
                    //await App.WebSocketClient.ConnectWebSocket(deviceTokenIP.deviceToken);
                }

                

                
                
            }
            catch (Exception ex)
            {
                // Handle any exceptions from the token refresh logic
                App.WriteLog.Log("UpdateDeviceToken: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        private async void ConnectToServer()
        {
            await App.WebSocketClient.ConnectAsync();
        }


        #endregion

    }
}
