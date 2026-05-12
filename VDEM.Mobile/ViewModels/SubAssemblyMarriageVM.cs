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
using VDEM.Lib.Interface.RepairDefectDetails;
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
using Xamarin.Forms.Internals;
using static Android.Util.EventLogTags;

namespace VDEM.Mobile.ViewModels
{
    public class SubAssemblyMarriageVM : ViewModelBase
    {
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vdemServices { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand SpecGALCTappedCommand { get; }
        public ICommand SpecGALCOkCommand { get; }
        public ICommand SpecCancelCommand { get; }
        public ICommand SpecConfirmCommand { get; }
        public ICommand SpecLeftArrowCommand { get; set; }
        public ICommand SpecRightArrowCommand { get; set; }
        public ICommand SpecDraggedCommand { get; set; }
        public ICommand SpecExitCommand { get; }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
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
        private int _entryCount;
        public int EntryCount
        {
            get { return _entryCount; }
            set { SetProperty(ref _entryCount, value); }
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
        public string _frameEngineBackgroundColor;
        public string FrameEngineBackgroundColor
        {
            get { return _frameEngineBackgroundColor; }
            set { SetProperty(ref _frameEngineBackgroundColor, value); }
        }
        private ImageSource _frameEngineImage;
        public ImageSource FrameEngineImage
        {
            get { return _frameEngineImage; }
            set { SetProperty(ref _frameEngineImage, value); }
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
        private string _placeHolderValue;
        public string PlaceHolderValue
        {
            get { return _placeHolderValue; }
            set { SetProperty(ref _placeHolderValue, value); }
        }
        private bool _vinmsOkVisible;
        public bool VinmsOkVisible
        {
            get { return _vinmsOkVisible; }
            set { SetProperty(ref _vinmsOkVisible, value); }
        }
        private string _entryFieldValue;
        public string EntryFieldValue
        {
            get { return _entryFieldValue; }
            set { SetProperty(ref _entryFieldValue, value); }
        }
        private string _specInspecCompleteButton;
        public string SpecInspecCompleteButton
        {
            get { return _specInspecCompleteButton; }
            set { SetProperty(ref _specInspecCompleteButton, value); }
        }
        private bool _isPreviousIconVisible;
        public bool IsPreviousIconVisible
        {
            get { return _isPreviousIconVisible; }
            set { SetProperty(ref _isPreviousIconVisible, value); }
        }
        private bool _isSubmitVisible;
        public bool IsSubmitVisible
        {
            get { return _isSubmitVisible; }
            set { SetProperty(ref _isSubmitVisible, value); }
        }
        private bool _isExitVisible;
        public bool IsExitVisible
        {
            get { return _isExitVisible; }
            set { SetProperty(ref _isExitVisible, value); }
        }
        private bool _isPending;
        public bool IsPending
        {
            get { return _isPending; }
            set { SetProperty(ref _isPending, value); }
        }

        private string _sliderColor;
        public string SliderColor
        {
            get { return _sliderColor; }
            set { SetProperty(ref _sliderColor, value); }
        }
        private int _specListCount;
        public int SpecListCount
        {
            get { return _specListCount; }
            set { SetProperty(ref _specListCount, value); }
        }
        private int _specSlider;
        public int SpecSlider
        {
            get { return _specSlider; }
            set { SetProperty(ref _specSlider, value); }
        }
        private double _specProgress;
        public double SpecProgress
        {
            get { return _specProgress; }
            set { SetProperty(ref _specProgress, value); }
        }
        private int _currentSpecId;
        public int CurrentSpecId
        {
            get { return _currentSpecId; }
            set { SetProperty(ref _currentSpecId, value); }
        }
        private bool _defDescVisible;
        public bool DefDescVisible
        {
            get { return _defDescVisible; }
            set { SetProperty(ref _defDescVisible, value); }
        }
        private bool _isPreviousEnabled;
        public bool IsPreviousEnabled
        {
            get { return _isPreviousEnabled; }
            set { SetProperty(ref _isPreviousEnabled, value); }
        }
        private ObservableCollection<SubAssyMarriageModel> _subAssyPartList;
        public ObservableCollection<SubAssyMarriageModel> SubAssyPartList
        {
            get { return _subAssyPartList; }
            set { SetProperty(ref _subAssyPartList, value); }
        }
        private int _repairIndex;
        public int RepairIndex
        {
            get { return _repairIndex; }
            set { SetProperty(ref _repairIndex, value); }
        }
        private string _description;
        public string RepairDescription
        {
            get { return _description; }
            set { SetProperty(ref _description, value); }
        }
        private double _pk_id_veh_defect_h;
        public double PK_ID_VEH_DEFECT_H
        {
            get { return _pk_id_veh_defect_h; }
            set { SetProperty(ref _pk_id_veh_defect_h, value); }
        }
        private List<TB_M_REPAIR_STATUS> _repairList;
        public List<TB_M_REPAIR_STATUS> RepairList
        {
            get { return _repairList; }
            set { SetProperty(ref _repairList, value); }
        }
        private double _PK_ID_VEHICLE;
        public double PK_ID_VEHICLE
        {
            get { return _PK_ID_VEHICLE; }
            set { SetProperty(ref _PK_ID_VEHICLE, value); }
        }
        private int _PK_ID_SUB_ASSY_PART;
        public int PK_ID_SUB_ASSY_PART
        {
            get { return _PK_ID_SUB_ASSY_PART; }
            set { SetProperty(ref _PK_ID_SUB_ASSY_PART, value); }
        }
        private List<SubAssyMarriageDefectDetails> _SubAssyMarriageDefectDetails;
        public List<SubAssyMarriageDefectDetails> SubAssyMarriageDefectDetails
        {
            get { return _SubAssyMarriageDefectDetails; }
            set { SetProperty(ref _SubAssyMarriageDefectDetails, value); }
        }
        private string _vin;
        public string VIN
        {
            get { return _vin; }
            set { SetProperty(ref _vin, value); }
        }
        private decimal _PK_ID_PROCESS;
        public decimal PK_ID_PROCESS
        {
            get { return _PK_ID_PROCESS; }
            set { SetProperty(ref _PK_ID_PROCESS, value); }
        }
        private bool _isConfirmButtonEnabled;
        public bool IsConfirmButtonEnabled
        {
            get { return _isConfirmButtonEnabled; }
            set { SetProperty(ref _isConfirmButtonEnabled, value); }
        }
        private bool _isMrgDefect;
        public bool IsMrgDefect
        {
            get { return _isMrgDefect; }
            set { SetProperty(ref _isMrgDefect, value); }
        }

        public event Action RequestFocus;
        public SubAssemblyMarriageVM(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            CanExecute = true;
            _pageDialogService = pageDialogService;
            _vdemServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            UserName = GlobalSettings.Instance.GlobalUserID;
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

            FrameEngineBackgroundColor = "#A9A9A9";
            EnteredValue = string.Empty;
            IsPreviousIconVisible = false;
            SliderColor = "#FFFFFF";
            SpecListCount = 1;
            SpecSlider = 0;
            CurrentSpecId = 0;
            SpecInspecCompleteButton = "Skip";
            SpecGALCTappedCommand = new Command<TextChangedEventArgs>((x) => SpecGALCTappedAction(x));
            SpecGALCOkCommand = new Command(SpecOkTappedAction);
            SpecCancelCommand = new Command(SpecCancelAction);
            IsConfirmButtonEnabled = true;
            SpecConfirmCommand = new DelegateCommand(async () => await SpecConfirmAction()).ObservesCanExecute(() => IsConfirmButtonEnabled); ;
            SpecLeftArrowCommand = new Command(SpecPreviousAction);
            HomeCommand = new DelegateCommand(async () => await HomeCommandAction()).ObservesCanExecute(() => CanExecute);
            SpecDraggedCommand = new Command(SpecDraggedAction);
            SpecExitCommand = new Command(SpecExitAction);
            SpecRightArrowCommand = new Command(SpecNextAction);
            App.Database.GetPr_Sfx_ClrId();
            RepairList = App.Database.Get_REPAIR_LIST();
            IsExitVisible = true;
            IsSubmitVisible = false;
            IsConfirmButtonEnabled = false;
            

        }

        private async Task FetchMarriageItems(bool isMarriageCompleted, List<int> subAsyPartId)
        {
            try
            {

                SubAssyPartList = new ObservableCollection<SubAssyMarriageModel>();
                List<TB_M_SUB_ASSEMBLY_PART_MASTER> subassypart = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
                if (isMarriageCompleted && subAsyPartId != null && subAsyPartId.Count > 0)
                {
                    foreach (var id in subAsyPartId)
                    {
                        var subassy = App.Database.GetMarriageItemsBasedonId(id, PK_ID_PROCESS);
                        if (subassy != null)
                        {
                            subassypart.Add(subassy);
                        }

                    }
                    subassypart = subassypart.OrderBy(x => x.MARRIAGE_DISPLAY_ORDER).ToList();
                }
                else
                {
                    subassypart = App.Database.GetMarriageItems();
                }

                foreach (var item in subassypart)
                {
                    SubAssyPartList.Add(new SubAssyMarriageModel
                    {
                        SubAssyPartName = item.SUB_ASSEMBLY_PART_NAME,
                        SubAssyPartSeq = Convert.ToString(item.MARRIAGE_DISPLAY_ORDER),
                        SUFFIX_FROM = item.SUFFIX_FROM,
                        SUFFIX_TO = item.SUFFIX_TO,
                        COLOR_FROM = item.COLOR_FROM,
                        COLOR_TO = item.COLOR_TO,
                        QRCODE_LENGTH = item.QRCODE_LENGTH,
                        SubAssyPartImage = DependencyService.Get<IAccessFileService>().RetriveFile(item.PHOTO_PATH) == null ? "Empty_Image.png" : DependencyService.Get<IAccessFileService>().RetriveFile(item.PHOTO_PATH),
                        PK_ID_LINE = item.PK_ID_LINE,
                        IS_COLOR_REQUIRED = App.Database.IsColorRequired(item.PK_ID_LINE),
                        SUB_ASSY_FROM = item.SUBASSPARTNO_FROM,
                        SUB_ASSY_TO = item.SUBASSPARTNO_TO,
                        PK_ID_SUB_ASSY_MASTER = item.PK_ID,
                        KATASHIKI_FROM = item.KATASHIKI_FROM,
                        KATASHIKI_TO = item.KATASHIKI_TO,
                        SUB_ASSY_PART_LENGTH = (item.SUBASSPARTNO_TO - item.SUBASSPARTNO_FROM)+1


                    });
                }
                if (SubAssyPartList.Count > 0)
                {
                    var completedSpec = SubAssyPartList.Where(x => x.SelectedItem != 0).ToList().Count;
                    CurrentSpecNo = SubAssyPartList[CurrentSpecId].SubAssyPartSeq + ") ";
                    CurrentSpecName = SubAssyPartList[CurrentSpecId].SubAssyPartName;
                    FrameEngineImage = SubAssyPartList[CurrentSpecId].SubAssyPartImage;
                    PlaceHolderValue = "SCAN " + SubAssyPartList[CurrentSpecId].SubAssyPartName;
                    SpecProgress = SubAssyPartList[SubAssyPartList.Count - 1].SelectedItem != 0 ? 100 : (float)completedSpec / SubAssyPartList.Count;
                    SpecListCount = SubAssyPartList.Count > 1 ? SubAssyPartList.Count - 1 : 1;
                }
                else
                {
                    await NavigationService.NavigateAsync("CheckListPage");
                }

            }
            catch (Exception ex)
            {

            }
        }

        public void SpecDraggedAction()
        {
            try
            {

                CurrentSpecId = SpecSlider;

                FrameEngineBackgroundColor = SubAssyPartList[CurrentSpecId].SliderColor;
                DefDescription = SubAssyPartList[CurrentSpecId].DefectDescrip;
                DefDescVisible = SubAssyPartList[CurrentSpecId].DefectDescripVisibility;
                CurrentSpecNo = SubAssyPartList[CurrentSpecId].SubAssyPartSeq + ") ";
                CurrentSpecName = SubAssyPartList[CurrentSpecId].SubAssyPartName;
                PlaceHolderValue = "SCAN " + SubAssyPartList[CurrentSpecId].SubAssyPartName;
                FrameEngineImage = SubAssyPartList[CurrentSpecId].SubAssyPartImage;

                if (CurrentSpecId == 0)
                {
                    SliderColor = "#FFFFFF";
                    IsPreviousIconVisible = false;
                }
                else
                {

                    SliderColor = SubAssyPartList[CurrentSpecId - 1].SliderColor;
                    IsPreviousIconVisible = true;

                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Spec Item: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        public void SpecNextAction()
        {
            try
            {
                var completedSpecList = SubAssyPartList.Where(x => x.SelectedItem != 0).ToList();
                var completedSpec = completedSpecList.Select(x => x.SubAssyPartName).ToList().Count;
                if (completedSpecList.Count > 0)
                {
                    IsMrgDefect = completedSpecList.Where(x => x.SelectedItem < 0 && !string.IsNullOrWhiteSpace(x.DefectDescrip)).ToList().Count > 0;
                }

                if (CurrentSpecId < SubAssyPartList.Count - 1)
                {
                    IsPreviousEnabled = true;
                    CurrentSpecId += 1;
                }
                FrameEngineBackgroundColor = SubAssyPartList[CurrentSpecId].SliderColor;
                DefDescription = SubAssyPartList[CurrentSpecId].DefectDescrip;
                DefDescVisible = SubAssyPartList[CurrentSpecId].DefectDescripVisibility;
                CurrentSpecNo = SubAssyPartList[CurrentSpecId].SubAssyPartSeq + ") ";
                PlaceHolderValue = "SCAN " + SubAssyPartList[CurrentSpecId].SubAssyPartName;
                CurrentSpecName = SubAssyPartList[CurrentSpecId].SubAssyPartName;
                PlaceHolderValue = "SCAN " + SubAssyPartList[CurrentSpecId].SubAssyPartName;
                FrameEngineImage = SubAssyPartList[CurrentSpecId].SubAssyPartImage;
                if (CurrentSpecId == 0)
                {
                    SliderColor = "#FFFFFF";
                    IsPreviousIconVisible = false;
                }
                else
                {
                    SliderColor = SubAssyPartList.Count > 1 ? (CurrentSpecId == 0 ? "#FFFFFF" : SubAssyPartList[CurrentSpecId - 1].SliderColor) : SubAssyPartList[CurrentSpecId].SliderColor;
                    IsPreviousIconVisible = true;

                }

                //SliderColor = MainSpecList.Count > 1 ? ((MainSpecList[CurrentSpecId].SliderColor == "#A9A9A9" && MainSpecList[CurrentSpecId - 1].SliderColor != "#A9A9A9") ? MainSpecList[CurrentSpecId - 1].SliderColor : MainSpecList[CurrentSpecId].SliderColor) : MainSpecList[CurrentSpecId].SliderColor;
                GlobalSettings.Instance.sliderNotDragged = true;
                SpecSlider = CurrentSpecId;

                //if (SpecProgress == 1 || MainSpecList.Where(x => (x.SelectedItem == 0&&x.IS_SPEC_DEFECT)).ToList().Count + completedSpecList.Count == MainSpecList.Count)
                if (SubAssyPartList.All(x => x.SelectedItem != 0))
                {
                    SpecInspecCompleteButton = "Complete Inspection(Docking)";
                }
                IsPreviousEnabled = false;
                RequestFocus?.Invoke();

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Spec Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }
        public async void SpecPendingReason(bool proceed, int reasonId)
        {
            if (proceed && reasonId > 0)
            {
                SubAssyPartList.ForEach(x => x.SpecReason = reasonId);
                foreach (var item in SubAssyPartList)
                {
                    if (item.SelectedItem == 0)
                    {
                        App.Database.SaveMarriage_SpecPending(item.PK_ID_SUB_ASSY_MASTER, item.SpecReason);
                    }
                    else
                    {
                        App.Database.SaveMarriageDefects(item);

                    }
                }
                if (GlobalSettings.Instance.IsPendingInspectionMain && IsPending)
                {
                    await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                }
                else
                {
                    await NavigationService.NavigateAsync("CheckListPage");

                }
            }
        }

        public async void SpecExitAction()
        {
            try
            {
                if (GlobalSettings.Instance.IsPendingInspectionMain && IsPending)
                {
                    if (SpecInspecCompleteButton == "Skip")
                    {
                        var page = new PendingReasonPopupPage((x, y) => SpecPendingReason(x, y));
                        await PopupNavigation.Instance.PushAsync(page);


                    }
                    else
                    {
                        foreach (var item in SubAssyPartList)
                        {

                            {
                                App.Database.SaveMarriageDefects(item);

                            }
                        }
                        await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                        return;
                    }


                }

                else if (SpecInspecCompleteButton == "Skip")
                {
                    var page = new PendingReasonPopupPage((x, y) => SpecPendingReason(x, y));
                    await PopupNavigation.Instance.PushAsync(page);


                }
                else
                {
                    foreach (var item in SubAssyPartList)
                    {

                        {
                            App.Database.SaveMarriageDefects(item);

                        }
                    }
                    NavigationParameters np = new NavigationParameters();
                    np.Add("Docking", "Docking");
                    await NavigationService.NavigateAsync("CheckListPage", np);

                }
                if(GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.IsDefectSummary)
                {
                    var defectdetail = new List<TB_R_DEFECT_DETAILS>();
                    var defect = new PostDefectDetailsIP
                    {
                        shiftId = Convert.ToInt32(GlobalSettings.Instance.GlobalShiftID),
                        userId = GlobalSettings.Instance.GlobalUserID,
                        source = "Mobile",
                        deviceId = GlobalSettings.Instance.Device_ID,
                        pkIdVehicle = PK_ID_VEHICLE,
                        pkIdVehicleDefectH = PK_ID_VEH_DEFECT_H,
                        inLineRepairDecision = RepairList[RepairIndex - 1].REPAIR_LIST,
                        inLineRepairComment = RepairDescription,
                        VIN = VIN,
                       


                    };
                    var marriageDefects = App.Database.GetAll_MarriageDefects();
                    foreach (var item in marriageDefects)
                    {
                        var marriageDefectDetails = new SubAssyMarriageDefectDetails
                        {
                            subAssyPartID = Convert.ToInt32(item.PK_ID_SUB_ASSY_PART_MASTER),
                            defectDescription = item.DEFECT_DESCRIPTION,
                            SUB_ASSY_PART_NUM = item.SUB_ASSY_PART_NUMBER,
                        };
                        SubAssyMarriageDefectDetails.Add(marriageDefectDetails);

                    }
                    defect.SubAssyMarriageDefectDetails = SubAssyMarriageDefectDetails;
                    var response = await _vdemServices.PostRepairDefect(defect);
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
                        else
                        {
                            await _pageDialogService.DisplayAlertAsync("Submission failed", response.returnMessage, "OK");

                        }
                    }
                }
               

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Spec Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        public async Task HomeCommandAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    var page = new AbortActionPopup((x) => ConfirmAbort(x));
                    if(!PopupNavigation.Instance.PopupStack.Any())
                    {
                        await PopupNavigation.Instance.PushAsync(page);
                    }
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("HomeCommandAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }
        public void SpecPreviousAction()
        {
            try
            {
                if (CurrentSpecId != 0)
                {
                    CurrentSpecId -= 1;

                    DefDescription = SubAssyPartList[CurrentSpecId].DefectDescrip;
                    DefDescVisible = SubAssyPartList[CurrentSpecId].DefectDescripVisibility;
                    CurrentSpecNo = SubAssyPartList[CurrentSpecId].SubAssyPartSeq + ") ";
                    CurrentSpecName = SubAssyPartList[CurrentSpecId].SubAssyPartName;
                    PlaceHolderValue = "SCAN " + SubAssyPartList[CurrentSpecId].SubAssyPartName;
                    FrameEngineBackgroundColor = SubAssyPartList[CurrentSpecId].SliderColor;
                    FrameEngineImage = SubAssyPartList[CurrentSpecId].SubAssyPartImage;
                    SliderColor = SubAssyPartList.Count > 1 ? (SubAssyPartList[CurrentSpecId].DefectDescripVisibility == false ? "#FFFFFF" : SubAssyPartList[CurrentSpecId - 1].SliderColor) : SubAssyPartList[CurrentSpecId].SliderColor;
                    if (CurrentSpecId == 0)
                    {
                        IsPreviousIconVisible = false;
                    }
                    else
                    {
                        IsPreviousIconVisible = true;
                    }
                }
                if (CurrentSpecId == 0)
                {
                    IsPreviousEnabled = false;
                }
                GlobalSettings.Instance.sliderNotDragged = true;
                SpecSlider = CurrentSpecId;
                RequestFocus?.Invoke();

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Spec Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        private async void ConfirmAbort(bool proceed)
        {
            if (proceed)
            {
                App.Database.ClearAllDefects();
                App.Database.ClearPendingDefects();
                App.Database.DeleteDefects();
                App.Database.DeleteCheckitem();
             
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

                }               
            }
        }
        private void SpecGALCTappedAction(TextChangedEventArgs obj)
        {
            try
            {
                EntryFieldValue = obj.NewTextValue;
                if (!VinmsOkVisible)
                {
                    if (!string.IsNullOrEmpty(EntryFieldValue))
                    {
                        SpecItemTappedAction(SubAssyPartList[CurrentSpecId]);
                        DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();

                    }
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SpecGALCTappedAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }
        private void SpecOkTappedAction()
        {
            try
            {
                if (!string.IsNullOrEmpty(EnteredValue))
                {
                    EntryFieldValue = EnteredValue;
                    DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();
                    SpecItemTappedAction(SubAssyPartList[CurrentSpecId]);
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SpecOkTappedAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        } 
        private void SpecCancelAction()
        {
            try
            {
                App.Database.ClearAllDefects();
                GlobalSettings.Instance.GlobalSpecList = null;
                GlobalSettings.Instance.test = 0;
                GlobalSettings.Instance.IsSpecInspecCompleted = false;
                if(GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.IsDefectSummary)
                {
                    NavigationService.GoBackAsync();
                }
                else
                {
                    NavigationService.GoBackAsync();
                }
                

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SpecOkTappedAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        } 
        private async Task SpecConfirmAction()
        {
            try
            {
                if(IsConfirmButtonEnabled && !string.IsNullOrWhiteSpace(SubAssyPartList[0].SUB_ASSY_PART_NUMBER))
                {
                    
                    if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.IsDefectSummary)
                    {
                        UserDialogs.Instance.ShowLoading("Loading..");
                        var defectdetail = new List<TB_R_DEFECT_DETAILS>();
                        var defect = new PostDefectDetailsIP
                        {
                            shiftId = Convert.ToInt32(GlobalSettings.Instance.GlobalShiftID),
                            userId = GlobalSettings.Instance.GlobalUserID,
                            source = "Mobile",
                            deviceId = GlobalSettings.Instance.Device_ID,
                            pkIdVehicle = PK_ID_VEHICLE,
                            pkIdVehicleDefectH = PK_ID_VEH_DEFECT_H,
                            inLineRepairDecision = RepairList[RepairIndex - 1].REPAIR_LIST,
                            inLineRepairComment = RepairDescription,
                            processCode = GlobalSettings.Instance.DefectProcessCode,
                            VIN = VIN,


                        };
                        var marriageDefects = SubAssyPartList;
                        defect.SubAssyMarriageDefectDetails = new List<SubAssyMarriageDefectDetails>();
                        foreach (var i in marriageDefects)
                        {
                            var marrrgdefect = new SubAssyMarriageDefectDetails
                            {
                                subAssyPartID = Convert.ToInt32(i.PK_ID_SUB_ASSY_MASTER),
                                defectDescription = i.DefectDescrip,
                                SUB_ASSY_PART_NUM = i.SUB_ASSY_PART_NUMBER,
                            };
                            defect.SubAssyMarriageDefectDetails.Add(marrrgdefect);


                        }
                        var response = await _vdemServices.PostRepairDefect(defect);
                        UserDialogs.Instance.HideLoading();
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
                            else
                            {
                                await _pageDialogService.DisplayAlertAsync("Submission failed", response.returnMessage, "OK");

                            }
                        }
                    }
                    else
                    {
                        foreach (var item in SubAssyPartList)
                        {

                            {
                                App.Database.SaveMarriageDefects(item);

                            }
                        }
                        await NavigationService.NavigateAsync("VehicleInspectionCheckPage");

                    }
                }
                

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SpecOkTappedAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        public async void SpecItemTappedAction(SubAssyMarriageModel selectedItem)
        {
            bool IsValid = true;
            bool IsKatashikiValid = true;
            string suffix_cd = string.Empty;
            string Katashiki_CD = string.Empty;
            try
            {
                if (SubAssyPartList.Count > 0)
                {
                    TB_M_CONFIGURATION tB_M_CONFIGURATION = new TB_M_CONFIGURATION();
                    tB_M_CONFIGURATION = App.Database.Get_Configuration(GlobalSettings.Instance.GlobalPlantCode);
                    if (EntryFieldValue.Length > tB_M_CONFIGURATION.KATASHIKI_LENGTH)
                    {
                        Katashiki_CD = EntryFieldValue.Substring(0, tB_M_CONFIGURATION.KATASHIKI_LENGTH);
                        IsKatashikiValid = App.Database.ValidateKatashiki(Katashiki_CD);
                    }
                    else
                    {
                        IsKatashikiValid = false;
                    }
                   
                    
                    if ((IsKatashikiValid && EntryFieldValue.Length == SubAssyPartList[CurrentSpecId].QRCODE_LENGTH)||(EntryFieldValue.Length == SubAssyPartList[CurrentSpecId].SUB_ASSY_PART_LENGTH))
                    {
                        var suffix = Convert.ToInt32(SubAssyPartList[CurrentSpecId].SUFFIX_TO - SubAssyPartList[CurrentSpecId].SUFFIX_FROM + 1);

                        UserDialogs.Instance.ShowLoading("Loading..");
                        var validateSubAssyIP = new ValidateSubAssyMarriageIP { userId = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };
                        validateSubAssyIP.subAssyPartNum = (EntryFieldValue.Length == SubAssyPartList[CurrentSpecId].QRCODE_LENGTH) ? EntryFieldValue.Substring(Convert.ToInt32(SubAssyPartList[CurrentSpecId].SUB_ASSY_FROM - 1), Convert.ToInt32(SubAssyPartList[CurrentSpecId].SUB_ASSY_TO - SubAssyPartList[CurrentSpecId].SUB_ASSY_FROM + 1)) : EntryFieldValue;
                        validateSubAssyIP.VIN = GlobalSettings.Instance.GlobalVehicleVIN;
                        validateSubAssyIP.IsColorRequired = SubAssyPartList[CurrentSpecId].IS_COLOR_REQUIRED;
                        validateSubAssyIP.IsTwoCharacterSuffix  = suffix == 3 ? false : true;
                        validateSubAssyIP.partMasterId = Convert.ToInt32(SubAssyPartList[CurrentSpecId].PK_ID_SUB_ASSY_MASTER);
                        validateSubAssyIP.ScannedQRCode = EntryFieldValue;
                        var response = await _vdemServices.ValidateSubAssyMarriage(validateSubAssyIP);
                        UserDialogs.Instance.HideLoading();
                        if (response != null)
                        {
                            if (response.returnValue >= 0)
                            {
                                SubAssyPartList[CurrentSpecId].DefectDescrip = SubAssyPartList[CurrentSpecId].ENTERED_FIELD_VALUE;
                                SubAssyPartList[CurrentSpecId].DefectDescripVisibility = false;
                                DefDescription = SubAssyPartList[CurrentSpecId].DefectDescrip;
                                SubAssyPartList[CurrentSpecId].SelectedItem = 1;
                                SubAssyPartList[CurrentSpecId].SUB_ASSY_PART_NUMBER = validateSubAssyIP.subAssyPartNum;
                                FrameEngineBackgroundColor = SubAssyPartList[CurrentSpecId].SliderColor = StringResource.SpecHighlight.ToString();
                                IsValid = true;
                                EntryFieldValue = string.Empty;
                                EnteredValue = string.Empty;
                                SpecNextAction();
                                if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.IsDefectSummary || GlobalSettings.Instance.IsPendingInspectionMain)
                                {
                                    IsConfirmButtonEnabled = true;
                                }

                            }
                            else
                            {
                                if (response.returnValue < 0)
                                {

                                    var popup = new MarriageAlertPopup(NavigationService, response.returnMessage);

                                    popup.OnPopupClosed += async (s, res) =>
                                    {
                                        if (res == "DEFECT")
                                        {

                                            SubAssyPartList[CurrentSpecId].DefectDescrip = response.returnMessage;
                                            DefDescription = SubAssyPartList[CurrentSpecId].DefectDescrip;
                                            SubAssyPartList[CurrentSpecId].DefectDescripVisibility = true;
                                            SubAssyPartList[CurrentSpecId].SelectedItem = -1;
                                            SubAssyPartList[CurrentSpecId].SUB_ASSY_PART_NUMBER = string.Empty;
                                            FrameEngineBackgroundColor = SubAssyPartList[CurrentSpecId].SliderColor = StringResource.DefectHighlight.ToString();
                                            if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.IsDefectSummary || GlobalSettings.Instance.IsPendingInspectionMain)
                                            {
                                                IsConfirmButtonEnabled = false;
                                            }
                                            else
                                            {
                                                SpecNextAction();
                                            }
                                            EntryFieldValue = string.Empty;
                                            EnteredValue = string.Empty;

                                        }
                                        else
                                        {
                                            DefDescription = SubAssyPartList[CurrentSpecId].DefectDescrip;
                                            SubAssyPartList[CurrentSpecId].DefectDescripVisibility = false;
                                            SubAssyPartList[CurrentSpecId].SelectedItem = 0;
                                            DefDescVisible = false;
                                            SubAssyPartList[CurrentSpecId].DefectDescripVisibility = false;
                                            SubAssyPartList[CurrentSpecId].SelectedItem = 0;
                                            SubAssyPartList[CurrentSpecId].SUB_ASSY_PART_NUMBER = string.Empty;
                                            EntryFieldValue = string.Empty;
                                            EnteredValue = string.Empty;
                                            if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.IsDefectSummary || GlobalSettings.Instance.IsPendingInspectionMain)
                                            {
                                                IsConfirmButtonEnabled = false;
                                            }

                                        }
                                    };

                                    await PopupNavigation.Instance.PushAsync(popup);
                                }

                               

                            }
                        }
                        else
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                        }
                    }
                    else
                    {
                        decimal QRCODE_LENGTH = IsKatashikiValid ? SubAssyPartList[CurrentSpecId].QRCODE_LENGTH : SubAssyPartList[CurrentSpecId].SUB_ASSY_PART_LENGTH;
                        var popup = new MarriageAlertPopup(NavigationService, "Scanned QRCode length is not matching Standard value: " + QRCODE_LENGTH);

                        popup.OnPopupClosed += async (s, response) =>
                        {
                            if (response == "DEFECT")
                            {
                                
                                SubAssyPartList[CurrentSpecId].DefectDescrip = "Length Mismatch -> Entered QRCode length is not matching Standard value: " + QRCODE_LENGTH;
                                DefDescription = SubAssyPartList[CurrentSpecId].DefectDescrip;
                                SubAssyPartList[CurrentSpecId].DefectDescripVisibility = true;
                                SubAssyPartList[CurrentSpecId].SelectedItem = -1;
                                SubAssyPartList[CurrentSpecId].SUB_ASSY_PART_NUMBER = string.Empty;
                                FrameEngineBackgroundColor = SubAssyPartList[CurrentSpecId].SliderColor = StringResource.DefectHighlight.ToString();
                                if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.IsDefectSummary )
                                {
                                    IsConfirmButtonEnabled = false;
                                }
                                else
                                {
                                    SpecNextAction();
                                }
                                EntryFieldValue = string.Empty;
                                EnteredValue = string.Empty;

                            }
                            else
                            {
                                FrameEngineBackgroundColor = "#A9A9A9"; 
                                DefDescription = SubAssyPartList[CurrentSpecId].DefectDescrip;
                                DefDescVisible = false;
                                SubAssyPartList[CurrentSpecId].DefectDescripVisibility = false;
                                SubAssyPartList[CurrentSpecId].SelectedItem = 0;
                                SubAssyPartList[CurrentSpecId].SUB_ASSY_PART_NUMBER = string.Empty;
                                EntryFieldValue = string.Empty;
                                EnteredValue = string.Empty;
                                if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.IsDefectSummary)
                                {
                                    IsConfirmButtonEnabled = false;
                                }

                            }
                        };

                        await PopupNavigation.Instance.PushAsync(popup);
                        
                    }

                    


                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Spec Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        public override async void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            try
            {
                if (SubAssyPartList == null)
                {
                    if (parameters.ContainsKey("isMarriageProcessCompleted"))
                    {

                        var isMarriageCompleted = parameters.GetValue<bool>("isMarriageProcessCompleted");
                        var isDefectRepairScreen = parameters.GetValue<bool>("IsDefectRepairScreen");
                        if (parameters.ContainsKey("IsPending"))
                        {
                            IsPending = true;
                            IsExitVisible = true;
                            IsSubmitVisible = false;
                        }
                        if (isMarriageCompleted && !isDefectRepairScreen)
                        {
                            if (parameters.ContainsKey("subAssyPartID"))
                            {
                                var subAssyPartId = parameters.GetValue<List<int>>("subAssyPartID");
                                await FetchMarriageItems(isMarriageCompleted, subAssyPartId);
                            }
                        }
                        else if (parameters.ContainsKey("IsDefectRepairScreen"))
                        {

                            if (isDefectRepairScreen)
                            {
                                PK_ID_VEH_DEFECT_H = parameters.GetValue<double>("PK_ID_VEH_DEFECT_H");
                                RepairDescription = parameters.GetValue<string>("Description");
                                RepairIndex = parameters.GetValue<int>("RepairIndex");
                                PK_ID_VEHICLE = parameters.GetValue<double>("PK_ID_VEHICLE");
                                VIN = parameters.GetValue<string>("VIN");
                                PK_ID_PROCESS = parameters.GetValue<decimal>("PK_ID_PROCESS");
                                IsPending = false;
                                IsExitVisible = false;
                                IsSubmitVisible = true;
                                GlobalSettings.Instance.DefectProcessCode = App.Database.GetProcessCode(PK_ID_PROCESS);
                                if (parameters.ContainsKey("subAssyPartID"))
                                {
                                    var subAssyPartId = parameters.GetValue<List<int>>("subAssyPartID");
                                    await FetchMarriageItems(isMarriageCompleted, subAssyPartId);
                                }
                            }
                        }
                        else
                        {
                            await FetchMarriageItems(false, new List<int>());
                        }

                    }
                    else
                    {
                        await FetchMarriageItems(false, new List<int>());
                    }
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SubAssyMarriageVM OnNavigatedTO: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

    }
}
