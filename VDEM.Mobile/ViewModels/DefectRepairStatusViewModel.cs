using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Policy;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.RepairDefectDetails;
using VDEM.Mobile.Database;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;
using System.Linq;
using static Android.Util.EventLogTags;
using Acr.UserDialogs;
using VDEM.Lib.Interface.InlineDefect;
using System.Collections.ObjectModel;

namespace VDEM.Mobile.ViewModels
{
    public class DefectRepairStatusViewModel : ViewModelBase
    {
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
        private string _description;
        public string Description
        {
            get { return _description; }
            set { SetProperty(ref _description, value); }
        }

        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private string _inclineComment;
        public string InclineComment
        {
            get { return _inclineComment; }
            set { SetProperty(ref _inclineComment, value); }
        }
        private string _inlineRepairComment;
        public string InlineRepairComment
        {
            get { return _inlineRepairComment; }
            set { SetProperty(ref _inlineRepairComment, value); }
        }
        public string CurrentSpecNo { get; set; }


        private string _currentSpecName;
        public string CurrentSpecName
        {
            get { return _currentSpecName; }
            set { SetProperty(ref _currentSpecName, value); }
        }

        private string _repair;
        public string Repair
        {
            get { return _repair; }
            set { SetProperty(ref _repair, value); }
        }

        private List<string> _repairStringList;
        public List<string> RepairStringList
        {
            get { return _repairStringList; }
            set { SetProperty(ref _repairStringList, value); }
        }

        private List<string> _defectStringList;
        public List<string> DefectStringList
        {
            get { return _defectStringList; }
            set { SetProperty(ref _defectStringList, value); }
        }

        private List<TB_M_REPAIR_STATUS> _repairList;
        public List<TB_M_REPAIR_STATUS> RepairList
        {
            get { return _repairList; }
            set { SetProperty(ref _repairList, value); }
        }

        private ObservableCollection<SpecMainModel> _mainSpecList;
        public ObservableCollection<SpecMainModel> MainSpecList
        {
            get { return _mainSpecList; }
            set { SetProperty(ref _mainSpecList, value); }
        }

        private int _repairIndex;
        public int RepairIndex
        {
            get { return _repairIndex; }
            set { SetProperty(ref _repairIndex, value); }
        }


        private ImageSource _defectPhoto;
        public ImageSource Defect_Photo
        {
            get { return _defectPhoto; }
            set
            {
                if (_defectPhoto != value)
                {
                    _defectPhoto = value;
                    RaisePropertyChanged(nameof(Defect_Photo)); // Make sure this triggers property change
                }
            }
        }
        private double _pk_id_veh_defect_h;
        public double PK_ID_VEH_DEFECT_H
        {
            get { return _pk_id_veh_defect_h; }
            set { SetProperty(ref _pk_id_veh_defect_h, value); }
        }

        private string _defectNo;
        public string DEFECT_NO
        {
            get { return _defectNo; }
            set { SetProperty(ref _defectNo, value); }
        }

        private TB_R_DEFECT_DETAILS _DefectDetail;
        public TB_R_DEFECT_DETAILS DefectDetail
        {
            get { return _DefectDetail; }
            set { _DefectDetail = value; }
        }
        private bool _isNoImgMsgVisible;
        public bool IsNoImgMsgVisible
        {
            get { return _isNoImgMsgVisible; }
            set { SetProperty(ref _isNoImgMsgVisible, value); }
        }
        private bool _isDefectImgVisible;
        public bool IsDefectImgVisible
        {
            get { return _isDefectImgVisible; }
            set { SetProperty(ref _isDefectImgVisible, value); }
        }
        private decimal _PK_ID_PROCESS;
        public decimal PK_ID_PROCESS
        {
            get { return _PK_ID_PROCESS; }
            set { SetProperty(ref _PK_ID_PROCESS, value); }
        }

        private decimal _PK_ID_SUB_ASSY_PART;
        public decimal PK_ID_SUB_ASSY_PART
        {
            get { return _PK_ID_SUB_ASSY_PART; }
            set { SetProperty(ref _PK_ID_SUB_ASSY_PART, value); }
        }
        private string _vINText;
        public string VINText
        {
            get { return _vINText; }
            set { SetProperty(ref _vINText, value); }
        }

