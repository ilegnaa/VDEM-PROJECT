using Acr.UserDialogs;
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
using VDEM.Lib.Interface.HenkatenCheckitem;
using VDEM.Mobile.Helpers;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;
using VDEM.Mobile.Views;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;
using static Android.Telecom.Call;

namespace VDEM.Mobile.ViewModels
{
    public class GeneralAppViewmodel : ViewModelBase
    {
        #region Properties
        public IVDEMServices _vDEMServices { get; set; }
        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }
        private decimal _problemSourceId;
        public decimal problemSourceId
        {
            get { return _problemSourceId; }
            set { SetProperty(ref _problemSourceId, value); }
        }
        private ObservableCollection<General_AssemblyModel> _generalAppList;
        public ObservableCollection<General_AssemblyModel> GeneralAppList
        {
            get { return _generalAppList; }
            set { SetProperty(ref _generalAppList, value); }
        }
        private decimal _henkatenId;
        public decimal henkatenId
        {
            get => _henkatenId;
            set => SetProperty(ref _henkatenId, value);
        }
        private ObservableCollection<General_AssemblyModel> _generalListWithValue;
        public ObservableCollection<General_AssemblyModel> GeneralListWithValue
        {
            get { return _generalListWithValue; }
            set { SetProperty(ref _generalListWithValue, value); }
        }
        private ObservableCollection<General_AssemblyModel> _generalListWOValue;
        public ObservableCollection<General_AssemblyModel> GeneralListWOValue
        {
            get { return _generalListWOValue; }
            set { SetProperty(ref _generalListWOValue, value); }
        }
        private DateTime _date = DateTime.Now;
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
        private string _processName;
        public string ProcessName
        {
            get { return _processName; }
            set { SetProperty(ref _processName, value); }
        }
        private string _checkItemGroupName;
        public string CheckItemGroupName
        {
            get { return _checkItemGroupName; }
            set { SetProperty(ref _checkItemGroupName, value); }
        }
        private string _ABNORMAL_CONDITION;
        public string ABNORMAL_CONDITION
        {
            get { return _ABNORMAL_CONDITION; }
            set { SetProperty(ref _ABNORMAL_CONDITION, value); }
        }
        private string _CHECKITEM_NAME;
        public string CHECKITEM_NAME
        {
            get { return _CHECKITEM_NAME; }
            set { SetProperty(ref _CHECKITEM_NAME, value); }
        }
        private string _checkItemName;
        public string CheckItemName
        {
            get { return _checkItemName; }
            set { SetProperty(ref _checkItemName, value); }
        }
        private string _isHenkatenCheckitem;
        public string isHenkatenCheckitem
        {
            get { return _isHenkatenCheckitem; }
            set { SetProperty(ref _isHenkatenCheckitem, value); }
        }
        private int _flowListHeight;
        public int FlowListHeight
        {
            get { return _flowListHeight; }
            set { SetProperty(ref _flowListHeight, value); }
        }
        private int _actualListHeight;
        public int ActualListHeight
        {
            get { return _actualListHeight; }
            set { SetProperty(ref _actualListHeight, value); }
        }
        private CheckItemModel _checkItemInfo;
        public CheckItemModel CheckItemInfo
        {
            get { return _checkItemInfo; }
            set { SetProperty(ref _checkItemInfo, value); }
        }
        private bool _isActualLabelVisible;
        public bool IsActualLabelVisible
        {
            get { return _isActualLabelVisible; }
            set { SetProperty(ref _isActualLabelVisible, value); }
        }
        private int _entryCount;
        public int EntryCount
        {
            get { return _entryCount; }
            set { SetProperty(ref _entryCount, value); }
        }
        private bool _IsNoData;
        public bool IsNoData
        {
            get { return _IsNoData; }
            set { SetProperty(ref _IsNoData, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private bool _floatingVisibility;
        public bool FloatingVisibility
        {
            get { return _floatingVisibility; }
            set { SetProperty(ref _floatingVisibility, value); }
        }
        private bool _isAreaDefect;
        public bool IsAreaDefect
        {
            get { return _isAreaDefect; }
            set { SetProperty(ref _isAreaDefect, value); }
        }
        private decimal _PK_ID_CHECKITEM;
        public decimal PK_ID_CHECKITEM
        {
            get { return _PK_ID_CHECKITEM; }
            set { SetProperty(ref _PK_ID_CHECKITEM, value); }
        }
        private decimal _PK_ID_AREA;
        public decimal PK_ID_AREA
        {
            get { return _PK_ID_AREA; }
            set { SetProperty(ref _PK_ID_AREA, value); }
        }
        private decimal _PK_ID_PROBLEM_SOURCE;
        public decimal PK_ID_PROBLEM_SOURCE
        {
            get { return _PK_ID_PROBLEM_SOURCE; }
            set { SetProperty(ref _PK_ID_PROBLEM_SOURCE, value); }
        }
        private bool _IsHenkaten;
        public bool IsHenkaten
        {
            get { return _IsHenkaten; }
            set { SetProperty(ref _IsHenkaten, value); }
        }
        private bool _IsCheckitem;
        public bool IsCheckitem
        {
            get { return _IsCheckitem; }
            set { SetProperty(ref _IsCheckitem, value); }
        }

        private ObservableCollection<CriticalCheckitemModel> _passedList;
        public ObservableCollection<CriticalCheckitemModel> PassedList
        {
            get { return _passedList; }
            set { SetProperty(ref _passedList, value); }
        }

        public TB_M_PENDING_SELECTED pendingSelected;
        public decimal SelectedAreaID { get; set; }

        #endregion
        #region Commands
        public ICommand Ab_Con_TappedCommand { get; }
        public ICommand OkAreaScreenCommand { get; }
        public ICommand OkCheckScreenCommand { get; }
        public ICommand InspecCompleteCommand { get; }
        public ICommand ActualValueTypedCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand ActualValueFocusedCommand { get; set; }

        #endregion
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralAppViewmodel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        public GeneralAppViewmodel(INavigationService navigationService, IVDEMServices vDEMServices) : base(navigationService)
        {
            EntryCount = GlobalSettings.Instance.GlobalVehicleEntry;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            UserName = GlobalSettings.Instance.GlobalUserID;
            CanExecute = true;
            if (string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalManualCode) || GlobalSettings.Instance.GlobalManualCode.Trim() == "#")
            {
                VehicleNumber = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + " - ";
            }
            else
            {
                VehicleNumber = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + GlobalSettings.Instance.GlobalManualCode + " - ";
            }
            ProcessName = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            GeneralAppList = new ObservableCollection<General_AssemblyModel>();
            Ab_Con_TappedCommand = new Command<General_AssemblyModel>(Ab_Con_TappedAction);
            OkCheckScreenCommand = new DelegateCommand(OkCheckScreenAction).ObservesCanExecute(() => CanExecute);
            OkAreaScreenCommand = new DelegateCommand(OkAreaScreenAction).ObservesCanExecute(() => CanExecute);
            ActualValueTypedCommand = new Command<General_AssemblyModel>(ActualValueTypedAction);
            InspecCompleteCommand = new DelegateCommand(InspecCompleteAction).ObservesCanExecute(() => CanExecute);
            HomeCommand = new DelegateCommand(async () => await HomeCommandAction()).ObservesCanExecute(() => CanExecute);
            ActualValueFocusedCommand = new DelegateCommand(ActualValueFocusedAction);
        }
        #region Methods

        /// <summary>
        /// Called when [navigated to].
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            try
            {
                Console.WriteLine("On Start GeneralAppVM OnNavigatedTo");
                UserDialogs.Instance.ShowLoading();
                problemSourceId = parameters.GetValue<decimal>("problemSourceId");

                if (parameters.ContainsKey("checkItemInfo"))
                {
                    IsHenkaten = false;
                    IsCheckitem = true;
                    var itemName = parameters["checkItemInfo"] as string;
                    CheckItemName = itemName.ToUpper();
                }

                if (parameters.ContainsKey("ItemDetails"))
                {
                    IsHenkaten = false;
                    IsCheckitem = true;
                    var details = parameters["ItemDetails"] as CheckItemModel;
                    CheckItemGroupName = "ABNORMAL CONDITION";
                    SelectedAreaID = details.areaId;

                    List<TB_M_PENDING_ABNORMAL_CONDITIONS> aBProblemSource = null;
                    if (problemSourceId > 0)
                    {
                        aBProblemSource = App.Database
                            .GetAbnormalConditionById(details.CheckItemId, problemSourceId)
                            .ToList();
                    }

                    // Fetch abnormal conditions
                    List<VDEM.Mobile.Database.TB_M_CHKITEM_GR_ABNORML_CON_MAP> abnormalConditions =
                        App.Database.GetAbnormalConditions(details.CheckItemId, aBProblemSource);



                    foreach (var i in abnormalConditions)
                    {
                        var condition = new General_AssemblyModel
                        {
                            areaId = details.areaId,
                            CheckItemId = details.CheckItemId,
                            Ab_con_Id = i.PK_ID,
                            Ab_Con_Name = App.Database.GetAbnormalCon_Names(i.PK_ID_ABNORMAL_CONDITION)?.ToUpper(),
                            MinValue = i.MIN_TOLERANCE_VALUE,
                            MaxValue = i.MAX_TOLERANCE_VALUE,
                            IsActualValue = i.IS_QUANTIFY_STANDARD ?? false
                        };

                        if (!string.IsNullOrWhiteSpace(condition.Ab_Con_Name))
                            GeneralAppList.Add(condition);
                    }

                    Init();
                }


                if (parameters.ContainsKey("Checkitem"))
                {
                    IsHenkaten = true;
                    IsCheckitem = false;
                    CheckItemGroupName = "ABNORMAL CONDITION";
                    GlobalSettings.Instance.GlobalSpecList = new ObservableCollection<SpecMainModel>();
                    PK_ID_CHECKITEM = parameters.GetValue<decimal>("PK_ID_CHECKITEM");
                    PK_ID_PROBLEM_SOURCE = parameters.GetValue<decimal>("PK_ID_PROBLEM_SOURCE");
                    PK_ID_AREA = parameters.GetValue<decimal>("PK_ID_AREA");
                    CheckItemName = parameters.GetValue<string>("CHECKITEM_NAME");
                    isHenkatenCheckitem = parameters.GetValue<string>("Checkitem");
                    henkatenId = parameters.GetValue<decimal>("HenkatenId");
                    PassedList = parameters.GetValue<ObservableCollection<CriticalCheckitemModel>>("SelectedItem");
                    pendingSelected = App.Database.GetPendingSelectedData();



                    var criticalCheckItems = App.Database.GetAbnormalCondition(PK_ID_CHECKITEM, PK_ID_PROBLEM_SOURCE);
                    var criticalCheckItemIds = criticalCheckItems.Select(item => item.PK_ID_ABNORMAL_CONDITION);
                    var criticalAbnormalCondition = App.Database.GetAbnormalConditionTolerance(PK_ID_CHECKITEM, criticalCheckItemIds);


                    // Map ABNORMAL_CONDITION into General_AssemblyModel
                    GeneralAppList.Clear();
                    if (GeneralListWOValue == null)
                        GeneralListWOValue = new ObservableCollection<General_AssemblyModel>();

                    GeneralListWOValue.Clear();

                    foreach (var item in criticalAbnormalCondition)
                    {
                        var condition = new General_AssemblyModel
                        {
                            // Ab_Con_Name = item.ABNORMAL_CONDITION?.ToUpper(),
                            areaId = PK_ID_AREA,
                            CheckItemId = item.PK_ID_INSP_CHEKITEM,
                            Ab_con_Id = item.PK_ID,
                            Ab_Con_Name = App.Database.GetAbnormalCon_Names(item.PK_ID_ABNORMAL_CONDITION)?.ToUpper(),
                            MinValue = item.MIN_TOLERANCE_VALUE,
                            MaxValue = item.MAX_TOLERANCE_VALUE,
                            IsActualValue = (bool)item.IS_QUANTIFY_STANDARD
                        };


                        if (!string.IsNullOrWhiteSpace(condition.Ab_Con_Name))
                            GeneralAppList.Add(condition);
                    }

                    Init(); // Initialize with the new data
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Abnormal Condition: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
                Console.WriteLine("On End GeneralAppVM OnNavigatedTo");
            }
        }

        /// <summary>
        /// Initialize.
        /// </summary>
        public void Init()
        {
            Console.WriteLine("On Start GeneralAppVM Init");
            GeneralListWithValue = new ObservableCollection<General_AssemblyModel>();
            if (GeneralListWOValue == null) GeneralListWOValue = new ObservableCollection<General_AssemblyModel>();

            var getExistingDefects = App.Database.GetAll_AreaInspecDefects();
            if (getExistingDefects.Count > 0)
            {
                IsAreaDefect = true;

                foreach (var i in GeneralAppList)
                {
                    var data = getExistingDefects
                        .FirstOrDefault(x => x.PK_ID_CHEKITEM_GR_ABR_CON == i.Ab_con_Id && x.PK_ID_AREA == i.areaId);

                    if (data != null)
                    {
                        i.ItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                        i.Ab_Con_ActualValue = data.ACTUAL_VALUE;
                    }
                }
            }

            GeneralAppList.ToList().ForEach(x =>
            {
                if (x.IsActualValue)
                    GeneralListWithValue.Add(x);
                else
                    GeneralListWOValue.Add(x);
            });

            ActualListHeight = GeneralListWithValue.Count * 65;
            FlowListHeight = GeneralListWOValue.Count > 2
                ? (Convert.ToInt32(Math.Ceiling(GeneralListWOValue.Count / 2f)) * 65)
                : GeneralListWOValue.Count * 65;

            IsActualLabelVisible = GeneralListWithValue.Count > 0;
            IsNoData = GeneralAppList.Count == 0;
            FloatingVisibility = GeneralListWithValue.Count() + GeneralListWOValue.Count() / 2 >= 5;
            Console.WriteLine("On End GeneralAppVM Init");
        }

        public void ActualValueFocusedAction()
        {
            FloatingVisibility = false;
        }
        /// <summary>
        /// Abnormal condition tapped action.
        /// </summary>
        /// <param name="selectedItem">The selected item.</param>
        private void Ab_Con_TappedAction(General_AssemblyModel selectedItem)
        {
            Console.WriteLine("On Start GeneralAppVM Ab_Con_TappedAction");
            try
            {
                UserDialogs.Instance.ShowLoading();
                if (selectedItem.IsActualValue)
                {
                    if (string.IsNullOrEmpty(selectedItem.Ab_Con_ActualValue))
                    {
                        if (selectedItem.ItemBgColor == Color.FromHex("#e3e4e8"))
                            selectedItem.ItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                        else
                            selectedItem.ItemBgColor = Color.FromHex("#e3e4e8");
                    }
                    else
                        ActualValueTypedAction(selectedItem);
                }
                else
                {
                    if (selectedItem.ItemBgColor == Color.FromHex("#e3e4e8"))
                        selectedItem.ItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                    else
                        selectedItem.ItemBgColor = Color.FromHex("#e3e4e8");
                }


            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Abnormal Condition: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
            Console.WriteLine("On End GeneralAppVM Ab_Con_TappedAction");
        }
        /// <summary>
        /// Navigate to check screen on click of ok.
        /// </summary>
        private async void OkCheckScreenAction()
        {
            try
            {
                Console.WriteLine("On Start GeneralAppVM OkCheckScreenAction");
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    if (GeneralAppList.Count > 0) SaveDefects();
                    if (isHenkatenCheckitem != null)
                    {
                        var np = new NavigationParameters
                            {
                        {"CheckitemList",PassedList },
                        { "HenkatenId", henkatenId },
                        {"HenkatenPage","HenkatenPage"}
                            };

                        await NavigationService.GoBackAsync(np);

                    }
                    else
                    {
                        await NavigationService.GoBackAsync();
                    }

                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Abnormal Condition: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
            Console.WriteLine("On End GeneralAppVM OkCheckScreenAction");
        }
        /// <summary>
        /// Navigate to area screen on click of Ok action.
        /// </summary>
        private async void OkAreaScreenAction()
        {
            Console.WriteLine("On Start GeneralAppVM OkAreaScreenAction");
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    if (GeneralAppList.Count > 0) SaveDefects();
                    await NavigationService.NavigateAsync("../../");
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Abnormal Condition: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
                Console.WriteLine("On End GeneralAppVM OkAreaScreenAction");
            }
        }
        /// <summary>
        /// Inspection complete action.
        /// </summary>
        private async void InspecCompleteAction()
        {
            Console.WriteLine("On Start GeneralAppVM InspecCompleteAction");
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    GlobalSettings.Instance.IsAreaInspecCompleted = true;

                    if ((GlobalSettings.Instance.IsSpecInspecCompleted || GlobalSettings.Instance.GlobalSpecList.Count == 0) && ((!GlobalSettings.Instance.IsPendingInspectionMain) || (GlobalSettings.Instance.IsPendingInspectionMain &&
                        pendingSelected?.DECLARATION_TYPE != 8 && pendingSelected?.DECLARATION_TYPE != 6 && pendingSelected?.DECLARATION_TYPE != 11)))
                    {
                        // Save defects if there are any
                        if (GeneralAppList.Count > 0) SaveDefects();

                        var MainSpecList = GlobalSettings.Instance.GlobalSpecList;
                        // Spec saves
                        var defectList = new List<SpecMainModel>();
                        foreach (var spec in MainSpecList)
                        {
                            if ((spec.SelectedItem != spec.StandardItem && spec.SelectedItem != 0) || spec.IS_FAMILY_DEFECT)
                            {
                                defectList.Add(spec);
                            }
                        }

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
                        // Henkaten Check item logic (new concept)
                        var criticalCheckItems = App.Database.GetCriticalCheckItems();
                        if ((criticalCheckItems == null || criticalCheckItems.Count <= 0) || pendingSelected?.PK_ID_SPEC_CHECK_ITEM == 0)
                        {
                            // Call API for critical check items if the list is empty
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

                                    bool isSameArea = checkitemList.Any(x => x.PK_ID_AREA == SelectedAreaID);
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
                                // Navigate to VehicleInspectionCheckPage if no response
                                await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                            }
                        }
                    }
                    else
                    {
                        // Continue existing flow if not completed
                        if (GeneralAppList.Count > 0) SaveDefects();
                        var np = new NavigationParameters();
                        np.Add("FromCompleteInspection", true);
                        if (GlobalSettings.Instance.IsPendingInspectionMain)
                        {
                            await NavigationService.NavigateAsync("VehicleInspectionCheckPage", np);
                        }
                        else
                        {
                            await NavigationService.NavigateAsync("../../", np);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Abnormal Condition: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
                Console.WriteLine("On Start End InspecCompleteAction");
            }
        }

        /// <summary>
        /// Saves the defects to local db.
        /// </summary>
        public void SaveDefects()
        {
            Console.WriteLine("On Start GeneralAppVM SaveDefects");
            var NGWithValue = GeneralListWithValue.Where(x => x.ItemBgColor == Color.FromHex(StringResource.DefectHighlight)).ToList();
            var NGWOValue = GeneralListWOValue.Where(x => x.ItemBgColor == Color.FromHex(StringResource.DefectHighlight)).ToList();
            var existingAreaDefects = App.Database.GetAll_AreaInspecDefects().Where(x => x.PK_ID_AREA == GeneralAppList[0].areaId).Select(x => x.PK_ID_CHEKITEM_GR_ABR_CON).ToList();
            NGWithValue.ForEach(x => App.Database.SaveAreaInspec(x));
            NGWOValue.ForEach(x => { if (!existingAreaDefects.Contains(x.Ab_con_Id)) App.Database.SaveAreaInspec(x); });

            var OKWithValue = GeneralListWithValue.Where(x => x.ItemBgColor != Color.FromHex(StringResource.DefectHighlight)).ToList();
            var OKWOValue = GeneralListWOValue.Where(x => x.ItemBgColor != Color.FromHex(StringResource.DefectHighlight)).ToList();
            if (existingAreaDefects.Count > 0)
            {
                OKWithValue.ForEach(x => { if (existingAreaDefects.Contains(x.Ab_con_Id)) App.Database.Delete_AreaInspecDefect_BasedOnConditionId(x.areaId, x.Ab_con_Id); });
                OKWOValue.ForEach(x => { if (existingAreaDefects.Contains(x.Ab_con_Id)) App.Database.Delete_AreaInspecDefect_BasedOnConditionId(x.areaId, x.Ab_con_Id); });
            }
            Console.WriteLine("On End GeneralAppVM SaveDefects");
        }
        /// <summary>
        /// Actual value typed action.
        /// </summary>
        /// <param name="parameter">The parameter.</param>
        private void ActualValueTypedAction(General_AssemblyModel parameter)
        {
            try
            {
                if (parameter != null)
                {
                    FloatingVisibility = GeneralListWithValue.Count() + GeneralListWOValue.Count() / 2 >= 5;
                    if (!string.IsNullOrEmpty(parameter.Ab_Con_ActualValue))
                    {
                        decimal d;
                        var isDigit = parameter.Ab_Con_ActualValue.ToCharArray().All(x => char.IsDigit(x));
                        if (!isDigit)
                        {
                            if (!decimal.TryParse(parameter.Ab_Con_ActualValue, out d))
                                parameter.ItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                            else if (((Convert.ToDecimal(parameter.Ab_Con_ActualValue) >= parameter.MinValue) && (Convert.ToDecimal(parameter.Ab_Con_ActualValue) <= parameter.MaxValue)))
                            {
                                parameter.ItemBgColor = Color.FromHex("#e3e4e8");
                            }
                            else
                                parameter.ItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                        }
                        else if (((Convert.ToDecimal(parameter.Ab_Con_ActualValue) >= parameter.MinValue) && (Convert.ToDecimal(parameter.Ab_Con_ActualValue) <= parameter.MaxValue)))
                        {
                            parameter.ItemBgColor = Color.FromHex("#e3e4e8");
                        }
                        else
                            parameter.ItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                    }
                    else
                    {
                        parameter.ItemBgColor = Color.FromHex("#e3e4e8");
                    }
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Abnormal Condition: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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
                GlobalSettings.Instance.IsHenkatenSkipped = false;
                App.Database.DeleteCheckitem();
                GlobalSettings.Instance.GlobalSpecList = null;
                GlobalSettings.Instance.IsSpecInspecCompleted = false;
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
                else
                {
                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage");

                }                 //To vehicle summary
            }
        }
        #endregion

    }
}
