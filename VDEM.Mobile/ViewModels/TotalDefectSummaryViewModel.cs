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
    public class TotalDefectSummaryViewModel : ViewModelBase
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


        private int _totalVehiclesCount;
        public int TotalVehiclesCount
        {
            get { return _totalVehiclesCount; }
            set { SetProperty(ref _totalVehiclesCount, value); }
        }

        private int _totalDefectsCount;
        public int TotalDefectsCount
        {
            get { return _totalDefectsCount; }
            set { SetProperty(ref _totalDefectsCount, value); }
        }

        private int _totalDeclarationCount;
        public int TotalDeclarationCount
        {
            get { return _totalDeclarationCount; }
            set { SetProperty(ref _totalDeclarationCount, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private ObservableCollection<TotalDefectSummaryModel> _rankSummaryCollection;
        public ObservableCollection<TotalDefectSummaryModel> RankSummaryCollection
        {
            get => _rankSummaryCollection;
            set => SetProperty(ref _rankSummaryCollection, value);
        }
        #endregion
        #region Commands
        public ICommand CancelCommand { get; }

        public ICommand VehicleInfoCommand { get; }


        #endregion
        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleInspectionSummaryViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="pageDialogService">The page dialog service.</param>
        /// <param name="vDEMServices">The v dem services.</param>
        public TotalDefectSummaryViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            VehicleInfoCommand = new DelegateCommand(OnVehicleInfo).ObservesCanExecute(() => CanExecute);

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

                var vehicleSummaryIP = new GetVehicleSummaryIP { userId = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };
                if (GlobalSettings.Instance.IsLineScanned)
                {
                    vehicleSummaryIP.lineID = Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID);

                }
                else if (GlobalSettings.Instance.IsGroupScanned)
                {
                    vehicleSummaryIP.groupID = Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                else
                {
                    vehicleSummaryIP.processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                vehicleSummaryIP.userDivID = GlobalSettings.Instance.UserDivId;
                vehicleSummaryIP.selectedShopID = GlobalSettings.Instance.SelectedShopId;
                vehicleSummaryIP.userShopID = GlobalSettings.Instance.UserShopId;
                vehicleSummaryIP.selectedDivID = GlobalSettings.Instance.SelectedDivId;
                vehicleSummaryIP.OnShopSelected = GlobalSettings.Instance.OnShopDeclared;
                vehicleSummaryIP.ByShopSelected = GlobalSettings.Instance.ByShopDeclared;
                vehicleSummaryIP.IsSubAssy = GlobalSettings.Instance.IsSubAssyLine;
                var access = GlobalSettings.Instance.FunctionalAccess;
                vehicleSummaryIP.isInspectionProcess = (access == "Quality Inspection+Pending Inspection+Henkaten" || access == "Quality Gate+Pending Inspection+Inline Repair+Henkaten") ? 1 : 0;
                var response = await _vDEMServices.TotalVehicleSummary(vehicleSummaryIP);
                if (response != null)
                {
                    if (response.returnValue >= 0)
                    {
                        if (response.tB_M_RANK_SUMMARY != null && response.tB_M_RANK_SUMMARY.Count > 0)
                        {
                            RankSummaryCollection = new ObservableCollection<TotalDefectSummaryModel>();
                            foreach (var defect in response.tB_M_RANK_SUMMARY)
                            {

                                TotalDefectSummaryModel defectSummaryModel = new TotalDefectSummaryModel();
                                defectSummaryModel.RankName = defect.RANK_NAME;
                                defectSummaryModel.DefectCount = defect.DEFECT_COUNT;
                                RankSummaryCollection.Add(defectSummaryModel);

                            }
                        }
                        TotalDeclarationCount = response.TotalDeclaration;
                        TotalDefectsCount = response.TotalDefectsCount;
                        TotalVehiclesCount = response.TotalVehiclesCount;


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
