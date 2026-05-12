using Prism.Navigation;
using Prism.Services;
using System;
using System.Windows.Input;
using VDEM.Mobile.Services;
using Xamarin.Forms;
using System.Threading.Tasks;
using VDEM.Lib.Interface.ProcessInspectionSummary;
using Acr.UserDialogs;
using VDEM.Mobile.Resources.AppResources;
using Prism.Commands;
using Plugin.Vibrate;

namespace VDEM.Mobile.ViewModels
{
    public class VehicleInspectionSummaryViewModel : ViewModelBase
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

        private Image _capturedImage;
        public Image CapturedImage
        {
            get { return _capturedImage; }
            set { SetProperty(ref _capturedImage, value); }
        }

        private int _totalVehicleInspected;
        public int TotalVehicleInspected
        {
            get { return _totalVehicleInspected; }
            set { SetProperty(ref _totalVehicleInspected, value); }
        }

        private int _freshVehicles;
        public int FreshVehicles
        {
            get { return _freshVehicles; }
            set { SetProperty(ref _freshVehicles, value); }
        }

        private int _reInspectedVehicles;
        public int ReInspectionVehicles
        {
            get { return _reInspectedVehicles; }
            set { SetProperty(ref _reInspectedVehicles, value); }
        }

        private int _pendingVehicles;
        public int PendingVehicles
        {
            get { return _pendingVehicles; }
            set { SetProperty(ref _pendingVehicles, value); }
        }

        private int _totalDefectsIdentified;
        public int TotalDefectsIdentified
        {
            get { return _totalDefectsIdentified; }
            set { SetProperty(ref _totalDefectsIdentified, value); }
        }

        private int _defectsAdded;
        public int DefectAdded
        {
            get { return _defectsAdded; }
            set { SetProperty(ref _defectsAdded, value); }
        }

        private int _declarationAdded;
        public int DeclarationAdded
        {
            get { return _declarationAdded; }
            set { SetProperty(ref _declarationAdded, value); }
        }

        private int _itemsChecked;
        public int ItemsChecked
        {
            get { return _itemsChecked; }
            set { SetProperty(ref _itemsChecked, value); }
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get { return _isBusy; }
            set { SetProperty(ref _isBusy, value); }
        }
        private int _specItems;
        public int SpecItems
        {
            get { return _specItems; }
            set { SetProperty(ref _specItems, value); }
        }
        private string _previousVehicle;
        public string PreviousVehicle
        {
            get { return _previousVehicle; }
            set { SetProperty(ref _previousVehicle, value); }
        }
        private bool _IsPreviousVisible;
        public bool IsPreviousVisible
        {
            get { return _IsPreviousVisible; }
            set { SetProperty(ref _IsPreviousVisible, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        #endregion
        #region Commands
        public ICommand CancelCommand { get; }

        public ICommand VehicleInfoCommand { get; }
        public ICommand StartInspectionCommand { get; }
        public ICommand AddDefectCommand { get; set; }
        #endregion        
        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleInspectionSummaryViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="pageDialogService">The page dialog service.</param>
        /// <param name="vDEMServices">The v dem services.</param>
        public VehicleInspectionSummaryViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift "+ GlobalSettings.Instance.GlobalShiftName;
            PreviousVehicle = GlobalSettings.Instance.PreviousVehicle;
            IsPreviousVisible = !string.IsNullOrEmpty(PreviousVehicle);
            CanExecute = true;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
            VehicleInfoCommand = new DelegateCommand(OnVehicleInfo).ObservesCanExecute(() => CanExecute);
            StartInspectionCommand = new DelegateCommand(async () => await OnStartInspection()).ObservesCanExecute(() => CanExecute);
            AddDefectCommand = new DelegateCommand(AddDefectCommandAction).ObservesCanExecute(() => CanExecute);
        }

        #region Methods
        /// <summary>
        /// Navigate to ProcessScan page on click of Cancel
        /// </summary>
        public void OnCancel()
        {
            try
            {
                if(CanExecute)
                {
                    CanExecute = false;
                    if (GlobalSettings.Instance.IsProcessScanned)
                    {
                        NavigationService.NavigateAsync("FunctionSelectionPage");
                    }
                    else
                    {
                        if (GlobalSettings.Instance.IsVehicleInspection)
                        {
                            NavigationService.NavigateAsync("ProcessSelectionPage");
                        }
                        else
                        {
                            NavigationService.NavigateAsync("../ProcessScanPage");
                        }
                    }
                }
            }
            catch(Exception ex)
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
        /// Proceed with vehicle scanning on click of start inspection
        /// </summary>
        async Task OnStartInspection()
        {
            try
            {
                if(CanExecute)
                {
                    CanExecute = false;
                    //var v = CrossVibrate.Current;
                    
                    //v.Vibration(TimeSpan.FromMilliseconds(200));
                    //await Task.Delay(400);
                    //v.Vibration(TimeSpan.FromMilliseconds(400));
                    await NavigationService.NavigateAsync("VehicleScanPage");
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
        /// On click of add defect button
        /// </summary>
        public async void AddDefectCommandAction()
        {
            try
            {
                //var np = new NavigationParameters();
                //np.Add("FromAddDefect", true);
                if(CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.IsSingleDefectAddition = true;
                    await NavigationService.NavigateAsync("VehicleScanPage");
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
                var userdetails = new GetDailyProcessInspectionSummaryIP { userId = GlobalSettings.Instance.GlobalUserID, shiftId = Convert.ToInt32(GlobalSettings.Instance.GlobalShiftID), processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile", isSubAssy = GlobalSettings.Instance.IsSubAssyLine ? 1: 0};
                var response = await _vDEMServices.PostVehicleInspectionSummary(userdetails);
                if(response != null)
                {
                    if(response.returnValue >= 0)
                    {
                        TotalVehicleInspected = response.totalVehicleInspected;
                        FreshVehicles = response.freshVehicles;
                        ReInspectionVehicles = response.reInspectionVehicles;
                        PendingVehicles = response.pendingVehicles;
                        TotalDefectsIdentified = response.totalDefectsIdentified;
                        DefectAdded = response.defectAdded;
                        DeclarationAdded = response.declarationAdded;
                        ItemsChecked = response.ItemsChecked;
                        SpecItems = response.specItems;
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
            catch(Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: "+ ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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
            if (parameters.ContainsKey("SingleDefect"))
            {
                await NavigationService.NavigateAsync("AddDefectPage");
            }

            GlobalSettings.Instance.GlobalSpecList = null;
            OnLoad();
        }
        #endregion
    }
}