        public TB_M_SPEC_CHECKLIST_MASTER SpecNameList { get; set; }
        public List<TB_M_SPEC_CHECKLIST_MAPPING> ChecklistMappings { get; set; }
        public List<TB_M_SPEC_CONDITION> SpecCondList { get; set; }
        public string DefectNo { get; set; }
        public string BodyAssyNo { get; set; }
        public string VinNo { get; private set; }
        public string SuffixColor { get; private set; }
        public string DeclaredProcess { get; private set; }
        public string RegisteredBy { get; private set; }
        public Command RepairDropdownCommand { get; set; }
       
        public bool ShowImage { get; set; }

        public ICommand HomeCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand SubmitCommand { get; set; }
        public ICommand ImageItemClicked { get; set; }
        public string DefectDescription { get; set; }
        public string VehArea { get; set; }
        public string RankResp { get; set; }
        public string DefectCategory { get; set; }
        public int DeclarationType { get; set; }
        public int PK_ID_CHECKITEM { get; set; }
        public string DefectPhoto { get; set; }
        public string Date_Time { get; set; }
        public string SpecCondition { get; set; }

        private IVDEMServices _vdemServices;

        public DefectRepairStatusViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {

            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            _vdemServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            HomeCommand = new DelegateCommand(async () => await HomeCommandAction()).ObservesCanExecute(() => CanExecute);
            ImageItemClicked = new DelegateCommand(async () => await ImageItemClickedAction()).ObservesCanExecute(() => CanExecute);
            CancelCommand = new DelegateCommand(OnCancel).ObservesCanExecute(() => CanExecute);
            SubmitCommand = new DelegateCommand(async () => await OnSubmitAsync()).ObservesCanExecute(() => CanExecute);
            RepairList = App.Database.Get_REPAIR_LIST();
            RepairStringList = new List<string>() { StringResource.SelectText };
            RepairList.ForEach(x => RepairStringList.Add(x.REPAIR_LIST));          
            DefectDetail = App.Database.Get_DEFECT_DETAILS();
            PK_ID_VEH_DEFECT_H = DefectDetail.PK_ID_VEH_DEFECT_H;
            DefectNo = DefectDetail.DEFECT_NO;
            BodyAssyNo = DefectDetail.BODY_ASSY_NO;
            if (!string.IsNullOrWhiteSpace(DefectDetail.SUB_ASSEMBLY_PART_NUMBER))
            {

                VINText = "Sub Assy Part Num";
                VinNo = DefectDetail.SUB_ASSEMBLY_PART_NUMBER;
            }
            else
            {

                VINText = "VIN";
                VinNo = DefectDetail.VIN_NO;
            }
            SuffixColor = DefectDetail.SUFFIX_COLOR;
            DeclaredProcess = DefectDetail.DECLARED_PROCESS;
            RegisteredBy = DefectDetail.REGISTERED_BY;
            Date_Time = DefectDetail.DATE_TIME;
            DefectDescription = DefectDetail.DEFECT_DESCRIPTION;
            VehArea = DefectDetail.VEH_AREA;
            RankResp = DefectDetail.RANK_RESP;
            DefectCategory = DefectDetail.DEFECT_CATEGORY;
            DeclarationType = DefectDetail.DECLARATION_TYPE;
            PK_ID_CHECKITEM = DefectDetail.PK_ID_CHECKITEM;
            SpecCondition = DefectDetail.SPEC_CONDITION;
            PK_ID_PROCESS = DefectDetail.PK_ID_PROCESS;
            PK_ID_SUB_ASSY_PART = DefectDetail.PK_ID_SUB_ASSY_PART;
           
                       
            IsNoImgMsgVisible = IsDefectImgVisible = false;
            string base64String = DefectDetail.DEFECT_PHOTO_PATH;

            if (!string.IsNullOrEmpty(base64String))
            {
                try
                {
                    byte[] imageBytes = Convert.FromBase64String(base64String);
                    Defect_Photo = ImageSource.FromStream(() => new MemoryStream(imageBytes));
                    IsDefectImgVisible = true;
                    IsNoImgMsgVisible = false;
                }
                catch (Exception ex)
                {
                    // Handle invalid Base64 string error or any exceptions
                    DefectPhoto = "";
                    IsDefectImgVisible = false;
                    IsNoImgMsgVisible = true;
                    Console.WriteLine($"Error converting Base64 string: {ex.Message}");
                }
            }
            else
            {
                DefectPhoto = "";
                IsDefectImgVisible = false;
                IsNoImgMsgVisible = true;
            }

        }

