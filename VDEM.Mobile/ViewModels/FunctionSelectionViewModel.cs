using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;

using System.Collections.ObjectModel;
using VDEM.Lib.Database;
using Xamarin.Forms;
using VDEM.Mobile.Models;
using Acr.UserDialogs;
using VDEM.Lib.Interface.ProcessDefectCount;
using VDEM.Lib.Interface.Notification;

namespace VDEM.Mobile.ViewModels
{
    public class FunctionSelectionViewModel : ViewModelBase
    {
        readonly IRequestProvider _requestProvider = new RequestProvider();
        private ObservableCollection<FunctionSelectionModel> _Details;
        private ObservableCollection<FunctionSelectionModel> Details
        {
            get { return _Details; }
            set { SetProperty(ref _Details, value); }
        }
        public bool IsBusy { get; set; }

        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }

        public DateTime _date = DateTime.Now;

        public DateTime Date
        {
            get { return _date; }
        }

        private string _shiftName;
        public string ShiftName
        {
            get { return _shiftName; }
            set { _shiftName = value; }
        }

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }
        private string _Inspec;
        public string Number

        {
            get { return _Inspec; }
            set { SetProperty(ref _Inspec, value); }
        }
        private string _Defect;
        public string Number1

        {
            get { return _Defect; }
            set { SetProperty(ref _Defect, value); }
        }
        private string _pageTitle;
        public string PageTitle
        {
            get { return _pageTitle; }
            set { _pageTitle = value; }
        }

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }
        private int _defectCount;
        public int DefectCount
        {
            get { return _defectCount; }
            set { SetProperty(ref _defectCount, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }

        public ICommand CancelCommand { get; }
        public ICommand VehicleInspection { get; }

        public ICommand PendingSummary { get; }

        public ICommand defectSummary { get; }
        public ICommand henkatenManagement { get; }
        public FunctionSelectionViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            Details = new ObservableCollection<FunctionSelectionModel>();
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            PageTitle = GlobalSettings.Instance.PageTitle;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
            VehicleInspection = new DelegateCommand(vehicleInspection).ObservesCanExecute(() => CanExecute);
            PendingSummary = new DelegateCommand(VehiclePending).ObservesCanExecute(() => CanExecute);
            defectSummary = new DelegateCommand(DefectSummary).ObservesCanExecute(() => CanExecute);
            henkatenManagement = new DelegateCommand(HenkatenManagement).ObservesCanExecute(() => CanExecute);
            GlobalSettings.Instance.IsPendingInspectionMain = false;
            GlobalSettings.Instance.IsVehicleInspection = false;
            GlobalSettings.Instance.IsDefectSummary = false;
            GlobalSettings.Instance.IsHenkatenManagement = false;
            GlobalSettings.Instance.GlobalSpecList = null;
            App.Database.ClearAllDefects();
            GlobalSettings.Instance.GlobalVehicleVIN = string.Empty;
            GlobalSettings.Instance.GlobalSubAssyPart = string.Empty;


        }
        public async override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            await OnLoad();
        }

        async Task OnLoad()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");

                var pendingProcessCountIP = new GetPendingProcessCountIP { userId = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };

                if (GlobalSettings.Instance.IsLineScanned)
                {
                    pendingProcessCountIP.lineID = Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID);

                }
                else if (GlobalSettings.Instance.IsGroupScanned)
                {
                    pendingProcessCountIP.groupID = Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                else
                {
                    pendingProcessCountIP.processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }

                pendingProcessCountIP.isSubAssy = GlobalSettings.Instance.IsSubAssyLine;

                var response = await _vDEMServices.GetPendingProcessCount(pendingProcessCountIP);
                if (response.returnValue >= 0)
                {
                    // Check if the defect count collection is not null and contains items
                    if (response.DefectCount != null && response.DefectCount > 0)
                    {
                        DefectCount = response.DefectCount; // Only assigning the defect count
                    };



                }
            }


            catch (Exception ex)
            {

            }

            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }

        private async void vehicleInspection()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.IsVehicleInspection = true;
                    await UpdateDeviceToken();
                    (Application.Current as App)?.StopHenkatenTimer();
                    if (GlobalSettings.Instance.IsProcessScanned)
                    {
                        if (GlobalSettings.Instance.IsVehicleInspection)
                        {
                            await NavigationService.NavigateAsync("VehicleInspectionSummaryPage");
                        }
                        else
                        {
                            await NavigationService.NavigateAsync("VehicleScanPage");
                        }
                    }
                    else
                    {
                        await NavigationService.NavigateAsync("ProcessSelectionPage");

                    }
                }

            }
            catch (Exception ex)
            {
            }
            finally
            {
                CanExecute = true;
            }
        }

        private async void VehiclePending()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.IsPendingInspectionMain = true;
                    await UpdateDeviceToken();
                    (Application.Current as App)?.StopHenkatenTimer();
                    await NavigationService.NavigateAsync("PendingSummaryPage");
                }

            }
            catch (Exception ex)
            {
            }
            finally
            {
                CanExecute = true;
            }
        }

        private async void DefectSummary()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.IsDefectSummary = true;
                    await UpdateDeviceToken();
                    (Application.Current as App)?.StopHenkatenTimer();
                    await NavigationService.NavigateAsync("ShopDefectCountPage");
                }

            }
            catch (Exception ex)
            {
            }
            finally
            {
                CanExecute = true;
            }
        } 
        private async void HenkatenManagement()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.IsHenkatenManagement = true;
                    (Application.Current as App)?.StartHenkatenTimer();
                    await NavigationService.NavigateAsync("HenkatenListPage");
                }

            }
            catch (Exception ex)
            {
            }
            finally
            {
                CanExecute = true;
            }
        }

        private void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    (Application.Current as App)?.StopHenkatenTimer();
                    NavigationService.NavigateAsync("../ProcessScanPage");
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                CanExecute = true;
            }
        }
        public async Task UpdateDeviceToken()
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                // Use the token and perform your logic, e.g., updating it on your server

                var deviceTokenIP = new DeviceTokenIP
                    {
                        userId = GlobalSettings.Instance.GlobalUserID,
                        deviceId = GlobalSettings.Instance.Device_ID,
                        source = "mobile",
                        divisionId = GlobalSettings.Instance.UserDivId,
                        deviceToken = Guid.NewGuid().ToString(),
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
                        string serverUri = GlobalSettings.Instance.Socket;
                        App.WebSocketClient = WebSocketClient.GetInstance(serverUri);
                        await App.WebSocketClient.ConnectWebSocket(deviceTokenIP.deviceToken);
                    }



            }
            catch (Exception ex)
            {
                // Handle any exceptions from the token refresh logic
                App.WriteLog.Log("UpdateDeviceToken: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }

    }
}
