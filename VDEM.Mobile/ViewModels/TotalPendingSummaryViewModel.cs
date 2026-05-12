using Prism.Navigation;
using Prism.Services;
using System;
using System.Windows.Input;
using VDEM.Mobile.Services;
using Xamarin.Forms;
using VDEM.Lib.Database;
using System.Threading.Tasks;
using VDEM.Lib.Interface.ProcessInspectionSummary;
using Acr.UserDialogs;
using VDEM.Mobile.Resources.AppResources;
using Prism.Commands;
using Plugin.Vibrate;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using VDEM.Mobile.Models;
using System.Linq;
using VDEM.Lib.Interface.VehicleSummary;
using VDEM.Mobile.Interfaces;

namespace VDEM.Mobile.ViewModels
{
    public class TotalPendingSummaryViewModel: ViewModelBase
    {
         
        #region Properties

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

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }
        private string _pendingItem;
        public string PendingItem
        {
            get { return _pendingItem; }
            set { SetProperty(ref _pendingItem, value); }
        }


        private int _totalVehiclesCount;
        public int TotalVehiclesCount
        {
            get { return _totalVehiclesCount; }
            set { SetProperty(ref _totalVehiclesCount, value); }
        }
        private int _totalSubpartsCount;
        public int TotalSubpartsCount
        {
            get { return _totalSubpartsCount; }
            set { SetProperty(ref _totalSubpartsCount, value); }
        }


        private int _totalProcessCount;
        public int TotalProcessCount
        {
            get { return _totalProcessCount; }
            set { SetProperty(ref _totalProcessCount, value); }
        }

       
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private ObservableCollection<TotalPendingSummaryModel> _processSummaryCollection;
        public ObservableCollection<TotalPendingSummaryModel> ProcessSummaryCollection
        {
            get => _processSummaryCollection;
            set => SetProperty(ref _processSummaryCollection, value);
        }
        #endregion
        #region Commands
        public int PendingItemCount => GlobalSettings.Instance.IsSubAssyLine ? TotalVehiclesCount : TotalSubpartsCount;

        public ICommand CancelCommand { get; }

        public ICommand VehicleInfoCommand { get; }


        #endregion
        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleInspectionSummaryViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="pageDialogService">The page dialog service.</param>
        /// <param name="vDEMServices">The v dem services.</param>
        public TotalPendingSummaryViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            VehicleInfoCommand = new DelegateCommand(OnVehicleInfo).ObservesCanExecute(() => CanExecute);
            if (GlobalSettings.Instance.IsSubAssyLine)
            {
                PendingItem = "Total Sub Assembly Part";
            }
            else
            {
                PendingItem = "Total Vehicles";
            }
           

        }

        #region Methods
        /// <summary>
        /// Navigate to ProcessScan page on click of Cancel
        /// </summary>
        public void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    NavigationService.NavigateAsync("../ProcessScanPage");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }

        public void OnVehicleInfo()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.isVehicleInfo = true;
                    NavigationService.NavigateAsync("VehicleScanPage");
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }

        /// <summary>
        /// Called when [load].
        /// </summary>
        async void OnLoad()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");

                var vehiclePendingSummaryIP = new GetVehiclePendingSummaryIP { userId = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };
                if (GlobalSettings.Instance.IsLineScanned)
                {
                    vehiclePendingSummaryIP.lineID = Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID);

                }
                else if (GlobalSettings.Instance.IsGroupScanned)
                {
                    vehiclePendingSummaryIP.groupID = Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                else
                {
                    vehiclePendingSummaryIP.processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }

                vehiclePendingSummaryIP.isSubAssy = GlobalSettings.Instance.IsSubAssyLine;
                var response = await _vDEMServices.TotalVehiclePendingSummary(vehiclePendingSummaryIP);
                if (response != null)
                {
                    if (response.returnValue >= 0)
                    {
                        if (response.tB_M_PROCESS_SUMMARY != null && response.tB_M_PROCESS_SUMMARY.Count > 0)
                        {
                            ProcessSummaryCollection = new ObservableCollection<TotalPendingSummaryModel>();
                            int index = 1;
                            foreach (var defect in response.tB_M_PROCESS_SUMMARY)
                            {
                               
                                TotalPendingSummaryModel pendingSummaryModel = new TotalPendingSummaryModel();
                                pendingSummaryModel.Index = index;
                                pendingSummaryModel.ProcessName = defect.PROCESS_NAME;
                                pendingSummaryModel.PendingCount = defect.PENDING_COUNT;
                                ProcessSummaryCollection.Add(pendingSummaryModel);
                                index++;
                            }
                        }

                        TotalProcessCount = response.ProcessCount;
                        TotalVehiclesCount = response.VehiclesCount;
                        TotalSubpartsCount = response.SubpartCount;


                    }
                    else
                    {
                        await _pageDialogService.DisplayAlertAsync(string.Empty, response.returnMessage, StringResource.OkText);
                    }
                }
                else
                {
                    await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }
        /// <summary>
        /// Called when [navigated to].
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        public async override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            OnLoad();
        }
        #endregion
    }
}
