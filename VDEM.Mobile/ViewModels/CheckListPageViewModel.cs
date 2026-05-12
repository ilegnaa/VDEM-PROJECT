using Acr.UserDialogs;
using Java.Lang.Reflect;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenCheckitem;
using VDEM.Mobile.Database;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using VDEM.Mobile.Helpers;
using Prism.AppModel;
using Prism.Common;
using VDEM.Mobile.Services.Base;
using System.ComponentModel;
using VDEM.Lib.Interface.RepairDefectDetails;
using static Android.Util.EventLogTags;
using static Android.Graphics.ColorSpace;

namespace VDEM.Mobile.ViewModels
{
    public class CheckListPageViewModel : ViewModelBase
    {
        #region Properties
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public event Action RequestFocus;
        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        public DateTime _date = DateTime.Now;
        public DateTime Date
        {
            get { return _date; }
        }

        private string _shiftName;
        public string ShiftName
        {
            get { return _shiftName; }
            set { SetProperty(ref _shiftName, value); }
        }

        private bool _isVisible;
        public bool Isvisible
        {
            get { return _isVisible; }
            set { SetProperty(ref _isVisible, value); }
        }
        private string _userName;
        public string UserName
        {
            get { return _userName; }
            set { SetProperty(ref _userName, value); }
        }
        private string _vehicleNumber;
        public string VehicleNumber
        {
            get { return _vehicleNumber; }
            set { SetProperty(ref _vehicleNumber, value); }
        }
        private string _vehicleSchedule;
        public string VehicleSchedule
        {
            get { return _vehicleSchedule; }
            set { SetProperty(ref _vehicleSchedule, value); }
        }
        private ObservableCollection<SpecMainModel> _mainSpecList;
        public ObservableCollection<SpecMainModel> MainSpecList
        {
            get { return _mainSpecList; }
            set { SetProperty(ref _mainSpecList, value); }
        }
        private ObservableCollection<SpecMainModel> _mainSpecData;
        public ObservableCollection<SpecMainModel> MainSpecData
        {
            get { return _mainSpecData; }
            set { SetProperty(ref _mainSpecData, value); }
        }

        private ObservableCollection<SpecInspectionModel> _specInspectionList;
        public ObservableCollection<SpecInspectionModel> SpecInspectionList
        {
            get { return _specInspectionList; }
            set { SetProperty(ref _specInspectionList, value); }
        }
        private ObservableCollection<AreaInspectionModel> _areaInspectionList;
        public ObservableCollection<AreaInspectionModel> AreaInspectionList
        {
            get { return _areaInspectionList; }
            set { SetProperty(ref _areaInspectionList, value); }
        }
        private ObservableCollection<AreaInspectionModel> _pendingInspectionList;
        public ObservableCollection<AreaInspectionModel> PendingInspectionList
        {
            get { return _pendingInspectionList; }
            set { SetProperty(ref _pendingInspectionList, value); }
        }
        private string _processName;
        public string ProcessName
        {
            get { return _processName; }
            set { SetProperty(ref _processName, value); }
        }
        private string _process;
        public string Process
        {
            get { return _process; }
            set { SetProperty(ref _process, value); }
        }
        private bool _areaVisibility;
        public bool AreaVisibility
        {
            get { return _areaVisibility; }
            set { SetProperty(ref _areaVisibility, value); }
        }
        private int _currentSpecId;
        public int CurrentSpecId
        {
            get { return _currentSpecId; }
            set { SetProperty(ref _currentSpecId, value); }
        }
        private bool _isPreviousEnabled;
        public bool IsPreviousEnabled
        {
            get { return _isPreviousEnabled; }
            set { SetProperty(ref _isPreviousEnabled, value); }
        }
        private string _specInspecCompleteButton;
        public string SpecInspecCompleteButton
        {
            get { return _specInspecCompleteButton; }
            set { SetProperty(ref _specInspecCompleteButton, value); }
        }
        private bool _isSpecInspecComplete;
        public bool IsSpecInspecCompleted
        {
            get { return _isSpecInspecComplete; }
            set { SetProperty(ref _isSpecInspecComplete, value); }
        }
        private bool _isInspectionPage;
        public bool IsInspectionPage
        {
            get { return _isInspectionPage; }
            set { SetProperty(ref _isInspectionPage, value); }
        }
        private double _specProgress;
        public double SpecProgress
        {
            get { return _specProgress; }
            set { SetProperty(ref _specProgress, value); }
        }
        private TB_R_DEFECT_DETAILS _DefectDetail;
        public TB_R_DEFECT_DETAILS DefectDetail
        {
            get { return _DefectDetail; }
            set { _DefectDetail = value; }
        }
        private List<TB_M_REPAIR_STATUS> _repairList;
        public List<TB_M_REPAIR_STATUS> RepairList
        {
            get { return _repairList; }
            set { SetProperty(ref _repairList, value); }
        }
        private int _entryCount;
        public int EntryCount
        {
            get { return _entryCount; }
            set { SetProperty(ref _entryCount, value); }
        }
        private bool _noAreaItems;
        public bool NoAreaItems
        {
            get { return _noAreaItems; }
            set { SetProperty(ref _noAreaItems, value); }
        }
        private bool _noSpecData;
        public bool NoSpecData
        {
            get { return _noSpecData; }
            set { SetProperty(ref _noSpecData, value); }
        }

        private string _currentSpecName;
        public string CurrentSpecName
        {
            get { return _currentSpecName; }
            set { SetProperty(ref _currentSpecName, value); }
        }
        private string _currentSpecNo;
        public string CurrentSpecNo
        {
            get { return _currentSpecNo; }
            set { SetProperty(ref _currentSpecNo, value); }
        }
        private int _specSlider;
        public int SpecSlider
        {
            get { return _specSlider; }
            set { SetProperty(ref _specSlider, value); }
        }
        private int _specListCount;
        public int SpecListCount
        {
            get { return _specListCount; }
            set { SetProperty(ref _specListCount, value); }
        }

