using Acr.UserDialogs;
using Java.Util;
using Prism.AppModel;
using Prism.Commands;
using Prism.Common;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using SkiaSharp.Views.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Mobile.Database;
using VDEM.Mobile.Helpers;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class CaptureDefectVM : ViewModelBase
    {
        #region Properties
        private string _img;
        public string img
        {
            get { return _img; }
            set { SetProperty(ref _img, value); }
        }
        private string _vehicleNumber;
        public string VehicleNumber
        {
            get { return _vehicleNumber; }
            set { SetProperty(ref _vehicleNumber, value); }
        }
        private string _shop;
        public string Shop
        {
            get { return _shop; }
            set { SetProperty(ref _shop, value); }
        }
        private string _category;
        public string Category
        {
            get { return _category; }
            set { SetProperty(ref _category, value); }
        }
        private string _area;
        public string Area
        {
            get { return _area; }
            set { SetProperty(ref _area, value); }
        }
        private string _rank;
        public string Rank
        {
            get { return _rank; }
            set { SetProperty(ref _rank, value); }
        }
        private string _description;
        public string Description
        {
            get { return _description; }
            set { SetProperty(ref _description, value); }
        }
        private List<string> _shopStringList;
        public List<string> ShopStringList
        {
            get { return _shopStringList; }
            set { SetProperty(ref _shopStringList, value); }
        }
        private List<string> _categoryStringList;
        public List<string> CategoryStringList
        {
            get { return _categoryStringList; }
            set { SetProperty(ref _categoryStringList, value); }
        }
        private List<string> _areaStringList;
        public List<string> AreaStringList
        {
            get { return _areaStringList; }
            set { SetProperty(ref _areaStringList, value); }
        }
        private List<string> _rankStringList;
        public List<string> RankStringList
        {
            get { return _rankStringList; }
            set { SetProperty(ref _rankStringList, value); }
        }
        private List<TB_M_DEFECT_RESP_MASTER> _shopList;
        public List<TB_M_DEFECT_RESP_MASTER> ShopList
        {
            get { return _shopList; }
            set { SetProperty(ref _shopList, value); }
        }
        private List<TB_M_DEFECT_CATAGORY_MASTER> _categoryList;
        public List<TB_M_DEFECT_CATAGORY_MASTER> CategoryList
        {
            get { return _categoryList; }
            set { SetProperty(ref _categoryList, value); }
        }
        private List<TB_M_AREA_MAIN> _areaList;
        public List<TB_M_AREA_MAIN> AreaList
        {
            get { return _areaList; }
            set { SetProperty(ref _areaList, value); }
        }
        private List<TB_M_DEFECT_RANK_MASTER> _rankList;
        public List<TB_M_DEFECT_RANK_MASTER> RankList
        {
            get { return _rankList; }
            set { SetProperty(ref _rankList, value); }
        }
        private int _shopIndex;
        public int ShopIndex
        {
            get { return _shopIndex; }
            set
            {
                SetProperty(ref _shopIndex, value);
                if (_shopIndex > 0) // Assuming 0 is the default "Select" option
                {
                    IsLineDropdownEnabled = true;
                    FilterLineListByShop(Convert.ToInt32(ShopList[_shopIndex - 1].PK_ID));

                }
                else
                {
                    IsLineDropdownEnabled = false;
                    LineStringList = new List<string>() { StringResource.SelectText };
                    LineIndex = 0;
                }
            }
        }
        private int _categoryIndex;
        public int CategoryIndex
        {
            get { return _categoryIndex; }
            set { SetProperty(ref _categoryIndex, value); }
        }
        private int _areaIndex;
        public int AreaIndex
        {
            get { return _areaIndex; }
            set { SetProperty(ref _areaIndex, value); }
        }
        private int _rankIndex;
        public int RankIndex
        {
            get { return _rankIndex; }
            set { SetProperty(ref _rankIndex, value); }
        }
        private int _defectType;
        public int DefectType
        {
            get { return _defectType; }
            set { SetProperty(ref _defectType, value); }
        }
        private bool _isDefectChecked;
        public bool IsDefectChecked
        {
            get { return _isDefectChecked; }
            set { SetProperty(ref _isDefectChecked, value); }
        }
        private bool _isDeclarationChecked;
        public bool IsDeclarationChecked
        {
            get { return _isDeclarationChecked; }
            set { SetProperty(ref _isDeclarationChecked, value); }
        }
        private int _entryCount;
        public int EntryCount
        {
            get { return _entryCount; }
            set { SetProperty(ref _entryCount, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }

        public bool SingleDefect { get; private set; }

        private List<string> _lineStringList;
        public List<string> LineStringList
        {
            get { return _lineStringList; }
            set { SetProperty(ref _lineStringList, value); }
        }
        private List<string> _processStringList;
        public List<string> ProcessStringList
        {
            get { return _processStringList; }
            set { SetProperty(ref _processStringList, value); }
        }
        private List<TB_M_LINE_MASTER> _lineList;
        public List<TB_M_LINE_MASTER> LineList
        {
            get { return _lineList; }
            set { SetProperty(ref _lineList, value); }
        }
        private List<TB_M_LINE_MASTER> _filteredlineList;
        public List<TB_M_LINE_MASTER> FilteredLineList
        {
            get { return _filteredlineList; }
            set { SetProperty(ref _filteredlineList, value); }
        }
        private List<TB_M_PROCESS_MASTER> _processList;
        public List<TB_M_PROCESS_MASTER> ProcessList
        {
            get { return _processList; }
            set { SetProperty(ref _processList, value); }
        }
        private List<TB_M_LINE_PITCH_MASTER> _linePitchList;
        public List<TB_M_LINE_PITCH_MASTER> linePitchList
        {
            get { return _linePitchList; }
            set { SetProperty(ref _linePitchList, value); }
        }
        private List<TB_M_PROCESS_MASTER> _filteredprocessList;
        public List<TB_M_PROCESS_MASTER> FilterProcessList
        {
            get { return _filteredprocessList; }
            set { SetProperty(ref _filteredprocessList, value); }
        }

        private int _processIndex;
        public int ProcessIndex
        {
            get { return _processIndex; }
            set { SetProperty(ref _processIndex, value); }
        }
        private bool _isProcessDropdownEnabled;
        public bool IsProcessDropdownEnabled
        {
            get { return _isProcessDropdownEnabled; }
            set { SetProperty(ref _isProcessDropdownEnabled, value); }
        } 
        private bool _isLineDropdownEnabled;
        public bool IsLineDropdownEnabled
        {
            get { return _isLineDropdownEnabled; }
            set { SetProperty(ref _isLineDropdownEnabled, value); }
        }
        private int _lineIndex;
        public int LineIndex
        {
            get { return _lineIndex; }
            set
            {
                SetProperty(ref _lineIndex, value);
                if (_lineIndex > 0) // Assuming 0 is the default "Select" option
                {
                    IsProcessDropdownEnabled = true;
                   
                    FilterProcessListByLine(Convert.ToInt32(FilteredLineList[_lineIndex - 1].PK_ID));
                }
                else
                {
                    IsProcessDropdownEnabled = false;
                    ProcessStringList = new List<string>() { StringResource.SelectText };
                    ProcessIndex = 0;
                }
            }
        }
        private IPageDialogService _pageDialogService { get; set; }
        private IVDEMServices _vdemServices;
        private bool isInlineDefect { get; set; }
        #endregion
        #region Commands
        public ICommand CancelCommand { get; set; }
        public ICommand SubmitCommand { get; set; }
        public Command ShopDropdownCommand { get; set; }
        public Command AreaDropdownCommand { get; set; }
        public Command RankDropdownCommand { get; set; }
        public bool IsDefectVisible => (GlobalSettings.Instance.FunctionalAccess != "InLine Repair" &&
                                !GlobalSettings.Instance.IsDefectSummary);
        public string PageTitle => IsDefectVisible ? "Capture Defect / Declaration" : "Capture Declaration";
        public ICommand HomeCommand { get; set; }
        public ICommand EditorDescriptionCommand { get; set; }
        #endregion
        /// <summary>
        /// Initializes a new instance of the <see cref="CaptureDefectVM"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="pageDialogService">The page dialog service.</param>
        /// <param name="vDEMServices">The v dem services.</param>
        public CaptureDefectVM(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalManualCode) || GlobalSettings.Instance.GlobalManualCode.Trim() == "#")
                {
                    VehicleNumber = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + " - ";

                }
                else
                {
                    VehicleNumber = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + GlobalSettings.Instance.GlobalManualCode + " - ";
                }
                EntryCount = GlobalSettings.Instance.GlobalVehicleEntry;
                _pageDialogService = pageDialogService;
                _vdemServices = vDEMServices;
                IsDefectChecked = true;
                CanExecute = true;
                CancelCommand = new DelegateCommand(async () => await CancelAction()).ObservesCanExecute(() => CanExecute);
                SubmitCommand = new DelegateCommand(async () => await SubmitAction()).ObservesCanExecute(() => CanExecute);
                IsDefectChecked = GlobalSettings.Instance.FunctionalAccess != "InLine Repair" &&
                  GlobalSettings.Instance.FunctionalAccess != "Inline Repair+Henkaten";

                IsDeclarationChecked = GlobalSettings.Instance.FunctionalAccess == "InLine Repair" ||
                                       GlobalSettings.Instance.IsDefectSummary;
                ShopList = App.Database.GetShopList();
                ShopStringList = new List<string>() { StringResource.SelectText };
                ShopList.ForEach(x => ShopStringList.Add(x.DEFECT_RESP_SHOP_NAME));

                RankList = App.Database.GetRankList();
                RankStringList = new List<string>() { StringResource.SelectText };
                RankList.ForEach(x => RankStringList.Add(x.DEFECT_RANK_NAME));

                AreaList = App.Database.GetAreaList();
                AreaStringList = new List<string>() { StringResource.SelectText };
                AreaList.ForEach(x => AreaStringList.Add(x.AREA_MAIN_NAME));
                //AreaList.ForEach(x => AreaStringList.Add(x.AREA_MAIN_CODE + " - " + x.AREA_MAIN_NAME));

                CategoryList = App.Database.GetCategoryList();
                CategoryStringList = new List<string>() { StringResource.SelectText };
                CategoryList.ForEach(x => CategoryStringList.Add(x.DEFECT_CATAGORY_NAME));
                //CategoryList.ForEach(x => CategoryStringList.Add(x.DEFECT_CATAGORY_NAME));

                LineList = App.Database.GetLineList();
                LineStringList = new List<string>() { StringResource.SelectText };
                LineList.ForEach(x => LineStringList.Add(x.LINE_NAME));
                FilteredLineList = LineList;
                IsLineDropdownEnabled = false;

                ProcessList = App.Database.GetProcessList();
                ProcessStringList = new List<string>() { StringResource.SelectText };
                ProcessList.ForEach(x => ProcessStringList.Add(x.PROCESS_NAME));
                FilterProcessList = ProcessList;
                IsProcessDropdownEnabled = false;

               


                HomeCommand = new DelegateCommand(async () => await HomeCommandAction()).ObservesCanExecute(() => CanExecute);
                EditorDescriptionCommand = new DelegateCommand(async () => await EditorDescriptionEntry()).ObservesCanExecute(() => CanExecute);
                Description = "";
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Capture Defect:Constructor " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }


        #region Methods

        /// <summary>
        /// On click of cancel, should navigate to previous page
        /// </summary>
        public async Task CancelAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    await NavigationService.GoBackAsync();
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Capture Defect: Constructor" + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }

        private void FilterProcessListByLine(int lineId)
        {
             linePitchList = App.Database.GetLinePitchList();

            var filteredProcesses = ProcessList
                .Where(p => p.PK_ID_LINE == lineId && p.PROCESS_CATEGORY == "Manufacturing Process")
                .Join(linePitchList,
                      process => process.PK_ID_PITCH,
                      pitch => pitch.PK_ID,
                      (process, pitch) => new
                      {
                          Process = process,
                          PitchName = pitch.PITCH_NAME
                      })
                .OrderBy(x => x.PitchName) 
                .ThenBy(x => x.Process.PROCESS_CODE)
                .Select(x => x.Process)
                .ToList();

            ProcessStringList = new List<string>() { StringResource.SelectText };
            filteredProcesses.ForEach(x => ProcessStringList.Add(x.PROCESS_NAME));

            var tempList = ProcessStringList;
            ProcessStringList = null;
            ProcessStringList = tempList;

            FilterProcessList = filteredProcesses;
        }
        private void FilterLineListByShop(int shopId)
        {
            try
            {
                // Get the division related to the selected shop
                var division = App.Database.GetDivisionByShopId(shopId);

                // If no division is found, reset the line list
                if (division == null)
                {
                    LineStringList = new List<string>() { StringResource.SelectText };
                    return;
                }

                // Filter the lines based on the division
                var filteredLines = LineList
                    .Where(line => line.PK_ID_DIVISION == division.PK_ID)
                    .OrderBy(line => line.DISPLAY_SEQUENCE)
                    .ToList();
                // Update the LineStringList with the filtered lines
                LineStringList = new List<string>() { StringResource.SelectText };
                filteredLines.ForEach(line => LineStringList.Add(line.LINE_NAME));
                var tempList = LineStringList;
                LineStringList = null;
                LineStringList = tempList;
                FilteredLineList = filteredLines;
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                App.WriteLog.Log("FilterLineListByShop failed: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                throw; // Rethrow the exception if needed
            }
        }


        /// <summary>
        /// Submit action.
        /// </summary>
        public async Task SubmitAction()
        {
            if (CanExecute)
            {
                CanExecute = false;
                UserDialogs.Instance.ShowLoading("Adding Defect...");
                try
                {

                    if (ShopIndex != -1 && ShopIndex != 0 && CategoryIndex != -1 && CategoryIndex != 0 && AreaIndex != -1 && AreaIndex != 0 && RankIndex != -1 && RankIndex != 0 && !string.IsNullOrEmpty(Description))
                    {
                        DefectType = IsDefectChecked ? 3 : 4;
                        if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                        {
                            isInlineDefect = true;
                        }
                        var defect = new DefectInfo
                        {
                            defectDescription = Description,
                            declarationType = DefectType,
                            areaId = Convert.ToInt32(AreaList[AreaIndex - 1].PK_ID),
                            categoryId = Convert.ToInt32(CategoryList[CategoryIndex - 1].PK_ID),
                            rankId = Convert.ToInt32(RankList[RankIndex - 1].PK_ID),
                            shopId = Convert.ToInt32(ShopList[ShopIndex - 1].PK_ID),
                            lineId = (LineIndex != -1 && LineIndex != 0) ? Convert.ToInt32(FilteredLineList[LineIndex - 1].PK_ID) : 0,  
                            processId = (ProcessIndex != -1 && ProcessIndex != 0) ? Convert.ToInt32(FilterProcessList[ProcessIndex - 1].PK_ID) : 0,  
                            defectImageInByte = GlobalSettings.Instance.CapturedByteStream,
                           
                    
                        };

                        if (GlobalSettings.Instance.IsSingleDefectAddition)
                        {
                            await AddSingleDefect(defect);
                        }
                        else
                        {
                            App.Database.InsertDefect(defect);
                            await NavigationService.NavigateAsync("../../");
                        }
                    }
                    else
                    {
                        if(ShopIndex == -1 || ShopIndex == 0)
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, "Please select Shop", StringResource.OkText);
                        }
                        else if (RankIndex == -1 || RankIndex == 0)
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, "Please select Rank", StringResource.OkText);
                        }
                        else if (AreaIndex == -1 || AreaIndex == 0)
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, "Please select Area", StringResource.OkText);
                        }
                        else if (CategoryIndex == -1 || CategoryIndex == 0)
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, "Please select Category", StringResource.OkText);
                        }
                        else if (string.IsNullOrEmpty(Description))
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, "Please enter Description", StringResource.OkText);
                        }
                        else
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.PleaseEnterAllFields, StringResource.OkText);
                        }
                        
                    }

                }
                catch (Exception ex)
                {
                    App.WriteLog.Log("Capture Defect:SubmitAction " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                }
                finally
                {
                    UserDialogs.Instance.HideLoading();
                    CanExecute = true;
                }

            }
            else return;
        }
        /// <summary>
        /// Adds the single defect.
        /// </summary>
        public async Task AddSingleDefect(DefectInfo defectInfo)
        {
            try
            {
                int RecurseApiCall = 5;
                var defectList = new List<DefectInfo> { defectInfo };

                var defect = new PostAddedDefectDetailsIP
                {
                    shiftId = Convert.ToInt32(GlobalSettings.Instance.GlobalShiftID),
                    userId = GlobalSettings.Instance.GlobalUserID,
                    processCode = GlobalSettings.Instance.GlobalProcessCode,
                    vehicleVIN =GlobalSettings.Instance.GlobalVehicleVIN,
                    sub_Assy_Part_No = GlobalSettings.Instance.GlobalSubAssyPart,
                    isSubAssy = GlobalSettings.Instance.IsSubAssyLine,
                    defects = defectList,
                    source = "Mobile",
                    deviceId = GlobalSettings.Instance.Device_ID,
                    lineCode = GlobalSettings.Instance.GlobalLineCode,
                    scanHistoryId = GlobalSettings.Instance.ScanHistoryId,
                    DefectshopCode = App.Database.GetShopCode(GlobalSettings.Instance.UserShopId),
                    DivisionId = GlobalSettings.Instance.UserDivId


                };
                while (RecurseApiCall > 0)
                {
                    var response = await _vdemServices.PostDefect(defect);
                    if (response != null)
                    {
                        if (response.returnValue >= 0)
                        {
                            GlobalSettings.Instance.IsSingleDefectAddition = false;
                            App.Database.DeleteAllDefects();
                            DependencyService.Get<IToastMessage>().Show("Added defect successfully");
                            
                            if (GlobalSettings.Instance.IsPendingInspectionMain)
                            {
                                UserDialogs.Instance.HideLoading();
                                await NavigationService.NavigateAsync("PendingSummaryPage");

                            }
                            else if (GlobalSettings.Instance.IsDefectSummary || GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                            {
                                await NavigationService.NavigateAsync("DefectSummaryPage");
                            }
                            else
                            {
                                await NavigationService.NavigateAsync("../../");

                            }
                            break;
                        }
                        else if (RecurseApiCall == 1)
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, response.returnMessage, StringResource.OkText);
                        }
                    }
                    RecurseApiCall--;
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("AddSingleDefect: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }
        /// <summary>
        /// Called when [navigated to].
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
        }


        /// <summary>
        /// To Abort action
        /// </summary>
        /// <returns></returns>
        public async Task HomeCommandAction()
        {
            if (!CanExecute) return;
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                   SingleDefect = GlobalSettings.Instance.IsSingleDefectAddition;
                    var page = new AbortActionPopup((x) => ConfirmAbort(x));
                    if (!PopupNavigation.Instance.PopupStack.Any())
                    {
                        await PopupNavigation.Instance.PushAsync(page);
                    }
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Capture Defect HomeCommandAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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
                GlobalSettings.Instance.GlobalSpecList = null;
                GlobalSettings.Instance.IsDeclaration = false;
                if ((GlobalSettings.Instance.FunctionalAccess == "Quality Gate" ||
                  ((GlobalSettings.Instance.FunctionalAccess == "Quality Gate+Pending Inspection+Inline Repair+Henkaten") &&
                   (GlobalSettings.Instance.IsVehicleInspection == true))) && (SingleDefect == false))
                {
                    var requestProvider = new RequestProvider();
                    var applicationProvider = new ApplicationProvider();
                    var pageDialogService = new PageDialogService(applicationProvider, new KeyboardMapper());
                    var vdemServices = new VDEMServices(requestProvider);
                    var processPending = new ProcessPending(NavigationService, pageDialogService, vdemServices);

                    // Call PendingActionAsync
                    await processPending.PendingAction();
                }
                if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                {
                    App.Database.ClearAllDefectForInlineRepair();
                    await NavigationService.NavigateAsync("DefectSummaryPage");
                }
                else
                {
                    if (GlobalSettings.Instance.IsPendingInspectionMain)
                    {

                        await NavigationService.NavigateAsync("PendingSummaryPage");

                    }
                    else if (GlobalSettings.Instance.IsDefectSummary)
                    {
                        await NavigationService.NavigateAsync("DefectSummaryPage");

                    }
                    else
                    {
                        await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage");

                    }
                }
                    
                //To vehicle summary
            }
        }

        private async Task EditorDescriptionEntry()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();
                    MessagingCenter.Subscribe<AddDefectDescriptionDetail>(this, "PopUpData", async (value) =>
                    {
                        string receivedData = value.messageDescription;
                        Description = receivedData;
                        //await SubmitAction();
                        MessagingCenter.Unsubscribe<AddDefectDescriptionDetail>(this, "PopUpData");
                        //MyLabel.Text = receivedData;
                    });

                    var page = new AddDefectDescription(Description, "Defect Description*");
                    await PopupNavigation.Instance.PushAsync(page);
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect Description Entry: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }
        #endregion
    }
}