        public async Task ImageItemClickedAction()
        {

            var popup = new DefectImagePopup(Defect_Photo, DefectDescription);
            await PopupNavigation.Instance.PushAsync(popup);
        }



        public async Task HomeCommandAction()
        {
            if (!CanExecute) return;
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

        private async void ConfirmAbort(bool proceed)
        {
            if (proceed)
            {
                //Deleting all defects while aborting Inspection
                App.Database.ClearAllDefects();
                GlobalSettings.Instance.GlobalSpecList = null;
                await NavigationService.NavigateAsync("DefectSummaryPage");
                //To vehicle summary
            }
        }

        private async void OnCancel()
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
            }
            finally
            {
                CanExecute = true;
            }
        }

        
        private async Task OnSubmitAsync()
        {
            try
            {
         
                    UserDialogs.Instance.ShowLoading("Loading..");
                if (RepairIndex != -1 && RepairIndex != 0)
                {
                    if (DeclarationType == 2 &&
        !RepairList[RepairIndex - 1].REPAIR_LIST.Equals("Repair In-Complete", StringComparison.OrdinalIgnoreCase))
                    {
                        App.Database.GetPr_Sfx_ClrId();
                        decimal suffixId = App.Database.SuffixId;
                        decimal ColorId = App.Database.ColorId;
                        decimal ManualId = App.Database.ManualId;



                        var defect = new GetInlineDefectIP
                        {
                            PK_ID_VEH_DEFECT_H = PK_ID_VEH_DEFECT_H,
                            PK_ID_SPEC_CHECK_ITEM = PK_ID_CHECKITEM,
                            suffixId = suffixId,
                            ColorId = ColorId,
                            ManualId = ManualId

                        };
                        var response = await _vdemServices.GetInlineDefect(defect);
                        if (response != null)
                        {

                            SpecNameList = response.SpecChecklistMaster;
                            SpecCondList = response.SpecConditions;
                            ChecklistMappings = response.SpecChecklistMappings;
                            MainSpecList = new ObservableCollection<SpecMainModel>();
                            var GetCriticalPartData = App.Database.Get_CriticalPartData();


                            foreach (var i in ChecklistMappings)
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
                            foreach (var i in MainSpecList)
                            {
                                if (SpecNameList != null)
                                {
                                    i.GALC_FLAG = SpecNameList.GALC_FLAG;
                                    i.PART_SCAN_FLAG = SpecNameList.PART_SCAN_FLAG;
                                    if (i.GALC_FLAG)
                                    {
                                        TB_M_CONFIGURATION tB_M_CONFIGURATION = new TB_M_CONFIGURATION();
                                        tB_M_CONFIGURATION = App.Database.Get_Configuration(GlobalSettings.Instance.GlobalPlantCode);
                                        string GALC_VIN_LABEL = string.Empty;
                                        GALC_VIN_LABEL = tB_M_CONFIGURATION.GALC_VIN_LABEL;
                                        i.GALC_STD_FIELD = SpecNameList.GALC_STD_FIELD;

                                        if (i.GALC_STD_FIELD == StringResource.EngineNumber) i.GALC_STD_FIELD_VALUE = GetCriticalPartData.ENG_NO.Trim();
                                        else if (i.GALC_STD_FIELD == StringResource.KeyNumber) i.GALC_STD_FIELD_VALUE = GetCriticalPartData.KEY_NO.Trim();
                                        else if (i.GALC_STD_FIELD == StringResource.EnginePrefix) i.GALC_STD_FIELD_VALUE = GetCriticalPartData.ENG_PREFIX.Trim();
                                        else if (i.GALC_STD_FIELD == StringResource.VINNumber) i.GALC_STD_FIELD_VALUE = GALC_VIN_LABEL == "VINMS" ? GetCriticalPartData.VINMS.Trim() : GetCriticalPartData.VIN.Trim(); //GetCriticalPartData.VIN;
                                        else if (i.GALC_STD_FIELD == StringResource.Vin_EngPref_EngNo) i.GALC_STD_FIELD_VALUE = GALC_VIN_LABEL == "VINMS" ? $"{GetCriticalPartData.VINMS} {GetCriticalPartData.ENG_PREFIX.Trim()}{GetCriticalPartData.ENG_NO}" : $"{GetCriticalPartData.VIN}-{GetCriticalPartData.ENG_PREFIX.Trim()}{GetCriticalPartData.ENG_NO}";
                                        else if (i.GALC_STD_FIELD == StringResource.Vin_EngCode) i.GALC_STD_FIELD_VALUE = $"{GetCriticalPartData.VINMS} {GetCriticalPartData.ENG_PREFIX.Trim().Substring(0, 4)}";
                                        else if (i.GALC_STD_FIELD == StringResource.EngPref_EngNo) i.GALC_STD_FIELD_VALUE = $"{GetCriticalPartData.ENG_PREFIX.Trim()}{GetCriticalPartData.ENG_NO}";
                                        else if (i.GALC_STD_FIELD == StringResource.CNGTankID) i.GALC_STD_FIELD_VALUE = GetCriticalPartData.CNG_TANKID.Trim().Substring(GetCriticalPartData.CNG_TANKID.Trim().Length - 7);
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
                                        i.Family_Name = string.Empty;
                                        i.IS_BASE_VALUE = false;
                                    }

                                    i.SpecName = SpecNameList.SPEC_CHECK_ITEM_NAME;
                                    CurrentSpecName = i.SpecName;
                                    CurrentSpecNo = i.SpecItemSeq + ") ";
                                    i.SpecInspecList = new ObservableCollection<SpecInspectionModel>();
                                    SpecInspectionModel NoneSpec = new SpecInspectionModel();
                                    foreach (var item in SpecItemList)
                                    {
                                        ImageSource specImageSource;
                                        bool isImageValid = false;

                                        if (!string.IsNullOrEmpty(item.PHOTO_PATH)) // Now assuming PHOTO_PATH contains base64 string
                                        {
                                            try
                                            {
                                                byte[] imageBytes = Convert.FromBase64String(item.PHOTO_PATH);
                                                specImageSource = ImageSource.FromStream(() => new MemoryStream(imageBytes));
                                                isImageValid = true;
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine($"Error converting Base64 string: {ex.Message}");
                                                specImageSource = ImageSource.FromFile("Empty_Image.png"); // fallback to default image
                                            }
                                        }
                                        else
                                        {
                                            specImageSource = ImageSource.FromFile("Empty_Image.png"); // fallback if PHOTO_PATH is null/empty
                                        }

                                        var specItem = new SpecInspectionModel
                                        {
                                            SpecName = i.SpecName,
                                            SpecImage = specImageSource,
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
                        var navigationParams = new NavigationParameters
                                          {
                                               { "DeclarationType",DeclarationType},
                                               { "MainSpecList",MainSpecList},
                                               {"DefectRepairPage","DefectRepairPage" },
                                               { "RepairIndex",RepairIndex},
                                               { "Description",Description},
                                               { "PK_ID_VEH_DEFECT_H",PK_ID_VEH_DEFECT_H},
                                              


                                          };
                        await NavigationService.NavigateAsync("CheckListPage", navigationParams);

                    }
                    else if(DeclarationType == 9)
                    {
                        List<int> subAssyPartId = new List<int>();
                        subAssyPartId.Add(Convert.ToInt32(PK_ID_SUB_ASSY_PART));
                        NavigationParameters np = new NavigationParameters();
                        np.Add("subAssyPartID", subAssyPartId);
                        np.Add("isMarriageProcessCompleted", true);
                        np.Add("RepairIndex", RepairIndex);
                        np.Add("Description", Description);
                        np.Add("PK_ID_VEH_DEFECT_H", PK_ID_VEH_DEFECT_H);
                        np.Add("PK_ID_VEHICLE", DefectDetail.PK_ID_VEHICLE);
                        np.Add( "VIN",VinNo);
                        np.Add("PK_ID_PROCESS", DefectDetail.PK_ID_PROCESS);
                        np.Add("IsDefectRepairScreen", true);
                       
                        await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);

                    }
                    else
                    {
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
                            inLineRepairComment = Description


                        };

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

                else
                {
                    await _pageDialogService.DisplayAlertAsync(string.Empty, "Please select repair status", StringResource.OkText);
                }
                

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnSubmitAsync: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }

        }
        
    }
}