        private Style _buttonStyle;
        public Style ButtonStyle
        {
            get { return _buttonStyle; }
            set { SetProperty(ref _buttonStyle, value); }
        }
        private bool _isFirstLoad;
        public bool IsFirstLoad
        {
            get { return _isFirstLoad; }
            set { SetProperty(ref _isFirstLoad, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }

        private decimal _PK_ID_VEHICLE_AREA;
        public decimal PK_ID_VEHICLE_AREA
        {
            get { return _PK_ID_VEHICLE_AREA; }
            set { _PK_ID_VEHICLE_AREA = value; }
        }
        private decimal _PK_ID_SPEC_CHECK_ITEM;
        public decimal PK_ID_SPEC_CHECK_ITEM
        {
            get { return _PK_ID_SPEC_CHECK_ITEM; }
            set { _PK_ID_SPEC_CHECK_ITEM = value; }
        }
        private decimal _PK_ID_INSPECTION_CHECK_ITEM;
        public decimal PK_ID_INSPECTION_CHECK_ITEM
        {
            get { return _PK_ID_INSPECTION_CHECK_ITEM; }
            set { _PK_ID_INSPECTION_CHECK_ITEM = value; }
        }
        private int _DeclarationType;
        public int DeclarationType
        {
            get { return _DeclarationType; }
            set { _DeclarationType = value; }
        }
        private string _DefectRepairPage;
        public string DefectRepairPage
        {
            get { return _DefectRepairPage; }
            set { _DefectRepairPage = value; }
        }
        private double _pk_id_veh_defect_h;
        public double PK_ID_VEH_DEFECT_H
        {
            get { return _pk_id_veh_defect_h; }
            set { SetProperty(ref _pk_id_veh_defect_h, value); }
        }
        private int _repairIndex;
        public int RepairIndex
        {
            get { return _repairIndex; }
            set { SetProperty(ref _repairIndex, value); }
        }
        private string _description;
        public string Description
        {
            get { return _description; }
            set { SetProperty(ref _description, value); }
        }
        private string _specCondition;
        public string SpecCondition
        {
            get { return _specCondition; }
            set { SetProperty(ref _specCondition, value); }
        }
        private decimal _DECLARATION_TYPE;
        public decimal DECLARATION_TYPE
        {
            get { return _DECLARATION_TYPE; }
            set { _DECLARATION_TYPE = value; }
        }
        private decimal _PK_ID_PROBLEM_SRC;
        public decimal PK_ID_PROBLEM_SRC
        {
            get { return _PK_ID_PROBLEM_SRC; }
            set { _PK_ID_PROBLEM_SRC = value; }
        }
        private int _APPLICABLE_SCHEDULE_ID;
        public virtual int APPLICABLE_SCHEDULE_ID
        {
            get { return this._APPLICABLE_SCHEDULE_ID; }
            set { this._APPLICABLE_SCHEDULE_ID = value; }
        }

        private bool _IS_MOBILE_SYNC_APPLICABLE;
        public virtual bool IS_MOBILE_SYNC_APPLICABLE
        {
            get { return this._IS_MOBILE_SYNC_APPLICABLE; }
            set { this._IS_MOBILE_SYNC_APPLICABLE = value; }
        }
        public FormattedString AreaDisplay
        {
            get
            {
                return new FormattedString
                {
                    Spans =
            {
                new Span { Text = "$", ForegroundColor=Color.Black },
                new Span { Text = "$", ForegroundColor=Color.Black },
                new Span { Text = "$", ForegroundColor=Color.Gray },
                new Span { Text = "$", ForegroundColor=Color.Gray }
            }
                };
            }
        }

       
        private string _sliderColor;
        public string SliderColor
        {
            get { return _sliderColor; }
            set { SetProperty(ref _sliderColor, value); }
        }

        private bool _frameEngineData;
        public bool FrameEngineData
        {
            get { return _frameEngineData; }
            set { SetProperty(ref _frameEngineData, value); }
        }

        private ImageSource _frameEngineImage;
        public ImageSource FrameEngineImage
        {
            get { return _frameEngineImage; }
            set { SetProperty(ref _frameEngineImage, value); }
        }
        private string _field;
        public string Field
        {
            get { return _field; }
            set { SetProperty(ref _field, value); }
        }
        private string _stdFieldValue;
        public string StdFieldValue
        {
            get { return _stdFieldValue; }
            set { SetProperty(ref _stdFieldValue, value); }
        }
        private string _entryFieldValue;
        public string EntryFieldValue
        {
            get { return _entryFieldValue; }
            set { SetProperty(ref _entryFieldValue, value); }
        }
        public string _frameEngineBackgroundColor;
        public string FrameEngineBackgroundColor
        {
            get { return _frameEngineBackgroundColor; }
            set { SetProperty(ref _frameEngineBackgroundColor, value); }
        }
        private string _placeHolderValue;
        public string PlaceHolderValue
        {
            get { return _placeHolderValue; }
            set { SetProperty(ref _placeHolderValue, value); }
        }

        private string _defDescription;
        public string DefDescription
        {
            get { return _defDescription; }
            set { SetProperty(ref _defDescription, value); }
        }

        private string _enteredValue;
        public string EnteredValue
        {
            get { return _enteredValue; }
            set { SetProperty(ref _enteredValue, value); }
        }

        private bool _vinmsOkVisible;
        public bool VinmsOkVisible
        {
            get { return _vinmsOkVisible; }
            set { SetProperty(ref _vinmsOkVisible, value); }
        }

        private bool _defDescVisible;
        public bool DefDescVisible
        {
            get { return _defDescVisible; }
            set { SetProperty(ref _defDescVisible, value); }
        }
        private bool _specCompleted;
        public bool SpecCompleted
        {
            get { return _specCompleted; }
            set { SetProperty(ref _specCompleted, value); }
        }
        private bool _areaCompleted;
        public bool AreaCompleted
        {
            get { return _areaCompleted; }
            set { SetProperty(ref _areaCompleted, value); }
        }
        private bool _isSpecDefect;
        public bool IsSpecDefect
        {
            get { return _isSpecDefect; }
            set { SetProperty(ref _isSpecDefect, value); }
        }
        private bool _isAreaDefect;
        public bool IsAreaDefect
        {
            get { return _isAreaDefect; }
            set { SetProperty(ref _isAreaDefect, value); }
        }
        private bool _isSubmitVisible;
        public bool IsSubmitVisible
        {
            get { return _isSubmitVisible; }
            set { SetProperty(ref _isSubmitVisible, value); }
        }
        private bool _subPrtDocking;
        public bool SubPrtDocking
        {
            get { return _subPrtDocking; }
            set { SetProperty(ref _subPrtDocking, value); }
        }
        private bool _isSliderArrowVisible;
        public bool IsSliderArrowVisible
        {
            get { return _isSliderArrowVisible; }
            set { SetProperty(ref _isSliderArrowVisible, value); }
        }
        private bool _isExitVisible;
        public bool IsExitVisible
        {
            get { return _isExitVisible; }
            set { SetProperty(ref _isExitVisible, value); }
        }
        private bool _isSubmitEnabled;
        public bool IsSubmitEnabled
        {
            get { return _isSubmitEnabled; }
            set { SetProperty(ref _isSubmitEnabled, value); }
        }
        private bool _checkEnabled;
        public bool CheckEnabled
        {
            get { return _checkEnabled; }
            set { SetProperty(ref _checkEnabled, value); }
        }
        private bool _checkVisible;
        public bool CheckVisible
        {
            get { return _checkVisible; }
            set { SetProperty(ref _checkVisible, value); }
        }
        private bool _specVisible;
        public bool SpecVisible
        {
            get { return _specVisible; }
            set { SetProperty(ref _specVisible, value); }
        }
        private bool _isPreviousIconVisible;
        public bool IsPreviousIconVisible
        {
            get { return _isPreviousIconVisible; }
            set { SetProperty(ref _isPreviousIconVisible, value); }
        }
        private Style _submitStyle;
        public Style SubmitStyle
        {
            get { return _submitStyle; }
            set { SetProperty(ref _submitStyle, value); }
        }
        private bool _isSyncPending;
        public bool IsSyncPending
        {
            get { return _isSyncPending; }
            set { SetProperty(ref _isSyncPending, value); }
        }

        private bool _isCollectionEnabled;
        public bool IsCollectionEnabled
        {
            get { return _isCollectionEnabled; }
            set { SetProperty(ref _isCollectionEnabled, value); }
        }


        public bool isVIN_ok { get; set; }
        public bool isENG_ok { get; set; }
        public bool isENGPref_ok { get; set; }

        public TB_M_PENDING_SELECTED pendingSelected;
        public RabbitChaseModel rabbitChaseModel = new RabbitChaseModel();

        #endregion
        #region Commands
        //Area Inspec Commands
        public ICommand AreaItemTappedCommand { get; }
        public ICommand AreaButtonClicked { get; }
        public ICommand AreaItemDoubleTappedCommand { get; set; }
        public ICommand SelectAllCommand { get; set; }
        public ICommand AreaInspecCompleteCommand { get; set; }
        public ICommand InspectionCompleteCommand { get; }
        //Spec Inspec Commands
        public ICommand SpecItemTappedCommand { get; }
        public ICommand SpecGALCTappedCommand { get; }
        public ICommand SpecGALCOkCommand { get; }
        public ICommand SpecButtonClicked { get; }
        public ICommand SpecExitCommand { get; }
        public ICommand SpecOutCommand { get; }
        public ICommand VehicleScheduledCommand { get; }
        public ICommand SpecSubmitCommand { get; }
        public ICommand SpecPreviousCommand { get; }
        public ICommand SpecDraggedCommand { get; set; }

        public ICommand HomeCommand { get; set; }
        //Pending Inspec Commands
        public ICommand PendingItemTappedCommand { get; set; }
        public ICommand PendingCancelCommand { get; set; }
        public ICommand PendingCompleteCommand { get; set; }
        public ICommand SelectAllPendingCommand { get; set; }
        public ICommand PendingTappedCommand { get; set; }
        public ICommand SpecLeftArrowCommand { get; set; }
        public ICommand SpecRightArrowCommand { get; set; }

        #endregion
        public CheckListPageViewModel(INavigationService navigationService) : base(navigationService)
        {

        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CheckListPageViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        public CheckListPageViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            EntryCount = GlobalSettings.Instance.GlobalVehicleEntry;
            UserName = GlobalSettings.Instance.GlobalUserID;
            if (string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalManualCode) || GlobalSettings.Instance.GlobalManualCode.Trim() == "#")
            {
                VehicleNumber = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + " - ";
            }
            else
            {
                VehicleNumber = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + GlobalSettings.Instance.GlobalManualCode + " - ";
            }
            if (GlobalSettings.Instance.Schedule_Year == 0 || string.IsNullOrWhiteSpace(GlobalSettings.Instance.Schedule_Sequence))
            {
                VehicleSchedule = "No Schedule Available";
            }
            else
            {
                VehicleSchedule = "(" + GlobalSettings.Instance.Schedule_Year + "-" + GlobalSettings.Instance.Schedule_Sequence + ")";
            }

            ProcessName = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            Process = GlobalSettings.Instance.GlobalProcessName;
            SpecInspecCompleteButton = "Exit";
            CurrentSpecId = 0;
            SpecSlider = 0;
            SpecListCount = 1;
            IsPreviousEnabled = false;
            IsInspectionPage = true;
            IsFirstLoad = true;
            //AreaVisibility = true;
            IsPreviousIconVisible = false;
            CanExecute = true;
            SliderColor = "#FFFFFF";
            FrameEngineBackgroundColor = "#A9A9A9";
            Field = "";
            StdFieldValue = "";
            PlaceHolderValue = "SCAN QR";
            EnteredValue = string.Empty;
            GlobalSettings.Instance.IsSyncPendingConfirmed = false;
            SubmitStyle = Application.Current.Resources.TryGetValue("GrayButton", out var style)
                ? (Style)style
                : null;
            IsCollectionEnabled = true;

            try
            {
                if (GlobalSettings.Instance.IsDefectSummary || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten" || GlobalSettings.Instance.FunctionalAccess == "InLine Repair")
                {
                    Isvisible = false;
                }
                else if (GlobalSettings.Instance.IsPendingInspectionMain || GlobalSettings.Instance.IsVehicleInspection|| GlobalSettings.Instance.FunctionalAccess == "Quality Inspection" || GlobalSettings.Instance.FunctionalAccess == "Quality Gate" )
                {
                    Isvisible = true;
                }
            }

            catch (Exception ex)
            {

            }

            //Commands
            AreaButtonClicked = new Command(() => { AreaVisibility = true; });
            SpecButtonClicked = new Command(() => { AreaVisibility = false; });
            SpecItemTappedCommand = new DelegateCommand<SpecInspectionModel>(SpecItemTappedAction)
                                .ObservesCanExecute(() => CanExecute); SpecGALCTappedCommand = new Command<TextChangedEventArgs>((x) => SpecGALCTappedAction(x));
            SpecGALCOkCommand = new Command(SpecOkTappedAction);
            //SpecGALCTappedCommand = new Command(() => { SpecItemTappedAction(MainSpecList[GlobalSettings.Instance.GlobalCurrentSpecID].SpecInspecList[0]); });
            AreaItemTappedCommand = new DelegateCommand<AreaInspectionModel>(async (x) => await AreaItemTappedAction(x)).ObservesCanExecute(() => CanExecute);
            SpecExitCommand = new Command(SpecExitAction);
            SpecOutCommand = new Command(SpecOutAction);
            VehicleScheduledCommand = new Command(VehicleScheduledAction);
            SpecSubmitCommand = new Command(SpecSubmitAction);
            SpecPreviousCommand = new Command(SpecPreviousAction);
            AreaInspecCompleteCommand = new DelegateCommand(async () => await AreaInspecCompleteAction());
            InspectionCompleteCommand = new DelegateCommand(async () => await InspectionCompleteAction()).ObservesCanExecute(() => CanExecute);
            HomeCommand = new DelegateCommand(async () => await HomeCommandAction()).ObservesCanExecute(() => CanExecute);
            AreaItemDoubleTappedCommand = new Command<AreaInspectionModel>(AreaItemDoubleTappedAction);
            SelectAllCommand = new Command(SelectAllAction);
            PendingItemTappedCommand = new Command<AreaInspectionModel>(PendingItemTappedAction);
            PendingCancelCommand = new Command(PendingCancelAction);
            PendingCompleteCommand = new DelegateCommand(PendingCompleteAction).ObservesCanExecute(() => CanExecute);
            SelectAllPendingCommand = new Command(SelectAllPendingAction);
            PendingTappedCommand = new Command(PendingTappedAction);
            //Enhancement
            SpecDraggedCommand = new Command(SpecDraggedAction);
            SpecLeftArrowCommand = new Command(SpecPreviousAction);
            SpecRightArrowCommand = new Command(SpecNextAction);
            AreaInspectionList = new ObservableCollection<AreaInspectionModel>();
            //MainSpecList = new ObservableCollection<SpecMainModel>();
            if (GlobalSettings.Instance.GlobalSpecItems != null && GlobalSettings.Instance.GlobalSpecItems.Count > 0)
                MainSpecList = new ObservableCollection<SpecMainModel>(GlobalSettings.Instance.GlobalSpecItems);
            else
                MainSpecList = new ObservableCollection<SpecMainModel>();
            App.Database.GetPr_Sfx_ClrId();
            App.Database.GetDefectPriorityList();




        }
        #region Methods
        private async Task AreaInspecCompleteAction()
        {

            try
            {
                UserDialogs.Instance.ShowLoading();
                GlobalSettings.Instance.IsAreaInspecCompleted = true;
                if (GlobalSettings.Instance.IsSpecInspecCompleted || MainSpecList.Count == 0)
                    await InspectionCompleteAction();
                else
                    AreaVisibility = false;

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }
        private async void SpecOkTappedAction()
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                if (!string.IsNullOrEmpty(EnteredValue))
                {
                    EntryFieldValue = EnteredValue;
                    DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();
                    SpecItemTappedAction(MainSpecList[CurrentSpecId].SpecInspecList[0]);
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SpecOkTappedAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }
        private void SpecGALCTappedAction(TextChangedEventArgs obj)
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                EntryFieldValue = obj.NewTextValue;
                if (!string.IsNullOrEmpty(EntryFieldValue))
                {
                    if (!VinmsOkVisible)
                    {
                        if (MainSpecList[CurrentSpecId].PART_SCAN_FLAG)
                        {
                            SpecItemTappedAction(MainSpecList[CurrentSpecId].SpecInspecList[0]);
                        }
                        else if (MainSpecList[CurrentSpecId].GALC_FLAG)
                        {
                            SpecItemTappedAction(MainSpecList[CurrentSpecId].SpecInspecList[0]);
                        }
                        EntryFieldValue = "";
                        DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();
                    }

                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SpecGALCTappedAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }

        }
        /// <summary>
        /// To fetch the Existing Inspection Data from local db
        /// </summary>
        public async void Init()
        {
            try
            {

                if ((pendingSelected != null && pendingSelected.PK_ID_SPEC_CHECK_ITEM != 0) || (DeclarationType==2 && DefectRepairPage== "DefectRepairPage" && MainSpecData != null)|| (DECLARATION_TYPE == 6 && pendingSelected.PK_ID_SPEC_CHECK_ITEM == 0))
                {
                    FetchSpecItems();
                    return;
                }

                UserDialogs.Instance.ShowLoading("Loading...");
                //Area Inspection

                var areaDetails = App.Database.GetAreaInspecItems();
                if (pendingSelected != null && pendingSelected.PK_ID_VEHICLE_AREA != 0)
                {
                    if (GlobalSettings.Instance.Is_Mobile_NotSynced)
                    {
                        await Application.Current.MainPage.DisplayAlert(
     "Notice",
     "This item cannot be accessed yet. Scheduled mobile sync time has not been reached.",
     "OK"
 );
                        await NavigationService.NavigateAsync("PendingSummaryPage");

                    }
                    // Filter areaDetails to only include the specific VEHICLE_AREA from pendingSelected
                    areaDetails = areaDetails.Where(x => x.PK_ID_AREA == pendingSelected.PK_ID_VEHICLE_AREA).ToList();
                    if (!areaDetails.Any())
                    {
                        await Application.Current.MainPage.DisplayAlert(
                                "Error",
                                "No matching item found. This item can be closed from the web only.",
                                "OK"
                            );


                        await NavigationService.NavigateAsync("PendingSummaryPage");
                }
                }
                var areaId = areaDetails.Select(x => x.PK_ID_AREA).Distinct();
                var checkItemId = areaDetails.OrderBy(x => x.INSP_CHECK_ITEM_SEQUENCE).Select(x => x.PK_ID_INSP_CHECK_ITEM).ToList();
                AreaInspectionList = new ObservableCollection<AreaInspectionModel>();
                foreach (var i in areaId)
                {
                    Tuple<string, string> areaName_Image = App.Database.GetAreaBasedOnId(i);
                    var areaImg = DependencyService.Get<IAccessFileService>().RetriveFile(areaName_Image.Item2);
                    ImageSource Prio_Img = null;
                    var Pr_List = App.Database.GetPriorityImage_ForArea(areaDetails.Where(x => x.PK_ID_AREA == i).Select(x => x.PK_ID_INSP_CHECK_ITEM).ToList());
                    if (Pr_List is object) Prio_Img = DependencyService.Get<IAccessFileService>().RetriveFile(Pr_List);
                    var n = new AreaInspectionModel
                    {
                        AreaSeq = areaDetails.Where(x => x.PK_ID_AREA == i).Select(x => x.AREA_SEQUENCE).FirstOrDefault() + "] ",
                        AreaName = areaName_Image.Item1,
                        AreaId = i,
                        AreaImage = areaImg == null ? "Empty_Image.png" : areaImg,
                        PriorityImage = Prio_Img,
                    };
                    AreaInspectionList.Add(n);
                }

                PendingInspectionList = new ObservableCollection<AreaInspectionModel>(AreaInspectionList);
                if( (GlobalSettings.Instance.GlobalSpecItems != null && GlobalSettings.Instance.GlobalSpecItems.Count > 0) && ((pendingSelected != null && pendingSelected.PK_ID_VEHICLE_AREA == 0) || GlobalSettings.Instance.IsVehicleInspection || GlobalSettings.Instance.FunctionalAccess == "Quality Gate" || GlobalSettings.Instance.FunctionalAccess == "Quality Inspection"))
                    MainSpecList = new ObservableCollection<SpecMainModel>(GlobalSettings.Instance.GlobalSpecItems);
                else
                    MainSpecList = new ObservableCollection<SpecMainModel>();

                //Spec Inspection
                if ((pendingSelected == null || pendingSelected.PK_ID_SPEC_CHECK_ITEM == 0 ) && ((pendingSelected != null && pendingSelected.PK_ID_VEHICLE_AREA == 0) || GlobalSettings.Instance.IsVehicleInspection || GlobalSettings.Instance.FunctionalAccess == "Quality Gate" || GlobalSettings.Instance.FunctionalAccess == "Quality Inspection" || SubPrtDocking))


                {
                    // Spec Inspection
                    FetchSpecItems();
                }



                //FrameEngineData = false;
                if (MainSpecList.Count > 0)
                {
                    NoSpecData = MainSpecList.Count == 0;
                    AreaVisibility = MainSpecList.Count == 0;
                }
                else
                {
                    // Handle the case where MainSpecList is null
                    NoSpecData = true;
                    //To handle spec 1st
                    AreaVisibility = true;
                }
                NoAreaItems = AreaInspectionList.Count == 0;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
                App.WriteLog.Log("Close", "Check List Init method", "");
            }
        }
        public void UpdateAreaDefects()
        {
            var getExistingDefects = App.Database.GetAll_Area_WholeArea_Defects();
            var areaData = getExistingDefects.Select(x => x.PK_ID_AREA).ToList();
            var WholeArea = getExistingDefects.Where(x => x.PK_ID_CHEKITEM_GR_ABR_CON == 0).Select(x => x.PK_ID_AREA).ToList();
            var areaPending = App.Database.GetAll_AreaPending().Select(x => x.PK_ID_AREA).ToList();

            IsAreaDefect = getExistingDefects.Count > 0;
            foreach (var i in AreaInspectionList)
            {
                if (areaData.Contains(i.AreaId))
                {
                    i.ItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                }
                else if (WholeArea.Contains(i.AreaId))
                {
                    i.ItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                    i.IsWholeDefect = true;
                }
                else if (!areaPending.Contains(i.AreaId))
                    i.ItemBgColor = Color.White;
            }
        }
        public async void FetchSpecItems()
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                MainSpecList = new ObservableCollection<SpecMainModel>();
                GlobalSettings.Instance.IsSyncPendingConfirmed = false;
                if (GlobalSettings.Instance.GlobalSpecList != null && GlobalSettings.Instance.GlobalSpecList.Count > 0)
                {
                    MainSpecList = new ObservableCollection<SpecMainModel>(GlobalSettings.Instance.GlobalSpecList);
                }
                else if (DeclarationType == 2 && DefectRepairPage == "DefectRepairPage" && MainSpecData != null)
                {
                    MainSpecList = new ObservableCollection<SpecMainModel>(MainSpecData);
                }
                else
                {
                    var GetSequence = App.Database.GetSpecMapping();
                    if (pendingSelected != null && pendingSelected.PK_ID_SPEC_CHECK_ITEM != 0)
                    {
                        if(GlobalSettings.Instance.Is_Mobile_NotSynced)
                        {
                            await Application.Current.MainPage.DisplayAlert(
     "Notice",
     "This item cannot be accessed yet. Scheduled mobile sync time has not been reached.",
     "OK"
 );
                            await NavigationService.NavigateAsync("PendingSummaryPage");

                        }
                        // Filter areaDetails to only include the specific VEHICLE_AREA
                        GetSequence = GetSequence.Where(x => x.PK_ID_SPEC_CHECK_ITEM == pendingSelected.PK_ID_SPEC_CHECK_ITEM).ToList();

                        // Check if no items are found after filtering
                        if (!GetSequence.Any())
                        {
                            await Application.Current.MainPage.DisplayAlert(
                                    "Error",
                                    "No matching item found. This item can be closed from the web only.",
                                    "OK"
                                );


                            await NavigationService.NavigateAsync("PendingSummaryPage");
                        }
                    }

                    if (!IsSyncPending && !GlobalSettings.Instance.Is_Mobile_NotSynced)
                    {
                        MainSpecList = new ObservableCollection<SpecMainModel>();
                        var ImageList = new List<ImageSource>();
                        var GetCriticalPartData = App.Database.Get_CriticalPartData();
                        foreach (var i in GetSequence)
                        {
                            var spec = new SpecMainModel
                            {
                                SpecItemSeq = i.SPEC_CHECK_ITEM_SEQUENCE.ToString(),
                                SpecId = i.PK_ID_SPEC_CHECK_ITEM,
                                StandardItem = i.PK_ID_STANDARD_SPEC,
                                SpecMappingId = i.PK_ID,


                            };
                            MainSpecList.Add(spec);
                        }
                        var SpecIdList = MainSpecList.Select(x => x.SpecId).ToList();
                        var SpecCondList = App.Database.GetSpecInspec_CheckItemsList(SpecIdList);
                        var SpecNameList = App.Database.GetSpecInspecNameList(SpecIdList);
                        var SpecFamilyList = App.Database.GetSpecFamilyNameList(SpecIdList, GlobalSettings.Instance.GlobalVehicleSuffix + GlobalSettings.Instance.GlobalManualCode);

                        foreach (var i in MainSpecList)
                        {
                            i.GALC_FLAG = SpecNameList.Where(x => x.PK_ID == i.SpecId).Select(x => x.GALC_FLAG).FirstOrDefault();
                            i.PART_SCAN_FLAG = SpecNameList.Where(x => x.PK_ID == i.SpecId).Select(x => x.PART_SCAN_FLAG).FirstOrDefault();
                            if (i.GALC_FLAG)
                            {
                                TB_M_CONFIGURATION tB_M_CONFIGURATION = new TB_M_CONFIGURATION();
                                tB_M_CONFIGURATION = App.Database.Get_Configuration(GlobalSettings.Instance.GlobalPlantCode);
                                string GALC_VIN_LABEL = string.Empty;
                                GALC_VIN_LABEL = tB_M_CONFIGURATION.GALC_VIN_LABEL;
                                i.GALC_STD_FIELD = SpecNameList.Where(x => x.PK_ID == i.SpecId).Select(x => x.GALC_STD_FIELD).FirstOrDefault();

                            if (i.GALC_STD_FIELD == StringResource.EngineNumber) i.GALC_STD_FIELD_VALUE = GetCriticalPartData.ENG_NO.Trim();
                            else if (i.GALC_STD_FIELD == StringResource.KeyNumber) i.GALC_STD_FIELD_VALUE = GetCriticalPartData.KEY_NO.Trim();
                            else if (i.GALC_STD_FIELD == StringResource.EnginePrefix) i.GALC_STD_FIELD_VALUE = GetCriticalPartData.ENG_PREFIX.Trim();
                            else if (i.GALC_STD_FIELD == StringResource.VINNumber) i.GALC_STD_FIELD_VALUE = GALC_VIN_LABEL == "VINMS" ? GetCriticalPartData.VINMS.Trim() : GetCriticalPartData.VIN.Trim(); //GetCriticalPartData.VIN;
                            else if (i.GALC_STD_FIELD == StringResource.Vin_EngPref_EngNo) i.GALC_STD_FIELD_VALUE = GALC_VIN_LABEL == "VINMS"? $"{GetCriticalPartData.VINMS} {GetCriticalPartData.ENG_PREFIX.Trim()}{GetCriticalPartData.ENG_NO}" : $"{GetCriticalPartData.VIN}-{GetCriticalPartData.ENG_PREFIX.Trim()}{GetCriticalPartData.ENG_NO}";
                            else if (i.GALC_STD_FIELD == StringResource.Vin_EngCode)
                            {
                                string engPrefix = GetCriticalPartData.ENG_PREFIX?.Trim();
                                string engPrefixPart = !string.IsNullOrEmpty(engPrefix) && engPrefix.Length >= 4
                                    ? engPrefix.Substring(0, 4)
                                    : engPrefix ?? string.Empty;

                                i.GALC_STD_FIELD_VALUE = GALC_VIN_LABEL == "VINMS"
                                    ? $"{GetCriticalPartData.VINMS} {engPrefixPart}"
                                    : $"{GetCriticalPartData.VIN}-{engPrefixPart}";
                            }
                            else if (i.GALC_STD_FIELD == StringResource.EngPref_EngNo) i.GALC_STD_FIELD_VALUE = $"{GetCriticalPartData.ENG_PREFIX.Trim()}{GetCriticalPartData.ENG_NO}";
                            else if (i.GALC_STD_FIELD == StringResource.CNGTankID)
                            {
                                string trimmedId = GetCriticalPartData.CNG_TANKID?.Trim() ?? "";

                                if (trimmedId.Length >= 7)
                                {
                                    i.GALC_STD_FIELD_VALUE = trimmedId.Substring(trimmedId.Length - 7);
                                }
                                else
                                {
                                    // Handle error or assign default
                                    i.GALC_STD_FIELD_VALUE = trimmedId; // or assign a default/fallback
                                }

                            }
                            else if (i.GALC_STD_FIELD == StringResource.VIN_17) i.GALC_STD_FIELD_VALUE = GetCriticalPartData.VIN.Trim(); //GetCriticalPartData.VIN;
                            else if (i.GALC_STD_FIELD == StringResource.Vin17_EngPref_EngNo) i.GALC_STD_FIELD_VALUE = $"{GetCriticalPartData.VIN}-{GetCriticalPartData.ENG_PREFIX.Trim()}{GetCriticalPartData.ENG_NO}";
                        }
                        var SpecItemList = SpecCondList.Where(x => x.PK_ID_SPEC_CHECKITEM == i.SpecId);
                        if (i.PART_SCAN_FLAG)
                        {
                            SpecItemList = SpecCondList.Where(x => x.PK_ID_SPEC_CHECKITEM == i.SpecId && x.PK_ID == i.StandardItem);
                            i.PART_SCAN_STD_FIELD_VALUE = SpecItemList.Select(x => x.STANDARD_CONDITION).FirstOrDefault();
                            i.STD_CONDITION_RANGE = SpecItemList.Select(x => x.STD_CONDITION_RANGE).FirstOrDefault();
                            i.STD_COND_RANGE_1 = SpecItemList.Select(x => x.STD_COND_RANGE_1).FirstOrDefault();
                            i.STD_COND_RANGE_2 = SpecItemList.Select(x => x.STD_COND_RANGE_2).FirstOrDefault();
                            i.CONDITION = SpecItemList.Select(x => x.CONDITION).FirstOrDefault();
                            i.COND_1 = SpecItemList.Select(x => x.COND_1).FirstOrDefault();
                            i.GALC_STD_FIELD = SpecItemList.Select(x => x.SPEC_CONDITION).FirstOrDefault();
                            i.Family_Name = (!string.IsNullOrWhiteSpace(SpecFamilyList?.Where(x => x.PK_ID_SPECITEM == i.SpecId).FirstOrDefault()?.FAMILY_NAME)) ? SpecFamilyList?.Where(x => x.PK_ID_SPECITEM == i.SpecId).FirstOrDefault()?.FAMILY_NAME : "";
                            i.IS_BASE_VALUE = Convert.ToBoolean(SpecFamilyList?.Where(x => x.PK_ID_SPECITEM == i.SpecId).FirstOrDefault()?.BASE_VALUE);
                        }

                            i.SpecName = SpecNameList.Where(x => x.PK_ID == i.SpecId).Select(x => x.SPEC_CHECK_ITEM_NAME).FirstOrDefault();
                            CurrentSpecName = i.SpecName;
                            CurrentSpecNo = i.SpecItemSeq + ") ";
                            i.SpecInspecList = new ObservableCollection<SpecInspectionModel>();
                            SpecInspectionModel NoneSpec = new SpecInspectionModel();

                            foreach (var item in SpecItemList)
                            {
                                ImageSource photoPath = null;
                                var fileService = DependencyService.Get<IAccessFileService>();
                                if (fileService != null)
                                    photoPath = fileService.RetriveFile(item.PHOTO_PATH);
                                var specItem = new SpecInspectionModel
                                {
                                    SpecName = i.SpecName,
                                    SpecImage = photoPath ?? ImageSource.FromFile("Empty_Image.png"),
                                    SpecItemId = item.PK_ID,
                                    SpecCondition = item.SPEC_CONDITION,
                                };
                                if (item.SPEC_CONDITION.ToLower().Equals("out of spec"))
                                {
                                    NoneSpec = specItem;
                                    continue;
                                }

                                i.SpecInspecList.Add(specItem);
                            }
                            if (!string.IsNullOrEmpty(NoneSpec.SpecName))
                            {
                                i.SpecInspecList.Add(NoneSpec);
                            }
                        }
                    }
                }
                if (MainSpecList.Count > 0)
                {
                    GlobalSettings.Instance.GlobalSpecItems = new ObservableCollection<SpecMainModel>(MainSpecList);
                    var itemList = new List<SpecMainModel>();
                    foreach (var spec in MainSpecList)
                    {
                        if ((spec.SelectedItem != spec.StandardItem && spec.SelectedItem != 0) || spec.IS_FAMILY_DEFECT)
                        {
                            itemList.Add(spec);
                        }
                    }
                    var completedSpec = MainSpecList.Where(x => x.SelectedItem != 0).Select(x => x.SpecMappingId).ToList().Count;
                    SpecInspectionList = new ObservableCollection<SpecInspectionModel>(MainSpecList[CurrentSpecId].SpecInspecList);
                    if (MainSpecList[CurrentSpecId].GALC_FLAG || MainSpecList[CurrentSpecId].PART_SCAN_FLAG)
                        CriticalPartInpsection();
                    CurrentSpecNo = MainSpecList[CurrentSpecId].SpecItemSeq + ") ";
                    CurrentSpecName = MainSpecList[CurrentSpecId].SpecName;
                    SpecProgress = MainSpecList[MainSpecList.Count - 1].SelectedItem != 0 ? 100 : (float)completedSpec / MainSpecList.Count;
                    SpecListCount = MainSpecList.Count > 1 ? MainSpecList.Count - 1 : 1;
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Spec Item: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }

        }
        public void SpecDraggedAction()
        {

            if ( GlobalSettings.Instance.FunctionalAccess != "InLine Repair" && GlobalSettings.Instance.FunctionalAccess != "Inline Repair+Henkaten" && !GlobalSettings.Instance.IsDefectSummary)
            {
                if (PK_ID_SPEC_CHECK_ITEM == 0 && PK_ID_INSPECTION_CHECK_ITEM == 0)
                {


                    try
                    {

                        CurrentSpecId = SpecSlider;
                        SpecInspectionList = new ObservableCollection<SpecInspectionModel>(MainSpecList[CurrentSpecId].SpecInspecList);
                        CriticalPartInpsection();
                        DefDescription = MainSpecList[CurrentSpecId].DefectDescrip;
                        DefDescVisible = MainSpecList[CurrentSpecId].DefectDescripVisibility;
                        //EnteredValue = MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE;
                        CurrentSpecNo = MainSpecList[CurrentSpecId].SpecItemSeq + ") ";
                        CurrentSpecName = MainSpecList[CurrentSpecId].SpecName;
                        if (CurrentSpecId == 0)
                        {
                            SliderColor = "#FFFFFF";
                            IsPreviousIconVisible = false;
                        }
                        else
                        {

                            SliderColor = MainSpecList[CurrentSpecId - 1].SliderColor;
                            IsPreviousIconVisible = true;

                        }
                    }


                    catch (Exception ex)
                    {
                        App.WriteLog.Log("Spec Item: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                    }
                }
            }
        }
        /// <summary>
        /// Inspection pending
        /// </summary>
        public void PendingItemTappedAction(AreaInspectionModel pendingItem)
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                if (pendingItem.ItemBgColor == Color.White)
                    pendingItem.ItemBgColor = Color.FromHex(StringResource.PendingHighlight);
                else if (pendingItem.ItemBgColor == Color.FromHex(StringResource.DefectHighlight))
                {
                    App.Database.Delete_Area_WholeAreaDefect(pendingItem.AreaId);
                    pendingItem.IsWholeDefect = false;
                    pendingItem.ItemBgColor = Color.FromHex(StringResource.PendingHighlight);
                }
                else if (pendingItem.ItemBgColor == Color.FromHex(StringResource.PendingHighlight))
                    pendingItem.ItemBgColor = Color.White;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Pending: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }
        /// <summary>
        /// On click of select All in Inspection Pending
        /// </summary>
        public void SelectAllPendingAction()
        {
            try
            {
                PendingInspectionList.ToList().ForEach(x => { if (x.ItemBgColor == Color.White) x.ItemBgColor = Color.FromHex(StringResource.PendingHighlight); else if (x.ItemBgColor == Color.FromHex(StringResource.DefectHighlight)) { App.Database.Delete_Area_WholeAreaDefect(x.AreaId); x.IsWholeDefect = false; x.ItemBgColor = Color.FromHex(StringResource.PendingHighlight); } });
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Pending: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        /// <summary>
        /// On click of Cancel in Inspection Pending
        /// </summary>
        public void PendingCancelAction()
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                UpdatePending();
                IsInspectionPage = true;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Pending: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }
        /// <summary>
        /// On click of Submit In Inspection Pending, save pending items to local db
        /// </summary>
        public async void PendingCompleteAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    var pending = PendingInspectionList.ToList().Where(x => x.ItemBgColor == Color.FromHex(StringResource.PendingHighlight)).ToList();
                    if (pending.Count != 0)
                    {
                        var page = new PendingReasonPopupPage((x, y) => SavePendingItems(x, y));
                        await PopupNavigation.Instance.PushAsync(page);
                    }
                    else
                    {
                        App.Database.DeleteAll_AreaPending();
                        UpdatePending();
                        IsInspectionPage = true;
                    }
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Pending: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }
        /// <summary>
        /// To save pending items in local db
        /// </summary>
        /// <param name="proceed"></param>
        /// <param name="reason"></param>
        public void SavePendingItems(bool proceed, int reason)
        {
            try
            {
                if (proceed)
                {
                    var pending = PendingInspectionList.ToList().Where(x => x.ItemBgColor == Color.FromHex(StringResource.PendingHighlight)).ToList();
                    var NotPending = PendingInspectionList.ToList().Where(x => x.ItemBgColor == Color.White).Select(x => x.AreaId).ToList();
                    var areaPending = App.Database.GetAll_AreaPending().Select(x => x.PK_ID_AREA);
                    NotPending.ForEach(x => { if (areaPending.Contains(x)) App.Database.Delete_AreaPending_BasedOnAreaId(x); });
                    pending.ForEach(x => App.Database.Save_AreaPending(x.AreaId, reason));

                    UpdatePending();
                    IsInspectionPage = true;
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Pending: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        /// <summary>
        /// To update Pending items in UI
        /// </summary>
        public void UpdatePending()
        {
            var areaPending = App.Database.GetAll_AreaPending();
            if (areaPending.Count > 0)
            {
                foreach (var i in areaPending)
                {
                    AreaInspectionList.ToList().ForEach(x => { if (x.AreaId == i.PK_ID_AREA) x.ItemBgColor = Color.FromHex(StringResource.PendingHighlight); });
                }
            }
            else
            {
                AreaInspectionList.ToList().ForEach(x => { if (x.ItemBgColor != Color.FromHex(StringResource.DefectHighlight)) x.ItemBgColor = Color.White; });
            }
        }



        /// <summary>
        /// To open Pending screen
        /// </summary>
        public void PendingTappedAction()
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                var areaPending = App.Database.GetAll_AreaPending();
                foreach (var i in areaPending)
                {
                    PendingInspectionList.ToList().ForEach(x => { if (x.AreaId == i.PK_ID_AREA) x.ItemBgColor = Color.FromHex(StringResource.PendingHighlight); });
                }
                IsInspectionPage = false;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Pending: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }



        /// <summary>
        /// Spec Inspection
        /// </summary>
        /// <param name="selectedItem"></param>
        public void SpecItemTappedAction(SpecInspectionModel selectedItem)
        {
            try
            {
                 if (CanExecute)
                {
                    CanExecute = false;
                    if (MainSpecList.Count > 0)
                    {
                        if (MainSpecList[CurrentSpecId].PART_SCAN_FLAG || MainSpecList[CurrentSpecId].GALC_FLAG)
                        {
                            MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE = EntryFieldValue;

                            if (MainSpecList[CurrentSpecId].GALC_FLAG)
                            {
                                // VIN_Inspection();
                                if (EntryFieldValue == MainSpecList[CurrentSpecId].GALC_STD_FIELD_VALUE)
                                {
                                    MainSpecList[CurrentSpecId].DefectDescrip = "";
                                    MainSpecList[CurrentSpecId].DefectDescripVisibility = false;
                                    DefDescription = MainSpecList[CurrentSpecId].DefectDescrip;
                                    FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.SpecHighlight.ToString();
                                    MainSpecList[CurrentSpecId].SelectedItem = MainSpecList[CurrentSpecId].StandardItem;
                                    if (DeclarationType == 2)
                                    {

                                        IsSubmitEnabled = true;
                                        if (IsSubmitVisible)
                                        {
                                            SubmitStyle = Application.Current.Resources.TryGetValue("BlueButton", out var style)
                                                                ? (Style)style
                                                                : null;
                                        }
                                    }
                                }
                                else
                                {
                                    MainSpecList[CurrentSpecId].DefectDescrip = MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE;
                                    DefDescription = MainSpecList[CurrentSpecId].DefectDescrip;
                                    MainSpecList[CurrentSpecId].DefectDescripVisibility = true;
                                    FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.DefectHighlight.ToString();
                                    MainSpecList[CurrentSpecId].SelectedItem = -1;
                                    if (DeclarationType == 2)
                                    {


                                        IsSubmitEnabled = false;
                                        if (IsSubmitVisible)
                                        {
                                            SubmitStyle = Application.Current.Resources.TryGetValue("GrayButton", out var style)
                                                ? (Style)style
                                                : null;
                                        }
                                    }

                                }
                            }
                            else if (MainSpecList[CurrentSpecId].PART_SCAN_FLAG)
                            {
                                bool IsValidItem = false;
                                string PartScanStdValue = string.Empty;
                                string ScannedPartValue = string.Empty;
                                string PartScanStdValue_1 = string.Empty;
                                string ScannedPartValue_1 = string.Empty;
                                string PartScanStdValue_2 = string.Empty;
                                string ScannedPartValue_2 = string.Empty;
                                if (MainSpecList[CurrentSpecId].STD_CONDITION_RANGE != null)
                                {
                                    var partScan = MainSpecList[CurrentSpecId].STD_CONDITION_RANGE.Split('-');
                                    PartScanStdValue = MainSpecList[CurrentSpecId].PART_SCAN_STD_FIELD_VALUE.Substring(Convert.ToInt32(partScan[0]) - 1, Convert.ToInt32(partScan[1]) - (Convert.ToInt32(partScan[0]) - 1));
                                    if (EntryFieldValue.Length > Convert.ToInt32(partScan[1]) - 1)
                                        ScannedPartValue = EntryFieldValue.Substring(Convert.ToInt32(partScan[0]) - 1, Convert.ToInt32(partScan[1]) - (Convert.ToInt32(partScan[0]) - 1));


                                    if (!string.IsNullOrWhiteSpace(MainSpecList[CurrentSpecId].CONDITION) || !string.IsNullOrWhiteSpace(MainSpecList[CurrentSpecId].COND_1))
                                    {
                                        if (!string.IsNullOrWhiteSpace(MainSpecList[CurrentSpecId].STD_COND_RANGE_1))
                                        {
                                            var partScan_1 = MainSpecList[CurrentSpecId].STD_COND_RANGE_1.Split('-');
                                            PartScanStdValue_1 = MainSpecList[CurrentSpecId].PART_SCAN_STD_FIELD_VALUE.Substring(Convert.ToInt32(partScan_1[0]) - 1, Convert.ToInt32(partScan_1[1]) - (Convert.ToInt32(partScan_1[0]) - 1));
                                            if (EntryFieldValue.Length > Convert.ToInt32(partScan_1[1]) - 1)
                                                ScannedPartValue_1 = EntryFieldValue.Substring(Convert.ToInt32(partScan_1[0]) - 1, Convert.ToInt32(partScan_1[1]) - (Convert.ToInt32(partScan_1[0]) - 1));

                                        }

                                        if (!string.IsNullOrWhiteSpace(MainSpecList[CurrentSpecId].STD_COND_RANGE_2))
                                        {
                                            var partScan_2 = MainSpecList[CurrentSpecId].STD_COND_RANGE_2.Split('-');
                                            PartScanStdValue_2 = MainSpecList[CurrentSpecId].PART_SCAN_STD_FIELD_VALUE.Substring(Convert.ToInt32(partScan_2[0]) - 1, Convert.ToInt32(partScan_2[1]) - (Convert.ToInt32(partScan_2[0]) - 1));
                                            if (EntryFieldValue.Length > Convert.ToInt32(partScan_2[1]) - 1)
                                                ScannedPartValue_2 = EntryFieldValue.Substring(Convert.ToInt32(partScan_2[0]) - 1, Convert.ToInt32(partScan_2[1]) - (Convert.ToInt32(partScan_2[0]) - 1));

                                        }
                                        #region AND
                                        if (MainSpecList[CurrentSpecId].CONDITION.ToUpper() == "AND")
                                        {
                                            if (string.IsNullOrWhiteSpace(MainSpecList[CurrentSpecId].COND_1))
                                            {
                                                // If COND_1 is empty, compare only two sets of values
                                                if (ScannedPartValue.Equals(PartScanStdValue) && ScannedPartValue_1.Equals(PartScanStdValue_1))
                                                {
                                                    IsValidItem = true;
                                                }
                                            }
                                            else
                                            {
                                                // If COND_1 is not empty, compare all three sets of values
                                                if (ScannedPartValue.Equals(PartScanStdValue) && ScannedPartValue_1.Equals(PartScanStdValue_1) && ScannedPartValue_2.Equals(PartScanStdValue_2))
                                                {
                                                    IsValidItem = true;
                                                }
                                            }
                                        }
                                        #endregion

                                        #region OR
                                        else if (MainSpecList[CurrentSpecId].CONDITION.ToUpper() == "OR")
                                        {
                                            #region With Family
                                            if (!string.IsNullOrWhiteSpace(MainSpecList[CurrentSpecId].Family_Name))
                                            {
                                                MainSpecList[CurrentSpecId].IS_FAMILY_DEFECT = true;
                                                if (string.IsNullOrWhiteSpace(MainSpecList[CurrentSpecId].COND_1))
                                                {
                                                    // If COND_1 is empty, compare only two sets of values
                                                    if (PartScanStdValue.Equals(EntryFieldValue) || PartScanStdValue_1.Equals(EntryFieldValue))
                                                    {
                                                        IsValidItem = true;
                                                        MainSpecList[CurrentSpecId].STD_BASE_VALUE = MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE;
                                                        MainSpecList[CurrentSpecId].IS_STD_COND_MISMATCH = false;


                                                    }
                                                }
                                                else
                                                {
                                                    // If COND_1 is not empty, compare all three sets of values
                                                    if (PartScanStdValue.Equals(EntryFieldValue) || PartScanStdValue_1.Equals(EntryFieldValue) || PartScanStdValue_2.Equals(EntryFieldValue))
                                                    {
                                                        IsValidItem = true;
                                                        MainSpecList[CurrentSpecId].STD_BASE_VALUE = MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE;
                                                        MainSpecList[CurrentSpecId].IS_STD_COND_MISMATCH = false;
                                                    }
                                                }

                                                if (!IsValidItem)
                                                {
                                                    MainSpecList[CurrentSpecId].IS_STD_COND_MISMATCH = true;
                                                }

                                            }
                                            #endregion
                                            #region Without Family Normal Part Scan with OR Condition
                                            else
                                            {
                                                if (string.IsNullOrWhiteSpace(MainSpecList[CurrentSpecId].COND_1))
                                                {
                                                    // If COND_1 is empty, compare only two sets of values
                                                    if (PartScanStdValue.Equals(EntryFieldValue) || PartScanStdValue_1.Equals(EntryFieldValue))
                                                    {
                                                        IsValidItem = true;

                                                    }
                                                }
                                                else
                                                {
                                                    // If COND_1 is not empty, compare all three sets of values
                                                    if (PartScanStdValue.Equals(EntryFieldValue) || PartScanStdValue_1.Equals(EntryFieldValue) || PartScanStdValue_2.Equals(EntryFieldValue))
                                                    {
                                                        IsValidItem = true;

                                                    }
                                                }

                                            }
                                            #endregion



                                        }
                                        #endregion



                                    }
                                    else
                                    {
                                        //If CONDITION AND COND_1 is null or empty, compare the substring with STD_CONDITION_RANGE  values
                                        if (ScannedPartValue.Equals(PartScanStdValue))
                                        {
                                            IsValidItem = true;
                                            MainSpecList[CurrentSpecId].STD_BASE_VALUE = PartScanStdValue;

                                        }



                                    }
                                }

                                else

                                {

                                    //In case of no std condition check the exact scanned part value and std value
                                    PartScanStdValue = MainSpecList[CurrentSpecId].PART_SCAN_STD_FIELD_VALUE;
                                    ScannedPartValue = EntryFieldValue;
                                    if (ScannedPartValue.Equals(PartScanStdValue))
                                    {
                                        //In case if both QR matches and it has family name, set IS_FAMILY_DEFECT as true and it should be added as a defect
                                        if (!string.IsNullOrWhiteSpace(MainSpecList[CurrentSpecId].Family_Name))
                                        {
                                            MainSpecList[CurrentSpecId].STD_BASE_VALUE = PartScanStdValue;
                                            MainSpecList[CurrentSpecId].IS_FAMILY_DEFECT = true;
                                            IsValidItem = false;

                                        }
                                        else
                                        {
                                            IsValidItem = true;

                                        }

                                    }

                                }

                                if (IsValidItem)
                                {
                                    if (MainSpecList[CurrentSpecId].IS_FAMILY_DEFECT)
                                    {
                                        MainSpecList[CurrentSpecId].DefectDescrip = MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE;
                                        MainSpecList[CurrentSpecId].SelectedItem = -1;

                                    }
                                    else
                                    {
                                        MainSpecList[CurrentSpecId].DefectDescrip = "";
                                        DefDescription = MainSpecList[CurrentSpecId].DefectDescrip;
                                        MainSpecList[CurrentSpecId].SelectedItem = MainSpecList[CurrentSpecId].StandardItem;

                                    }
                                    MainSpecList[CurrentSpecId].DefectDescripVisibility = false;
                                    FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.SpecHighlight.ToString();
                                    if (DeclarationType == 2)
                                    {

                                        IsSubmitEnabled = true;
                                        if (IsSubmitVisible)
                                        {
                                            SubmitStyle = Application.Current.Resources.TryGetValue("BlueButton", out var style)
                                                                                                        ? (Style)style
                                                                                                        : null;
                                        }
                                        return;
                                    }

                                }
                                else
                                {
                                    MainSpecList[CurrentSpecId].DefectDescrip = MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE;
                                    DefDescription = MainSpecList[CurrentSpecId].DefectDescrip;
                                    MainSpecList[CurrentSpecId].DefectDescripVisibility = true;
                                    FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.DefectHighlight.ToString();
                                    MainSpecList[CurrentSpecId].SelectedItem = -1;
                                    if (DeclarationType == 2)
                                    {

                                        IsSubmitEnabled = false;
                                        if (IsSubmitVisible)
                                        {
                                            SubmitStyle = Application.Current.Resources.TryGetValue("GrayButton", out var style)
                                                ? (Style)style
                                                : null;
                                        }
                                        return;

                                    }

                                }
                            }


                            EntryFieldValue = string.Empty;
                        }
                        else
                        {
                            IsCollectionEnabled = false;
                            selectedItem.ItemBackGroundColor = Color.FromHex(StringResource.SpecHighlight);

                            SpecInspectionList.Clear();
                            MainSpecList[CurrentSpecId].SpecInspecList.ToList().ForEach(x =>
                            {
                                if (x.SpecItemId == selectedItem.SpecItemId)
                                {
                                    if (MainSpecList[CurrentSpecId].StandardItem == selectedItem.SpecItemId)
                                    {
                                        x.ItemBackGroundColor = Color.FromHex(StringResource.SpecHighlight);
                                        MainSpecList[CurrentSpecId].SliderColor = StringResource.SpecHighlight.ToString();
                                        IsSubmitEnabled = true;
                                        if (IsSubmitVisible)
                                        {
                                            SubmitStyle = Application.Current.Resources.TryGetValue("BlueButton", out var style)
                                                                                                        ? (Style)style
                                                                                                        : null;
                                        }
                                    }
                                    else
                                    {
                                        x.ItemBackGroundColor = Color.FromHex(StringResource.DefectHighlight);
                                        MainSpecList[CurrentSpecId].SliderColor = StringResource.DefectHighlight.ToString();
                                        IsSubmitEnabled = false;
                                        if (IsSubmitVisible)
                                        {
                                            SubmitStyle = Application.Current.Resources.TryGetValue("GrayButton", out var style)
                                                ? (Style)style
                                                : null;
                                        }
                                    }
                                }
                                else { x.ItemBackGroundColor = Color.White; }
                            });
                            MainSpecList[CurrentSpecId].SelectedItem = selectedItem.SpecItemId;
                        }

                        EnteredValue = string.Empty;

                        SpecNextAction();
                    }

                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Spec Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                IsCollectionEnabled = true;     
            }
        }

        private void VIN_Inspection()
        {
            isENGPref_ok = true;
            isENG_ok = true;
            isVIN_ok = true;
            if (EntryFieldValue.Length == MainSpecList[CurrentSpecId].GALC_STD_FIELD_VALUE.Length)
            {
                if (MainSpecList[CurrentSpecId].GALC_STD_FIELD == StringResource.EngineNumber || MainSpecList[CurrentSpecId].GALC_STD_FIELD == StringResource.VINNumber || MainSpecList[CurrentSpecId].GALC_STD_FIELD == StringResource.KeyNumber || MainSpecList[CurrentSpecId].GALC_STD_FIELD == StringResource.CNGTankID)
                {
                    if (EntryFieldValue == MainSpecList[CurrentSpecId].GALC_STD_FIELD_VALUE)
                    {
                        MainSpecList[CurrentSpecId].DefectDescripVisibility = false;
                        MainSpecList[CurrentSpecId].DefectDescrip = "";
                        FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.SpecHighlight.ToString();
                        MainSpecList[CurrentSpecId].SelectedItem = MainSpecList[CurrentSpecId].StandardItem;
                    }
                    else
                    {
                        MainSpecList[CurrentSpecId].DefectDescripVisibility = true;
                        MainSpecList[CurrentSpecId].DefectDescrip = MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE;
                        FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.DefectHighlight.ToString();
                        MainSpecList[CurrentSpecId].SelectedItem = -1;
                    }
                }
                else if (MainSpecList[CurrentSpecId].GALC_STD_FIELD == StringResource.Vin_EngPref_EngNo) //To be changed with StringResource.Vin_EngPref_EngNo
                {
                    var entered = EntryFieldValue.Split('-').ToList();
                    var std_value = MainSpecList[CurrentSpecId].GALC_STD_FIELD_VALUE.Split('-');
                    var descrip = string.Empty;
                    if ((entered.Count < 1) || (entered[0] != std_value[0] && entered[1].Substring(0, 5) != std_value[1].Substring(0, 5) && entered[1].Substring(5) != std_value[1].Substring(5)))
                    {
                        isVIN_ok = isENG_ok = isENGPref_ok = false;
                        descrip = "VIN_Frame_Eng No: " + EntryFieldValue;
                    }
                    else if (entered[0] != std_value[0])
                    {
                        isVIN_ok = false;
                        descrip = "VIN No: " + entered[0];
                    }
                    else if (entered[1].Substring(0, 5) != std_value[1].Substring(0, 5))
                    {
                        isENGPref_ok = false;
                        descrip = "Frame No: " + entered[1].Substring(0, 5);
                    }
                    else if (entered[1].Substring(5) != std_value[1].Substring(5))
                    {
                        isENG_ok = false;
                        descrip = "Eng No: " + entered[1].Substring(5);
                    }
                    if (!isVIN_ok || !isENGPref_ok || !isENG_ok)
                    {
                        MainSpecList[CurrentSpecId].DefectDescripVisibility = true;
                        MainSpecList[CurrentSpecId].DefectDescrip = MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE;
                        FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.DefectHighlight.ToString();
                        MainSpecList[CurrentSpecId].SelectedItem = -1;
                    }
                    else
                    {
                        MainSpecList[CurrentSpecId].DefectDescripVisibility = false;
                        MainSpecList[CurrentSpecId].DefectDescrip = "";
                        FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.SpecHighlight.ToString();
                        MainSpecList[CurrentSpecId].SelectedItem = MainSpecList[CurrentSpecId].StandardItem;
                    }
                }
                else if (MainSpecList[CurrentSpecId].GALC_STD_FIELD == StringResource.EngPref_EngNo)
                {
                    var entered = EntryFieldValue;//.Split('-');
                    var std_value = MainSpecList[CurrentSpecId].GALC_STD_FIELD_VALUE;//.Split('-');
                    var descrip = string.Empty;
                    if (entered.Substring(0, 5) != std_value.Substring(0, 5) && entered.Substring(5) != std_value.Substring(5))
                    {
                        isENG_ok = isENGPref_ok = false;
                        descrip = "Eng_Prefix No: " + std_value.Substring(0, 5) + "\nEng No: " + std_value.Substring(5);
                    }
                    else if (entered.Substring(0, 5) != std_value.Substring(0, 5))
                    {
                        isENGPref_ok = false;
                        descrip = "Eng_Prefix No: " + std_value.Substring(0, 5);
                    }
                    else if (entered.Substring(5) != std_value.Substring(5))
                    {
                        isENG_ok = false;
                        descrip = "Eng No: " + std_value.Substring(5);
                    }
                    if (!isENGPref_ok || !isENG_ok)
                    {
                        MainSpecList[CurrentSpecId].DefectDescripVisibility = true;
                        MainSpecList[CurrentSpecId].DefectDescrip = MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE;
                        FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.DefectHighlight.ToString();
                        MainSpecList[CurrentSpecId].SelectedItem = -1;
                    }
                    else
                    {
                        MainSpecList[CurrentSpecId].DefectDescripVisibility = false;
                        MainSpecList[CurrentSpecId].DefectDescrip = "";
                        FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.SpecHighlight.ToString();
                        MainSpecList[CurrentSpecId].SelectedItem = MainSpecList[CurrentSpecId].StandardItem;
                    }
                }
            }
            else
            {
                MainSpecList[CurrentSpecId].DefectDescripVisibility = true;
                MainSpecList[CurrentSpecId].DefectDescrip = MainSpecList[CurrentSpecId].ENTERED_FIELD_VALUE;
                FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor = StringResource.DefectHighlight.ToString();
                MainSpecList[CurrentSpecId].SelectedItem = -1;
            }


        }

        /// <summary>
        /// Spec Inspection completion
        /// </summary>
        public async void SpecExitAction()
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                GlobalSettings.Instance.IsSpecInspecCompleted = true;
                if ((pendingSelected != null && pendingSelected.PK_ID_SPEC_CHECK_ITEM != 0) || (PK_ID_SPEC_CHECK_ITEM != 0) || (DECLARATION_TYPE == 6 && pendingSelected.PK_ID_SPEC_CHECK_ITEM == 0))
                {
                    await InspectionCompleteAction();
                    return;
                }
                if (AreaInspectionList.Count > 0 && !GlobalSettings.Instance.IsAreaInspecCompleted)
                {
                    if (SpecInspecCompleteButton == "Exit")
                    {
                        var page = new PendingReasonPopupPage((x, y) => { if (x) { MainSpecList.ForEach(z => z.SpecReason = y); ; AreaVisibility = true; } });
                        await PopupNavigation.Instance.PushAsync(page);
                    }
                    else
                    {
                        AreaVisibility = true;
                    }

                }
                else if (SpecInspecCompleteButton == "Exit")
                {
                    var page = new PendingReasonPopupPage((x, y) => SpecPendingReason(x, y));
                    await PopupNavigation.Instance.PushAsync(page);

                }
                else await InspectionCompleteAction();
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Spec Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }
        public async void SpecPendingReason(bool proceed, int reasonId)
        {
            if (proceed)
            {
                MainSpecList.ForEach(x => x.SpecReason = reasonId);
                await InspectionCompleteAction();
            }
        }


        /// <summary>
        /// To navigate to previous spec item
        /// </summary>
        public void SpecPreviousAction()
        {
            try
            {
                IsSpecInspecCompleted = false;
                if (CurrentSpecId != 0)
                {
                    CurrentSpecId -= 1;
                    SpecInspectionList = new ObservableCollection<SpecInspectionModel>(MainSpecList[CurrentSpecId].SpecInspecList);
                    CriticalPartInpsection();
                    DefDescription = MainSpecList[CurrentSpecId].DefectDescrip;
                    DefDescVisible = MainSpecList[CurrentSpecId].DefectDescripVisibility;
                    CurrentSpecNo = MainSpecList[CurrentSpecId].SpecItemSeq + ") ";
                    CurrentSpecName = MainSpecList[CurrentSpecId].SpecName;
                    if (CurrentSpecId == 0)
                    {
                        SliderColor = "#FFFFFF";
                        IsPreviousIconVisible = false;
                    }
                    else
                    {
                        SliderColor = MainSpecList.Count > 1 ? (CurrentSpecId == 0 ? "#FFFFFF" : MainSpecList[CurrentSpecId - 1].SliderColor) : MainSpecList[CurrentSpecId].SliderColor;
                        IsPreviousIconVisible=true;
                    }
                }
                if (CurrentSpecId == 0)
                {
                    IsPreviousEnabled = false;
                }
                GlobalSettings.Instance.sliderNotDragged = true;
                SpecSlider = CurrentSpecId;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Spec Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        public void SpecNextAction()
        {
            try
            {
                var completedSpecList = MainSpecList.Where(x => x.SelectedItem != 0).ToList();
                var completedSpec = completedSpecList.Select(x => x.SpecMappingId).ToList().Count;
                if (completedSpecList.Count > 0)
                {
                    IsSpecDefect = completedSpecList.Where(x => (x.SelectedItem != x.StandardItem && x.IS_FAMILY_DEFECT == false) || (x.IS_FAMILY_DEFECT == true && x.IS_STD_COND_MISMATCH == true) || (x.IS_FAMILY_DEFECT == false && x.PART_SCAN_FLAG == true && !string.IsNullOrWhiteSpace(x.DefectDescrip))).ToList().Count > 0;
                }
                if (CurrentSpecId < MainSpecList.Count - 1)
                {
                    SpecProgress = (SpecProgress < (completedSpec + 0f) / MainSpecList.Count) ? (completedSpec + 0f) / MainSpecList.Count : SpecProgress;
                    IsPreviousEnabled = true;
                    CurrentSpecId += 1;
                    SpecInspectionList = new ObservableCollection<SpecInspectionModel>(MainSpecList[CurrentSpecId].SpecInspecList);

                }
                else if (CurrentSpecId == MainSpecList.Count - 1)
                {
                    SpecProgress = (SpecProgress < (completedSpec + 0f) / MainSpecList.Count) ? (completedSpec + 0f) / MainSpecList.Count : SpecProgress;

                    SpecInspectionList = new ObservableCollection<SpecInspectionModel>(MainSpecList[CurrentSpecId].SpecInspecList);
                    IsSpecInspecCompleted = true;
                }
                CriticalPartInpsection();
                DefDescription = MainSpecList[CurrentSpecId].DefectDescrip;
                DefDescVisible = MainSpecList[CurrentSpecId].DefectDescripVisibility;
                CurrentSpecNo = MainSpecList[CurrentSpecId].SpecItemSeq + ") ";
                CurrentSpecName = MainSpecList[CurrentSpecId].SpecName;
                if (CurrentSpecId == 0)
                {
                    SliderColor = "#FFFFFF";
                    IsPreviousIconVisible = false;
                }
                else
                {
                    SliderColor = MainSpecList.Count > 1 ? (CurrentSpecId == 0 ? "#FFFFFF" : MainSpecList[CurrentSpecId - 1].SliderColor) : MainSpecList[CurrentSpecId].SliderColor;
                    IsPreviousIconVisible = true;

                }

                //SliderColor = MainSpecList.Count > 1 ? ((MainSpecList[CurrentSpecId].SliderColor == "#A9A9A9" && MainSpecList[CurrentSpecId - 1].SliderColor != "#A9A9A9") ? MainSpecList[CurrentSpecId - 1].SliderColor : MainSpecList[CurrentSpecId].SliderColor) : MainSpecList[CurrentSpecId].SliderColor;
                GlobalSettings.Instance.sliderNotDragged = true;
                SpecSlider = CurrentSpecId;

                //if (SpecProgress == 1 || MainSpecList.Where(x => (x.SelectedItem == 0&&x.IS_SPEC_DEFECT)).ToList().Count + completedSpecList.Count == MainSpecList.Count)
                if (SpecProgress == 1)
                {
                    SpecInspecCompleteButton = StringResource.CompleteInspection;
                }
                IsPreviousEnabled = false;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Spec Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        
        public async Task InspectionCompleteAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();


                    // Fetch critical check items from the database

                    GlobalSettings.Instance.GlobalSpecList = new ObservableCollection<SpecMainModel>(MainSpecList);

                    // Spec saves
                    var defectList = new List<SpecMainModel>();
                    foreach (var spec in MainSpecList)
                    {
                        if ((spec.SelectedItem != spec.StandardItem && spec.SelectedItem != 0) || spec.IS_FAMILY_DEFECT)
                        {
                            defectList.Add(spec);
                        }
                    }

                    // Completed spec list
                    var completedSpec = MainSpecList.Where(x => x.SelectedItem != 0).Select(x => x.SpecMappingId).ToList();
                    var specPendingList = App.Database.GetAll_SpecPending().Select(x => x.PK_ID_SPEC_CHECK_ITEM_MAP).ToList();
                    var specDefectList = App.Database.GetAll_SpecDefects().Select(x => x.PK_ID_SPEC_CHECK_ITEM_MAP).ToList();

                    completedSpec.ForEach(x =>
                    {
                        if (specPendingList.Contains(x)) App.Database.DeleteSpecPending_BasedOnMappingId(x);
                        if (specDefectList.Contains(x)) App.Database.DeleteSpecDefect_BasedOnMappingId(x);
                    });

                    var specPending = MainSpecList.Where(x => x.SelectedItem == 0).ToList();
                    specPending.ForEach(x => App.Database.SaveAll_SpecPending(x.SpecMappingId, x.SpecReason));

                    foreach (var spec in defectList)
                    {
                        if (spec.GALC_FLAG || spec.PART_SCAN_FLAG)
                        {
                            if (spec.PART_SCAN_FLAG && spec.IS_FAMILY_DEFECT)
                            {
                                App.Database.SaveSpecDefects(
                                    spec.SpecMappingId,
                                    spec.StandardItem,
                                    spec.DefectDescrip,
                                    10,
                                    spec.Family_Name,
                                    spec.IS_BASE_VALUE,
                                    spec.STD_BASE_VALUE,
                                    spec.IS_STD_COND_MISMATCH
                                );
                            }
                            else
                            {
                                App.Database.SaveSpecDefects(spec.SpecMappingId, spec.StandardItem, spec.DefectDescrip);
                            }
                        }
                        else
                        {
                            App.Database.SaveSpecDefects(spec.SpecMappingId, spec.SelectedItem, "");
                        }
                    }
                    App.Database.DeleteCheckitem();
                    var criticalCheckItems = App.Database.GetCriticalCheckItems();

                    if ((criticalCheckItems == null || criticalCheckItems.Count <= 0) && ( (!GlobalSettings.Instance.IsPendingInspectionMain)||(GlobalSettings.Instance.IsPendingInspectionMain &&
                        pendingSelected?.DECLARATION_TYPE != 8 && pendingSelected?.DECLARATION_TYPE != 6 && pendingSelected?.DECLARATION_TYPE != 11) ))
                    {

                        // Call the API since the list is empty
                        var henkatenCheckitemIP = new GetHenkatenCheckitemIP
                        {
                            userId = GlobalSettings.Instance.GlobalUserID,
                            processCode = GlobalSettings.Instance.GlobalProcessCode,
                            deviceId = GlobalSettings.Instance.Device_ID,
                            source = "mobile",
                            processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID),
                            isSubAssy = GlobalSettings.Instance.IsSubAssyLine,
                            vehicleVIN = GlobalSettings.Instance.IsSubAssyLine
                                ? GlobalSettings.Instance.GlobalSubAssyPart
                                : GlobalSettings.Instance.GlobalVehicleVIN
                        };

                        var response = await _vDEMServices.GetHenkatenCheckitem(henkatenCheckitemIP);
                        if (response != null && response.tB_M_CRITICAL_CHECKITEMS.Count > 0)
                        {
                            if (response.returnValue >= 0)
                            {
                                App.Database.DeleteCheckitem();
                                var checkitemList = new ObservableCollection<CriticalCheckitemModel>();

                                foreach (var defect in response.tB_M_CRITICAL_CHECKITEMS)
                                {
                                    App.Database.SaveCheckitem(defect);
                                    checkitemList.Add(new CriticalCheckitemModel
                                    {
                                        PK_ID_HENKATEN = defect.PK_ID_HENKATEN,
                                        HENKATEN_NAME = defect.HENKATEN_NAME,
                                        PK_ID_CHECKITEM = defect.PK_ID_CHECKITEM,
                                        CHECKITEM_NAME = defect.CHECKITEM_NAME,
                                        PK_ID_ABNORMAL_CONDITION = defect.PK_ID_ABNORMAL_CONDITION,
                                        ABNORMAL_CONDITION = defect.ABNORMAL_CONDITION,
                                        PK_ID_PROBLEM_SOURCE = defect.PK_ID_PROBLEM_SOURCE,
                                        PK_ID_PROCESS = defect.PK_ID_PROCESS,
                                        PROCESS_NAME = defect.PROCESS_NAME,
                                        PK_ID_CHEKITEM_GR_ABR_CON = defect.PK_ID_CHEKITEM_GR_ABR_CON,
                                        PK_ID_AREA = defect.PK_ID_AREA,
                                        PK_ID_DEFECT_PRIORITY = defect.PK_ID_DEFECT_PRIORITY

                                    });
                                }

                                var pendingAreaId = pendingSelected?.PK_ID_VEHICLE_AREA ?? 0;

                                bool isSameArea = checkitemList.Any(x => x.PK_ID_AREA == pendingAreaId);

                                if (GlobalSettings.Instance.IsPendingInspectionMain && !isSameArea)
                                {
                                    await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                                    return;
                                }

                                var np = new NavigationParameters
                                                {
                                                    { "CheckitemList", checkitemList }
                                                };
                                await NavigationService.NavigateAsync("HenkatenCheckItemPage", np);




                            }
                        }
                        else
                        {
                            // Navigate to VehicleInspectionCheckPage if the response is null
                            await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                        }
                    }
                    else
                    {
                        await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                    }
                    
                }
            }
            catch (Exception ex)
            {
                await _pageDialogService.DisplayAlertAsync(StringResource.SomethingWentWrong, ex.Message, StringResource.OkText);
                App.WriteLog.Log("Area Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }

        public async Task HomeCommandAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    var page = new AbortActionPopup((x) => ConfirmAbort(x));
                    if (!PopupNavigation.Instance.PopupStack.Any())
                    {
                        await PopupNavigation.Instance.PushAsync(page);
                    }

                    
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }

        private async Task ConfirmAbort(bool proceed)
        {
            if (proceed)
            {
                //Deleting all defects while aborting Inspection
                GlobalSettings.Instance.IsSyncPendingConfirmed = false;
                App.Database.ClearAllDefects();
                App.Database.ClearPendingDefects();
                App.Database.DeleteDefects();
                
                GlobalSettings.Instance.IsHenkatenSkipped = false;
                App.Database.DeleteCheckitem();
                GlobalSettings.Instance.GlobalSpecList = null;
                GlobalSettings.Instance.test = 0;
                GlobalSettings.Instance.IsSpecInspecCompleted = false;
                var ProcessCode = GlobalSettings.Instance.GlobalProcessCode;
                if (GlobalSettings.Instance.FunctionalAccess == "Quality Gate" ||
                    ((GlobalSettings.Instance.FunctionalAccess == "Quality Gate+Pending Inspection+Inline Repair+Henkaten") &&
                     (GlobalSettings.Instance.IsVehicleInspection == true)))
                {
                    var requestProvider = new RequestProvider();
                    var applicationProvider = new ApplicationProvider();
                    var pageDialogService = new PageDialogService(applicationProvider, new KeyboardMapper());
                    var vdemServices = new VDEMServices(requestProvider);
                    var processPending = new ProcessPending(NavigationService, pageDialogService, vdemServices);

                    // Call PendingActionAsync
                    await processPending.PendingAction();
                }
                if (GlobalSettings.Instance.IsPendingInspectionMain)
                {
                    await NavigationService.NavigateAsync("PendingSummaryPage");

                }
                else if (GlobalSettings.Instance.IsDefectSummary)
                {
                    await NavigationService.NavigateAsync("DefectSummaryPage");

                }
                else if (App.Database.IsFamilyFirstProcess(ProcessCode) || App.Database.ValueOfFamilyRecords())
                {
                    App.Database.AbortIsRabbitChase();
                    App.Database.DeleteAllFamilyProcessRecords();
                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage");
                }
                else
                {
                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage");

                }                //To vehicle summary
            }
        }


        /// <summary>
        /// To view check Items based on Area
        /// </summary>
        /// <param name="selectedArea"></param>
        /// <returns></returns>
        public void AreaItemDoubleTappedAction(AreaInspectionModel tappedItem)
        {
            try
            {
                if (tappedItem.ItemBgColor == Color.White)
                {
                    tappedItem.IsWholeDefect = true;
                    tappedItem.ItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                    App.Database.AddWholeArea_Defect(tappedItem.AreaId);
                }
                else if (tappedItem.ItemBgColor != Color.FromHex(StringResource.PendingHighlight) && tappedItem.IsWholeDefect)
                {
                    tappedItem.ItemBgColor = Color.White;
                    App.Database.Delete_AreaDefect(tappedItem.AreaId);
                    tappedItem.IsWholeDefect = false;
                }
                else if (tappedItem.ItemBgColor == Color.FromHex(StringResource.DefectHighlight) && !tappedItem.IsWholeDefect)
                {
                    tappedItem.IsWholeDefect = true;
                    App.Database.FromSingleDefect_WholeAreaDefect(tappedItem.AreaId);
                    DependencyService.Get<IToastMessage>().Show("Marked whole area as defect");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }
        /// <summary>
        /// To select an area as defect
        /// </summary>
        /// <param name="tappedItem"></param>
        private async Task AreaItemTappedAction(AreaInspectionModel selectedArea)
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();

                    if (selectedArea.IsWholeDefect)
                    {
                        DependencyService.Get<IToastMessage>().Show("No need to select check items under this area as Whole area is selected as Defect");
                    }
                    else if (selectedArea.ItemBgColor == Color.FromHex(StringResource.PendingHighlight))
                    {
                        DependencyService.Get<IToastMessage>().Show("Area is marked as pending");
                    }
                    else
                    {
                        // Prepare navigation parameters
                        NavigationParameters np = new NavigationParameters();
                        np.Add("areaDetails", selectedArea);

                        // Check declaration type and conditionally add PK_ID_INSPECTION_CHECK_ITEM
                        /* if (DECLARATION_TYPE == 8)
                         {
                             np.Add("PK_ID_INSPECTION_CHECK_ITEM", PK_ID_INSPECTION_CHECK_ITEM);
                             np.Add("PK_ID_PROBLEM_SRC", PK_ID_PROBLEM_SRC);

                         }*/

                        // Update global settings and navigate to CheckItemPage
                        GlobalSettings.Instance.CurrentAreaItem = AreaInspectionList.ToList().IndexOf(selectedArea);
                        await NavigationService.NavigateAsync("CheckItemPage", np);
                    }
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
                CanExecute = true;
            }
        }

        /// <summary>
        /// Select all area as defect
        /// </summary>
        public void SelectAllAction()
        {
            try
            {
                AreaInspectionList.ToList().ForEach(x => { if (x.ItemBgColor != Color.FromHex(StringResource.PendingHighlight) && x.ItemBgColor != Color.FromHex(StringResource.DefectHighlight)) { x.ItemBgColor = Color.FromHex(StringResource.DefectHighlight); App.Database.AddWholeArea_Defect(x.AreaId); x.IsWholeDefect = true; } });
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        /// <summary>
        /// To Navigate back to Vehicle scan page
        /// </summary>
        public async void GoBack()
        {
            try
            {
                await HomeCommandAction();
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        /// <summary>
        /// Called when [navigated to].
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        public override async void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            if (parameters.ContainsKey("NoSchedule"))
            {
                await _pageDialogService.DisplayAlertAsync("Alert", "There is no schedule created and no check item and spec item mapped", StringResource.OkText);
            }
            if (parameters.ContainsKey("Pending_Detail"))
            {
                // Assign the navigation parameter to the class-level variable
                pendingSelected = parameters["Pending_Detail"] as TB_M_PENDING_SELECTED;

                // Now pendingSelected can be used in Init()
                if (pendingSelected != null)
                {
                    PK_ID_VEHICLE_AREA = pendingSelected.PK_ID_VEHICLE_AREA;
                    PK_ID_SPEC_CHECK_ITEM = pendingSelected.PK_ID_SPEC_CHECK_ITEM;
                    PK_ID_INSPECTION_CHECK_ITEM = pendingSelected.PK_ID_INSPECTION_CHECK_ITEM;
                    DECLARATION_TYPE = pendingSelected.DECLARATION_TYPE;
                    PK_ID_PROBLEM_SRC = pendingSelected.PK_ID_PROBLEM_SRC;
                    if (pendingSelected.SCHEDULE_YEAR > 0 && !string.IsNullOrWhiteSpace(pendingSelected.SCHEDULE_SEQUENCE))
                    {
                        VehicleSchedule = $"({pendingSelected.SCHEDULE_YEAR}-{pendingSelected.SCHEDULE_SEQUENCE})";
                    }
                    else
                    {
                        VehicleSchedule = "No Schedule Available";
                    }
                    Process = pendingSelected.PROCESS_NAME;

                    // Call Init to use pendingSelected
                    Init();
                }
            }
            if (parameters.ContainsKey("MainSpecList"))
            {
                try
                {
                    PK_ID_VEH_DEFECT_H = parameters.GetValue<double>("PK_ID_VEH_DEFECT_H");
                    RepairIndex = parameters.GetValue<int>("RepairIndex");
                    Description = parameters.GetValue<string>("Description") ?? string.Empty;
                    DeclarationType = parameters.GetValue<int>("DeclarationType");
                    DefectRepairPage = parameters.GetValue<string>("DefectRepairPage");
                    MainSpecData = parameters.GetValue<ObservableCollection<SpecMainModel>>("MainSpecList");
                    Init();
                }
                catch (Exception ex)
                {

                }
            }
            if (DeclarationType == 2)
            {
                IsSubmitVisible = true;
                IsExitVisible = false;
                CheckEnabled = false;
                CheckVisible = false;
                SpecVisible = false;
                IsSliderArrowVisible = false;


            }
            else
            {
                IsSubmitVisible = false;
                IsExitVisible = true;
                CheckEnabled = true;
                CheckVisible = true;
                SpecVisible = true;
                IsSliderArrowVisible = true;

            }

            if (parameters.ContainsKey("Docking"))
            {
                SubPrtDocking = true;
            }

                if ((!GlobalSettings.Instance.IsPendingInspectionMain || SubPrtDocking) && DeclarationType != 2)
            {

                if (IsFirstLoad)
                {
                    if (GlobalSettings.Instance.Is_Mobile_NotSynced)
                    {
                        NoSpecData = true;
                        AreaVisibility = true;
                        NoAreaItems = true;
                        bool answer = await Application.Current.MainPage.DisplayAlert(
 "Vehicle Schedule Mapping",
 "Data Sync Pending – Continue or Abort?",
 "Continue",
 "Abort");
                        if (answer)
                        {
                            IsSyncPending = true;
                            GlobalSettings.Instance.IsSyncPendingConfirmed = true;
                        }
                        else
                        {
                            await ConfirmAbort(true);
                        }

                    }
                    else
                    {
                        Init();
                        IsFirstLoad = false;
                    }

                }
                else
                {
                    UpdatePending();
                    UpdateAreaDefects();
                }
            }
            if (parameters.ContainsKey("FromCompleteInspection"))
            {
                AreaVisibility = false;
            }

        }
        /// <summary>
        /// Called when [navigated from].
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        public override void OnNavigatedFrom(INavigationParameters parameters)
        {
            base.OnNavigatedFrom(parameters);
            if (GlobalSettings.Instance.FunctionalAccess != "InLine Repair" && GlobalSettings.Instance.FunctionalAccess != "Inline Repair+Henkaten" && !GlobalSettings.Instance.IsDefectSummary)
            {
                if (MainSpecList != null)

                    GlobalSettings.Instance.GlobalSpecList = new ObservableCollection<SpecMainModel>(MainSpecList);
            }
        }

        private void CriticalPartInpsection()
        {
            try
            {
            FrameEngineData = true;
            FrameEngineImage = SpecInspectionList[0].SpecImage;
            Field = MainSpecList[CurrentSpecId].GALC_STD_FIELD;
            FrameEngineBackgroundColor = MainSpecList[CurrentSpecId].SliderColor;
            //PlaceHolderValue = MainSpecList[CurrentSpecId].PART_SCAN_FLAG ? $"scan Part" : $"scan {MainSpecList[CurrentSpecId].GALC_STD_FIELD}";

            DefDescription = MainSpecList[CurrentSpecId].DefectDescrip;
            GC.Collect();
                if (MainSpecList[CurrentSpecId].GALC_FLAG)
                {
                    StdFieldValue = $"(GALC: {MainSpecList[CurrentSpecId].GALC_STD_FIELD_VALUE})";
                    DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();
                    RequestFocus?.Invoke();
                }
                else if (MainSpecList[CurrentSpecId].PART_SCAN_FLAG)
                {
                    StdFieldValue = $"(PART: {MainSpecList[CurrentSpecId].PART_SCAN_STD_FIELD_VALUE})";
                    DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();
                    RequestFocus?.Invoke();



                }
                else 
                {
                    FrameEngineData = false;
                    DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();
                }
                    

            }
            catch(Exception ex)
            {

            }
        }

        public async void SpecOutAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    await NavigationService.NavigateAsync("DefectRepairStatusPage");
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SpecOutAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }

        }
        public async void VehicleScheduledAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    var popup = new VehicleSchedulePopup(VehicleSchedule, Process);
                    await PopupNavigation.Instance.PushAsync(popup);
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("VehicleScheduledAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }

        public async void SpecSubmitAction()
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                RepairList = App.Database.Get_REPAIR_LIST();
                DefectDetail = App.Database.Get_DEFECT_DETAILS();
                var defectdetail = new List<TB_R_DEFECT_DETAILS>();
                var defect = new PostDefectDetailsIP
                {
                    shiftId = Convert.ToInt32(GlobalSettings.Instance.GlobalShiftID),
                    userId = GlobalSettings.Instance.GlobalUserID,
                    source = "Mobile",
                    deviceId = GlobalSettings.Instance.Device_ID,
                    pkIdVehicle = DefectDetail.PK_ID_VEHICLE,
                    pkIdVehicleDefectH = DefectDetail.PK_ID_VEH_DEFECT_H,
                    inLineRepairDecision = RepairList[RepairIndex - 1].REPAIR_LIST,
                    inLineRepairComment = Description ?? string.Empty


                };

                var response = await _vDEMServices.PostRepairDefect(defect);
                if (response != null)
                {
                    if (response.returnValue >= 0)
                    {
                        if (defect.inLineRepairDecision?.ToUpper() == "REPAIR COMPLETE" || defect.inLineRepairDecision?.ToUpper() == "NOT A DEFECT")
                        {
                            App.Database.DeleteRepairDefects(PK_ID_VEH_DEFECT_H);
                        }
                        DependencyService.Get<IToastMessage>().Show("Defect Repair Decision submitted successfully");
                        var VIN = GlobalSettings.Instance.IsSubAssyLine ? App.Database.Get_CriticalPartData()?.SUB_ASSY_PART_NUMBER : App.Database.Get_CriticalPartData()?.VIN;
                        if (!string.IsNullOrWhiteSpace(VIN))
                        {
                            var defectlist = App.Database.GetDefectSummary(VIN);
                            if (defectlist != null && defectlist.Count > 0)
                            {
                                await NavigationService.NavigateAsync("FilterDefectSummaryPage");
                            }
                            else
                            {
                                await NavigationService.NavigateAsync("DefectSummaryPage");
                            }
                        }
                        else
                        {
                            await NavigationService.NavigateAsync("FilterDefectSummaryPage");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }

        }

        #endregion
    }
}
