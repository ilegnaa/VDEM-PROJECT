using Acr.UserDialogs;
using Android.Content.Res;
using log4net.Util;
using Plugin.Vibrate;
using Prism.AppModel;
using Prism.Commands;
using Prism.Common;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Interface.HenkatenCheckitem;
using VDEM.Lib.Interface.Notification;
using VDEM.Lib.Interface.VehicleInspection;
using VDEM.Mobile.Database;
using VDEM.Mobile.Helpers;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;
using VDEM.Mobile.Views;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;
using ZXing.QrCode.Internal;
using static Android.Media.Audiofx.DynamicsProcessing;

namespace VDEM.Mobile.ViewModels
{
    public class VehicleInspectionCheckViewModel : ViewModelBase
    {
        #region Properties
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        private string _vehicleId;
        public string VehicleId
        {
            get { return _vehicleId; }
            set { SetProperty(ref _vehicleId, value); }
        }
        private string _processName;
        public string ProcessName
        {
            get { return _processName; }
            set { SetProperty(ref _processName, value); }
        }

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }
        private int _totalInspecItems;
        public int TotalInspecItems
        {
            get { return _totalInspecItems; }
            set { SetProperty(ref _totalInspecItems, value); }
        }
        private int _totalCheckItems;
        public int TotalCheckItems
        {
            get { return _totalCheckItems; }
            set { SetProperty(ref _totalCheckItems, value); }
        }
        private int _pendingChecks;
        public int PendingChecks
        {
            get { return _pendingChecks; }
            set { SetProperty(ref _pendingChecks, value); }
        }
        private int _pendingSpec;
        public int PendingSpec
        {
            get { return _pendingSpec; }
            set { SetProperty(ref _pendingSpec, value); }
        }
        private int _pendingItems;
        public int PendingItems
        {
            get { return _pendingItems; }
            set { SetProperty(ref _pendingItems, value); }
        }
        private int _addDefectCount;
        public int AddDefectCount
        {
            get { return _addDefectCount; }
            set { SetProperty(ref _addDefectCount, value); }
        }
        private int _addDeclarationCount;
        public int AddDeclarationCount
        {
            get { return _addDeclarationCount; }
            set { SetProperty(ref _addDeclarationCount, value); }
        }
        private int _totalSpec;
        public int TotalSpec
        {
            get { return _totalSpec; }
            set { SetProperty(ref _totalSpec, value); }
        }
        private int _entryCount;
        public int EntryCount
        {
            get { return _entryCount; }
            set { SetProperty(ref _entryCount, value); }
        }
        private string _pendingCount;
        public string PendingCount
        {
            get { return _pendingCount; }
            set { SetProperty(ref _pendingCount, value); }
        }
        private int _decDefAdded;
        public int DecDefAdded
        {
            get { return _decDefAdded; }
            set { SetProperty(ref _decDefAdded, value); }
        }
        private int _specDefectCount;
        public int SpecDefectCount
        {
            get { return _specDefectCount; }
            set { SetProperty(ref _specDefectCount, value); }
        }
        private int _checkItemDefectCount;
        public int CheckItemDefectCount
        {
            get { return _checkItemDefectCount; }
            set { SetProperty(ref _checkItemDefectCount, value); }
        }
        private int _totalDefectCount;
        public int TotalDefectCount
        {
            get { return _totalDefectCount; }
            set { SetProperty(ref _totalDefectCount, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private double _PK_ID_VEH_DEFECT_H;
        public double PK_ID_VEH_DEFECT_H
        {
            get { return _PK_ID_VEH_DEFECT_H; }
            set { SetProperty(ref _PK_ID_VEH_DEFECT_H, value); }
        }

        public RabbitChaseModel rabbitChaseModel = new RabbitChaseModel();
        public TB_M_PENDING_SELECTED pendingSelected;
        #endregion

        #region Commands
        public ICommand AddDefectCommand { get; set; }
        public ICommand SubmitCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleInspectionCheckViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="vDEMServices">The v dem services.</param>
        /// <param name="pageDialogService">The page dialog service.</param>
        public VehicleInspectionCheckViewModel(INavigationService navigationService, IVDEMServices vDEMServices, IPageDialogService pageDialogService) : base(navigationService)
        {
            try
            {
                _pageDialogService = pageDialogService;
                _vDEMServices = vDEMServices;
                EntryCount = GlobalSettings.Instance.GlobalVehicleEntry;
                ProcessName = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
                ProcessCode = GlobalSettings.Instance.GlobalProcessCode;
                if (string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalManualCode) || GlobalSettings.Instance.GlobalManualCode.Trim() == "#")
                {
                    VehicleId = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + " - ";
                }
                else
                {
                    VehicleId = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + GlobalSettings.Instance.GlobalManualCode + " - ";
                }
                CanExecute = true;
                AddDefectCommand = new DelegateCommand(async () => await AddDefectCommandAction()).ObservesCanExecute(() => CanExecute);
                SubmitCommand = new DelegateCommand(async () => { RabbitChaseValidation(); await SubmitAction(); }).ObservesCanExecute(() => CanExecute);
                HomeCommand = new DelegateCommand(async () => await HomeCommandAction()).ObservesCanExecute(() => CanExecute);

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("VehicleInspectionCheckVM Constructor: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        #region Methods
        /// <summary>
        /// Initialize.
        /// </summary>
        public void Init()
        {
            try
            {
                TotalCheckItems = App.Database.Get_TotalCheckItems();
                PendingChecks = App.Database.Get_PendingCheckItems();
                TotalSpec = App.Database.GetSpecMapping().Count;
                PendingSpec = App.Database.GetAll_SpecPending().Count;
                AddDefectCount = App.Database.GetAllDefects().Where(x => x.declarationType == 3).ToList().Count;
                AddDeclarationCount = App.Database.GetAllDefects().Where(x => x.declarationType == 4).ToList().Count;
                PendingItems = PendingSpec + PendingChecks;
                TotalInspecItems = TotalCheckItems + TotalSpec;
                PendingCount = PendingItems.ToString() + "/" + TotalInspecItems.ToString();
                DecDefAdded = (AddDeclarationCount + AddDefectCount);
                SpecDefectCount = App.Database.GetAll_SpecDefects().Where(x => x.DECLARATION_TYPE == 2 || (x.DECLARATION_TYPE == 10 && x.IS_STD_VALUE_MISMATCH)).ToList().Count;
                CheckItemDefectCount = App.Database.GetAll_AreaInspecDefects().Count + App.Database.GetAll_WholeAreaDefect().Count;
                TotalDefectCount = DecDefAdded + SpecDefectCount + CheckItemDefectCount;

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("VehicleInspectionCheckVM Init: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        /// <summary>
        /// Add defect command action.
        /// </summary>
        public async Task AddDefectCommandAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    await NavigationService.NavigateAsync("AddDefectPage");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Quality Checks Summary Init: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }
        /// <summary>
        /// On click of Submit, call API with all defects.
        /// </summary>
        public async Task SubmitAction()
        {
            if (!CanExecute)
            {
                return;
            }
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    var v = CrossVibrate.Current;
                    v.Vibration(TimeSpan.FromMilliseconds(200));
                    UserDialogs.Instance.ShowLoading("Saving Defects..");
                    App.WriteLog.Log("Quality Checks Summary (After clicking submit): " + "Trying to save: ",
                                   " PendingChecks: " + PendingChecks +
                                   " PendingSpec: " + PendingSpec +
                                   " AddDefectCount: " + AddDefectCount +
                                   " AddDeclarationCount: " + AddDeclarationCount +
                                   " CheckItemDefectCount: " + CheckItemDefectCount +
                                   " SpecDefectCount: " + SpecDefectCount,
                                   GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);

                    var areaDefects = App.Database.GetAll_Area_WholeArea_Defects();
                    var addedDefects = App.Database.GetAllDefects();
                    var specDefects = App.Database.GetAll_SpecDefects().Where(x => x.DECLARATION_TYPE == 2);
                    var specFamilyDefects = App.Database.GetAll_SpecDefects().Where(x => x.DECLARATION_TYPE == 10);
                    var pendingAreaInspec = App.Database.GetAll_AreaPending();
                    var wholeAreaDefect = App.Database.GetAll_WholeAreaDefect();
                    var pendingSpec = App.Database.GetAll_SpecPending();
                    var marriageDefects = App.Database.GetAll_MarriageDefects();
                    var marriagePending = App.Database.GetAll_MarriagePending();
                    bool isSubAssy = GlobalSettings.Instance.IsSubAssyLine;
                    var VIN = isSubAssy
                        ? App.Database.Get_CriticalPartData()?.SUB_ASSY_PART_NUMBER
                        : App.Database.Get_CriticalPartData()?.VIN;

                    var pendingdefect = App.Database.GetPendingSelected(VIN, isSubAssy);

                    if (!GlobalSettings.Instance.IsHenkatenCriticalCheckitem)
                    {
                        App.Database.DeleteCheckitem();
                        var criticalCheckItems = App.Database.GetCriticalCheckItems();

                        if ((criticalCheckItems == null || criticalCheckItems.Count <= 0) || pendingSelected?.PK_ID_SPEC_CHECK_ITEM == 0)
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

                            var response = await Task.Run(() => _vDEMServices.GetHenkatenCheckitem(henkatenCheckitemIP));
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
                                    GlobalSettings.Instance.IsHenkatenCriticalCheckitem = false;
                                    var np = new NavigationParameters
                        {
                            { "CheckitemList", checkitemList }
                        };
                                    await NavigationService.NavigateAsync("HenkatenCheckItemPage", np);
                                }
                            }
                            else
                            {
                                GlobalSettings.Instance.IsHenkatenSkipped = true;
                            }
                        }

                    }

                    var selectedData = App.Database.GetPrblmSrcId(); // Fetch data from the method

                    var MergedDefects = new PostInspectionDefectsDetailsIP
                    {
                        source = "Mobile",
                        vehicleVIN = GlobalSettings.Instance.GlobalVehicleVIN,
                        sub_Assy_Part_No = GlobalSettings.Instance.GlobalSubAssyPart,
                        isSubAssy = GlobalSettings.Instance.IsSubAssyLine,
                        userId = GlobalSettings.Instance.GlobalUserID,
                        processCode = GlobalSettings.Instance.GlobalProcessCode,
                        defects = new List<DefectInfo>(addedDefects),
                        shiftId = Convert.ToInt32(GlobalSettings.Instance.GlobalShiftID),
                        deviceId = GlobalSettings.Instance.Device_ID,
                        scanHistoryId = GlobalSettings.Instance.ScanHistoryId,
                        lineCode = GlobalSettings.Instance.GlobalLineCode,
                        areaId = GlobalSettings.Instance.QgPendingAreaId,
                        specCheckItemMapId = GlobalSettings.Instance.QgPendingSpecId,
                        isPendingInspection = GlobalSettings.Instance.IsPendingInspectionMain ? true : false,
                        DefectshopCode = App.Database.GetShopCode(GlobalSettings.Instance.UserShopId),
                        DivisionId = GlobalSettings.Instance.UserDivId,
                        IsRabbitChaseFamily = rabbitChaseModel.IsRabbitChaseFamily,
                        Next_RC_ProcessCode = rabbitChaseModel.ProcessCode,
                        isSkipInspection = GlobalSettings.Instance.IsHenkatenSkipped,
                        is_Inspection_Not_Managed = false,
                        IsMobileSyncPending = GlobalSettings.Instance.IsSyncPendingConfirmed,
                        prblmSrcId = selectedData?.PK_ID_PROBLEM_SRC ?? 0,
                        checkItemId = selectedData?.PK_ID_INSPECTION_CHECK_ITEM ?? 0,
                        user_shop_cd = App.Database.GetShopCode(GlobalSettings.Instance.UserShopId),
                        applicable_id = pendingdefect?.APPLICABLE_SCHEDULE_ID ?? 0
                    };

                    foreach (var i in areaDefects)
                    {
                        var d = new CheckItemDetails
                        {
                            chkItemAbnConId = Convert.ToInt32(i.PK_ID_CHEKITEM_GR_ABR_CON),
                            areaId = Convert.ToInt32(i.PK_ID_AREA),
                            actualValue = i.ACTUAL_VALUE,
                        };
                        if (i.DEFECT_IMAGE_IN_BYTE != null)
                        {
                            d.isPhotoGrid = true;
                            d.defectImageInByte = i.DEFECT_IMAGE_IN_BYTE;
                            d.zoneName = App.Database.Fetch_ZoneName(i.PK_ID_ZONE);
                            d.zonePkid = Convert.ToInt32(i.PK_ID_ZONE);
                        }

                        MergedDefects.areaInspectionDetails.Add(d);
                    }
                    foreach (var i in specDefects)
                    {
                        var d = new SpecificationDetails
                        {
                            specCheckItemMapId = Convert.ToInt32(i.PK_ID_SPEC_CHECK_ITEM_MAP),
                            selectedSpecConditionId = Convert.ToInt32(i.PK_ID_SELECTED_SPEC_CON),
                            GALCDefectDescription = i.DEFECT_DESCRIPTION
                        };
                        MergedDefects.specInspectionDetails.Add(d);
                    }
                    foreach (var i in marriageDefects)
                    {
                        var defect = new SubAssyMarriageDefectDetails
                        {
                            subAssyPartID = Convert.ToInt32(i.PK_ID_SUB_ASSY_PART_MASTER),
                            defectDescription = i.DEFECT_DESCRIPTION,
                            SUB_ASSY_PART_NUM = i.SUB_ASSY_PART_NUMBER,
                        };
                        MergedDefects.subAssyMarriageDefects.Add(defect);
                       
                        
                    }
                    foreach (var i in marriagePending)
                    {
                        var defect = new SubAssyMarriagePendingDetails
                        {
                            subAssyPartID = Convert.ToInt32(i.PK_ID_SUB_ASSY_PART_MASTER),
                            reasonId = i.REASON_PK_ID,

                        };
                        MergedDefects.subAssyMarriagePendingDefects.Add(defect);
                    }
                    foreach (var i in specFamilyDefects)
                    {
                        var d = new SpecificationDetails
                        {
                            specCheckItemMapId = Convert.ToInt32(i.PK_ID_SPEC_CHECK_ITEM_MAP),
                            selectedSpecConditionId = Convert.ToInt32(i.PK_ID_SELECTED_SPEC_CON),
                            GALCDefectDescription = i.DEFECT_DESCRIPTION,
                            declarationType = 10,
                            FamilyName = i.FAMILY_NAME,
                            Is_Base_Value = i.IS_BASE_VALUE,
                            STD_BASE_VALUE = string.IsNullOrEmpty(i.STD_BASE_VALUE) ? "" : i.STD_BASE_VALUE,
                        };
                        MergedDefects.specFamilyInspectionDetails.Add(d);
                        if (i.IS_STD_VALUE_MISMATCH)
                        {
                            var e = new SpecificationDetails
                            {
                                specCheckItemMapId = Convert.ToInt32(i.PK_ID_SPEC_CHECK_ITEM_MAP),
                                selectedSpecConditionId = Convert.ToInt32(i.PK_ID_SELECTED_SPEC_CON),
                                GALCDefectDescription = i.DEFECT_DESCRIPTION
                            };
                            MergedDefects.specInspectionDetails.Add(e);
                        }
                    }
                    if (GlobalSettings.Instance.IsAllAreaPending && pendingAreaInspec.Count > 0)
                    {
                        var d = new PendingAreaInspectionDetails
                        {
                            reasonId = pendingAreaInspec[0].REASON_PK_ID
                        };
                        MergedDefects.pendingAreaInspectionDetails.Add(d);
                    }
                    else
                    {
                        foreach (var i in pendingAreaInspec)
                        {
                            var d = new PendingAreaInspectionDetails
                            {
                                areaId = Convert.ToInt32(i.PK_ID_AREA),
                                reasonId = i.REASON_PK_ID
                            };
                            MergedDefects.pendingAreaInspectionDetails.Add(d);
                        }
                    }

                    foreach (var i in pendingSpec)
                    {
                        var d = new PendingSpecInspectionDetails
                        {
                            specId = Convert.ToInt32(i.PK_ID_SPEC_CHECK_ITEM_MAP),
                            reasonId = i.REASON_PK_ID
                        };
                        MergedDefects.pendingSpecInspectionDetails.Add(d);
                    }
                    int RecurseApiCall = 5;
                    while (RecurseApiCall > 0)
                    {
                        var response = await Task.Run(() => _vDEMServices.PostInspectionDefects(MergedDefects));
                        if (response != null)
                        {
                            if (response.returnValue >= 0)
                            {
                                App.WriteLog.Log("Quality Checks Summary: " + "API Success: ",
                                    " areaDefects(With Whole area): " + MergedDefects.areaInspectionDetails.Count +
                                    " CameraDefects: " + MergedDefects.defects.Count +
                                    " specDefects: " + MergedDefects.specInspectionDetails.Count +
                                    " pendingAreaInspec: " + MergedDefects.pendingAreaInspectionDetails.Count +
                                    " pendingSpec: " + MergedDefects.pendingSpecInspectionDetails.Count +
                                    " wholeAreaDefect: " + wholeAreaDefect.Count,
                                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                                //App.Database.ClearAllDefects();
                                GlobalSettings.Instance.GlobalSpecList = null;
                                if (!GlobalSettings.Instance.IsPendingInspectionMain)
                                {
                                    GlobalSettings.Instance.GlobalCheckItemList = null;
                                }
                                // GlobalSettings.Instance.GlobalCheckItemList = null;
                                
                                if (GlobalSettings.Instance.IsPendingInspectionMain)
                                {
                                    App.Database.ClearAllDefects();
                                    App.Database.DeletePendingSelectedItems();

                                    if (!string.IsNullOrWhiteSpace(VIN))
                                    {
                                        var defectlist = App.Database.GetPendingSummary(VIN, isSubAssy);
                                        if (defectlist != null && defectlist.Count > 0)
                                        {
                                            UserDialogs.Instance.HideLoading();
                                            await NavigationService.NavigateAsync("FilterPendingSummaryPage");
                                        }
                                        else
                                        {
                                            UserDialogs.Instance.HideLoading();
                                            await NavigationService.NavigateAsync("PendingSummaryPage");


                                        }

                                    }
                                    else
                                    {
                                        UserDialogs.Instance.HideLoading();
                                        GlobalSettings.Instance.IsSpecInspecCompleted = false;
                                        GlobalSettings.Instance.IsAreaInspecCompleted = false;
                                        GlobalSettings.Instance.PreviousVehicle = GlobalSettings.Instance.GlobalVehicleBodyNo;
                                        DependencyService.Get<IToastMessage>().Show(StringResource.InspectionCompleted);
                                        UserDialogs.Instance.HideLoading();
                                        await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/PendingSummaryPage");

                                    }

                                    break;
                                }

                                else
                                {

                                    UserDialogs.Instance.HideLoading();
                                    GlobalSettings.Instance.IsSpecInspecCompleted = false;
                                    GlobalSettings.Instance.IsAreaInspecCompleted = false;
                                    GlobalSettings.Instance.PreviousVehicle = GlobalSettings.Instance.GlobalVehicleBodyNo;
                                    DependencyService.Get<IToastMessage>().Show(StringResource.InspectionCompleted);
                                    UserDialogs.Instance.HideLoading();
                                    try
                                    {
                                       
                                        if (rabbitChaseModel.IsRabbitChaseFamily)
                                        {
                                            GlobalSettings.Instance.GlobalSpecList = new System.Collections.ObjectModel.ObservableCollection<Models.SpecMainModel>();
                                            App.Database.ClearAllDefects_RabbitChase();
                                            UserDialogs.Instance.ShowLoading("Loading ..");
                                            GlobalSettings.Instance.ScanHistoryId = response.scanHistoryId;
                                            App.Database.Update_CriticalPartData_ApplicableId(response.Next_Process_Applicableid);
                                            GlobalSettings.Instance.GlobalProcessCode = rabbitChaseModel.ProcessCode;
                                            GlobalSettings.Instance.GlobalProcessName = rabbitChaseModel.ProcessName;
                                            GlobalSettings.Instance.PageTitle = rabbitChaseModel.PageTitle;
                                            var IS_Mobile_Sync_Pending = App.Database.CheckScheduleSyncStatus(response.Next_Process_Applicableid);
                                            GlobalSettings.Instance.Is_Mobile_NotSynced = IS_Mobile_Sync_Pending;
                                            GlobalSettings.Instance.Schedule_Sequence = response.SCHEDULE_SEQUENCE;
                                            GlobalSettings.Instance.Schedule_Year = Convert.ToInt32(response.SCHEDULE_YEAR);
                                            if (response.Next_Process_Applicableid <= 0)
                                            {
                                                
                                                NavigationParameters np = new NavigationParameters();
                                                np.Add("NoSchedule", "NoSchedule");
                                                await NavigationService.NavigateAsync("CheckListPage", np);
                                                return;
                                            }
                                            else
                                            {
                                                
                                                await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/VehicleInspectionSummaryPage/CheckListPage");
                                                break;
                                            }
                                                
                                        }
                                        else if (rabbitChaseModel.IsLastProcess)
                                        {
                                            GlobalSettings.Instance.GlobalSpecList = new System.Collections.ObjectModel.ObservableCollection<Models.SpecMainModel>();
                                            App.Database.ClearAllDefects_RabbitChase();
                                            UserDialogs.Instance.ShowLoading("Loading ..");
                                            GlobalSettings.Instance.GlobalProcessCode = rabbitChaseModel.ProcessCode;
                                            GlobalSettings.Instance.GlobalProcessName = rabbitChaseModel.ProcessName;
                                            GlobalSettings.Instance.PageTitle = rabbitChaseModel.PageTitle;
                                            await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/VehicleInspectionSummaryPage");
                                            break;
                                        }
                                        else
                                        {
                                            App.Database.ClearAllDefects();
                                            GlobalSettings.Instance.Is_Mobile_NotSynced = false;
                                            await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/VehicleInspectionSummaryPage");
                                            break;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        App.WriteLog.Log(ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                                    }
                                }
                                GlobalSettings.Instance.DefectProcessCode = string.Empty;
                               
                            }
                            else
                            {
                                await _pageDialogService.DisplayAlertAsync(string.Empty, response.returnMessage, StringResource.OkText);
                                return;
                            }
                        }
                        else if (RecurseApiCall == 1)
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                            RecurseApiCall--;
                        }
                        
                    }
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Quality Checks Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }


        ///<summary>
        /// Before of Submit, validation for Rabbit Chase
        /// </summary>
        public void RabbitChaseValidation()
        {
            try
            {
                bool IsRabbitChaseFamily = false;
                #region Rabbit chase
                if (App.Database.IsFamilyFirstProcess(ProcessCode) || App.Database.ValueOfFamilyRecords())
                {
                    if (App.Database.IsFamilyFirstProcess(ProcessCode))
                    {
                        App.Database.CopyFamilyRecordsToProcessTable(ProcessCode);
                    }

                    if (App.Database.ValueOfFamilyRecords())
                    {

                        var processDetails = App.Database.GetNextProcess();

                        rabbitChaseModel.IsRabbitChaseFamily = processDetails.IsRabbitChase;
                        rabbitChaseModel.ProcessCode = processDetails.ProcessCode;
                        rabbitChaseModel.ProcessName = processDetails.ProcessName;
                        rabbitChaseModel.Process = processDetails.ProcessCode + " " + processDetails.ProcessName;
                        var codeList = App.Database.GetAllProcessQRCode(processDetails.ProcessCode, GlobalSettings.Instance.UserDivId);
                        rabbitChaseModel.ProcessName = codeList.PROCESS_NAME;
                        rabbitChaseModel.IsLastProcess = processDetails.IsLastProcess;
                        //rabbitChaseModel.LineCode = processDetails.LineCode;
                        //rabbitChaseModel.LineName = GlobalSettings.Instance.GlobalLineName;
                        rabbitChaseModel.PageTitle = rabbitChaseModel.Process;
                    }
                }

                #endregion Rabbit chase ends

            }

            catch (Exception ex)
            {
                App.WriteLog.Log("RabbitChaseValidation: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        /// <summary>
        /// Called when [navigated to].
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            try
            {
                if (parameters.ContainsKey("CompletedSpec"))
                {
                    var completedChecks = (int)parameters["CompletedSpec"];

                }
                if (parameters.ContainsKey("TotalCheck"))
                {
                    TotalInspecItems = (int)parameters["TotalCheck"] + TotalSpec;
                }
                Init();
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Quality Checks Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        /// <summary>
        /// To Abort action
        /// </summary>
        /// <returns></returns>
        public async Task HomeCommandAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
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
            }
        }


        /// <summary>
        /// To Navigate back to summary page
        /// </summary>
        /// <param name="proceed"></param>
        private async void ConfirmAbort(bool proceed)
        {
            if (proceed)
            {
                //Deleting all defects while aborting Inspection
                App.Database.ClearAllDefects();
                App.Database.ClearPendingDefects();
                App.Database.DeleteCheckitem();
                GlobalSettings.Instance.IsHenkatenSkipped = false;
             
                GlobalSettings.Instance.GlobalSpecList = null;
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
                    UserDialogs.Instance.HideLoading();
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

                }                   //To vehicle summary
                
            }
        }
        #endregion
    }
}
