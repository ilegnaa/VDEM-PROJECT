using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Mobile.Database;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using Acr.UserDialogs;
using Rg.Plugins.Popup.Services;
using VDEM.Lib.Interface.HenkatenUpdateDetails;
using Prism.Navigation.Xaml;

namespace VDEM.Mobile.ViewModels
{

    public class CaptureHenkatenViewModel : ViewModelBase
    {
        #region Properties
        public Action RequestScrollToActionDescription { get; set; }

        private string _henkatenDescription;
        public string HenkatenDescription
        {
            get { return _henkatenDescription; }
            set { SetProperty(ref _henkatenDescription, value); }
        }

        private string _henkatenName;
        public string HenkatenName
        {
            get { return _henkatenName; }
            set { SetProperty(ref _henkatenName, value); }
        }
        private string _actionDescription;
        public string ActionDescription
        {
            get { return _actionDescription; }
            set { SetProperty(ref _actionDescription, value); }
        }
        private string _processName;
        public string ProcessName
        {
            get { return _processName; }
            set { SetProperty(ref _processName, value); }
        }
        private decimal _processID;
        public decimal processID
        {
            get { return _processID; }
            set { SetProperty(ref _processID, value); }
        }
        private HenkatenDetailsModel _henkatenDetails;
        public HenkatenDetailsModel HenkatenDetails
        {
            get { return _henkatenDetails; }
            set { SetProperty(ref _henkatenDetails, value); }
        }


        private List<string> _henkatenConditionStringList;
        public List<string> HenkatenConditionStringList
        {
            get { return _henkatenConditionStringList; }
            set { SetProperty(ref _henkatenConditionStringList, value); }
        }
        private List<string> _categoryStringList;
        public List<string> HenkatenCategoryStringList
        {
            get { return _categoryStringList; }
            set { SetProperty(ref _categoryStringList, value); }
        }
        private List<string> _henkatenActionStringList;
        public List<string> HenkatenActionStringList
        {
            get { return _henkatenActionStringList; }
            set { SetProperty(ref _henkatenActionStringList, value); }
        }
        private List<string> _predefinedHenkatenStringList;
        public List<string> PredefinedHenkatenStringList
        {
            get { return _predefinedHenkatenStringList; }
            set { SetProperty(ref _predefinedHenkatenStringList, value); }
        }
        private List<TB_M_HENKATHEN_CONDITION> _henkatenCondList;
        public List<TB_M_HENKATHEN_CONDITION> HenkatenConditionList
        {
            get { return _henkatenCondList; }
            set { SetProperty(ref _henkatenCondList, value); }
        }
        private List<TB_M_HENKATHEN_CATEGORY> _henkatenCategoryList;
        public List<TB_M_HENKATHEN_CATEGORY> HenkatenCategoryList
        {
            get { return _henkatenCategoryList; }
            set { SetProperty(ref _henkatenCategoryList, value); }
        }
        private List<TB_M_DEFINED_HENKATHEN> _predefinedHenkatenList;
        public List<TB_M_DEFINED_HENKATHEN> PredefinedHenkatenList
        {
            get { return _predefinedHenkatenList; }
            set { SetProperty(ref _predefinedHenkatenList, value); }
        }
        private List<TB_M_HENKATHEN_CONDITION> _filteredHenkatenConditionList;
        public List<TB_M_HENKATHEN_CONDITION> FilteredHenkatenConditionList
        {
            get { return _filteredHenkatenConditionList; }
            set { SetProperty(ref _filteredHenkatenConditionList, value); }
        }
        private List<TB_M_HENKATEN_ACTION_CONDITION> _henkatenActionConditionList;
        public List<TB_M_HENKATEN_ACTION_CONDITION> HenkatenActionConditionList
        {
            get { return _henkatenActionConditionList; }
            set { SetProperty(ref _henkatenActionConditionList, value); }
        }

        private int _henkatenActionIndex;
        public int HenkatenActionIndex
        {
            get { return _henkatenActionIndex; }
            set { SetProperty(ref _henkatenActionIndex, value); }
        }

        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private bool _isConditionDropdownEnabled;
        public bool IsConditionDropdownEnabled
        {
            get { return _isConditionDropdownEnabled; }
            set { SetProperty(ref _isConditionDropdownEnabled, value); }
        }
        private bool _isHenkatenDescriptionEnabled;
        public bool IsHenkatenDescriptionEnabled
        {
            get { return _isHenkatenDescriptionEnabled; }
            set { SetProperty(ref _isHenkatenDescriptionEnabled, value); }
        }
        private bool _isActionDesciptionVisible;
        public bool IsActionDesciptionVisible
        {
            get { return _isActionDesciptionVisible; }
            set { SetProperty(ref _isActionDesciptionVisible, value); }
        }
        private bool _isActionDesciption;
        public bool IsActionDesciption
        {
            get { return _isActionDesciption; }
            set { SetProperty(ref _isActionDesciption, value); }
        }
        private int _predefinedHenkatenID;
        public int PredefinedHenkatenID
        {
            get { return _predefinedHenkatenID; }
            set { SetProperty(ref _predefinedHenkatenID, value); }
        }
        private int _henkatenConditionIndex;
        public int HenkatenConditionIndex
        {
            get { return _henkatenConditionIndex; }
            set { SetProperty(ref _henkatenConditionIndex, value); }
        }
        private bool _isNewDefinedHenkatenVisible;
        public bool IsNewDefinedHenkatenVisible
        {
            get { return _isNewDefinedHenkatenVisible; }
            set { SetProperty(ref _isNewDefinedHenkatenVisible, value); }
        }
        private bool _isNewDefinedHenkatenEnabled;
        public bool IsNewDefinedHenkatenEnabled
        {
            get { return _isNewDefinedHenkatenEnabled; }
            set { SetProperty(ref _isNewDefinedHenkatenEnabled, value); }
        }
        private bool _isPredefinedHenkatenVisible;
        public bool IsPredefinedHenkatenVisible
        {
            get { return _isPredefinedHenkatenVisible; }
            set { SetProperty(ref _isPredefinedHenkatenVisible, value); }
        }
        private bool _isHenkatenActionEnabled;
        public bool IsHenkatenActionEnabled
        {
            get { return _isHenkatenActionEnabled; }
            set { SetProperty(ref _isHenkatenActionEnabled, value); }
        }
        private bool _isPredefinedHenkaten;
        public bool IsPredefinedHenkaten
        {
            get { return _isPredefinedHenkaten; }
            set { SetProperty(ref _isPredefinedHenkaten, value); }
        }
        private string _henkatenDefined;
        public string HenkatenDefined
        {
            get { return _henkatenDefined; }
            set { SetProperty(ref _henkatenDefined, value); }
        }
        private string _henkatenAction;
        public string HenkatenAction
        {
            get { return _henkatenAction; }
            set { SetProperty(ref _henkatenAction, value); }
        }
        private string _swipeAction;
        public string SwipeAction
        {
            get { return _swipeAction; }
            set { SetProperty(ref _swipeAction, value); }
        }
        private bool _isClosed;
        public bool IsClosed
        {
            get { return _isClosed; }
            set { SetProperty(ref _isClosed, value); }
        }
        private int _selectedConditionIndex;
        public int SelectedConditionIndex
        {
            get => _selectedConditionIndex;
            set => SetProperty(ref _selectedConditionIndex, value);
        }

        private int _predefinedHenkatenIndex;
        public int PredefinedHenkatenIndex
        {

            get { return _predefinedHenkatenIndex; }
            set
            {
                SetProperty(ref _predefinedHenkatenIndex, value);
                    if (_predefinedHenkatenIndex > 1)
                {
                    PredefinedHenkatenID = Convert.ToInt32(PredefinedHenkatenList[_predefinedHenkatenIndex - 2].PK_ID);
                    IsPredefinedHenkaten = false;
                    IsConditionDropdownEnabled = false;
                    UpdatePredefinedHenkatenValues();
                    IsNewDefinedHenkatenVisible = false;
                    HenkatenName = string.Empty;
                }
                else if (_predefinedHenkatenIndex == 0 || _predefinedHenkatenIndex == 1)
                {
                    IsNewDefinedHenkatenVisible = true;
                    IsPredefinedHenkaten = true;
                    HenkatenName = string.Empty;
                    HenkatenConditionList = App.Database.GetHenkatenConditionList();
                    HenkatenConditionStringList = new List<string>() { StringResource.SelectText };
                    HenkatenConditionList.ForEach(x => HenkatenConditionStringList.Add(x.HENKATHEN_CONDITION_NAME));
                    HenkatenActionIndex = HenkatenCategoryIndex = HenkatenConditionIndex = 0;
                    HenkatenDescription = "";
                    IsHenkatenDescriptionEnabled = true;
                }
            }
        }

        private int _henkatenCategoryIndex;
        public int HenkatenCategoryIndex
        {
            get { return _henkatenCategoryIndex; }
            set
            {
                SetProperty(ref _henkatenCategoryIndex, value);
                if (_henkatenCategoryIndex > 0)
                {
                    IsConditionDropdownEnabled = true;
                    FilterConditionBasedonCategory(Convert.ToInt32(HenkatenCategoryList[_henkatenCategoryIndex - 1].PK_ID));
                }
                else
                {
                    IsConditionDropdownEnabled = false;
                    HenkatenConditionList = App.Database.GetHenkatenConditionList();
                    HenkatenConditionStringList = new List<string>() { StringResource.SelectText };
                    HenkatenConditionList.ForEach(x => HenkatenConditionStringList.Add(x.HENKATHEN_CONDITION_NAME));
                    
                }
            }
        }
        private bool _isRegNoVisible;
        public bool IsRegNoVisible
        {
            get { return _isRegNoVisible; }
            set { SetProperty(ref _isRegNoVisible, value); }
        }

        private string _processCategory;
        public string processCategory
        {
            get { return _processCategory; }
            set { SetProperty(ref _processCategory, value); }
        }

        private string _henkatenRegNo;
        public string HenkatenRegNo
        {
            get { return _henkatenRegNo; }
            set { SetProperty(ref _henkatenRegNo, value); }
        }

        private int _IsSourceScreen;
        public int IsSourceScreen
        {
            get { return _IsSourceScreen; }
            set { SetProperty(ref _IsSourceScreen, value); }
        }
        private IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        private bool isInlineDefect { get; set; }
        #endregion
        #region Commands
        public ICommand CancelCommand { get; set; }
        public ICommand SubmitCommand { get; set; }
        public Command ShopDropdownCommand { get; set; }
        public Command AreaDropdownCommand { get; set; }
        public Command RankDropdownCommand { get; set; }

        public ICommand HomeCommand { get; set; }
        public ICommand EditorDescriptionCommand { get; set; }
        public ICommand ActionEditorDescriptionCommand { get; set; }
        public double PK_ID_HENKATEN { get; private set; }
        public string RegNo { get; private set; }

        #endregion

        public CaptureHenkatenViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            try
            {

                _pageDialogService = pageDialogService;
                _vDEMServices = vDEMServices;

                CanExecute = true;
                HenkatenDefined = "New Defined Henkaten";
                CancelCommand = new DelegateCommand(async () => await CancelAction()).ObservesCanExecute(() => CanExecute);
                SubmitCommand = new DelegateCommand(async () => await SubmitAction()).ObservesCanExecute(() => CanExecute);

                HenkatenCategoryList = App.Database.GetHenkatenCategoryList();
                HenkatenCategoryStringList = new List<string>() { StringResource.SelectText };
                HenkatenCategoryList.ForEach(x => HenkatenCategoryStringList.Add(x.HENKATHEN_CATEGORY_NAME));

                HenkatenConditionList = App.Database.GetHenkatenConditionList();
                HenkatenConditionStringList = new List<string>() { StringResource.SelectText };
                HenkatenConditionList.ForEach(x => HenkatenConditionStringList.Add(x.HENKATHEN_CONDITION_NAME));

                HenkatenActionConditionList = App.Database.GetHenkatenActionConditionList();
                HenkatenActionStringList = new List<string>() { StringResource.SelectText };
                HenkatenActionConditionList.ForEach(x => HenkatenActionStringList.Add(x.ACTION_CONDITION));

                PredefinedHenkatenList = App.Database.GetPreDefinedHenkatenList();
                PredefinedHenkatenStringList = new List<string>() { "Select", "Add New Henkaten" };
                PredefinedHenkatenList.ForEach(x => PredefinedHenkatenStringList.Add(x.DEFINED_HENKATHEN_NAME));


                HomeCommand = new DelegateCommand(async () => await HomeCommandAction()).ObservesCanExecute(() => CanExecute);
                EditorDescriptionCommand = new DelegateCommand(async () => await EditorDescriptionEntry()).ObservesCanExecute(() => CanExecute);
                ActionEditorDescriptionCommand = new DelegateCommand(async () => await ActionEditorDescriptionEntry()).ObservesCanExecute(() => CanExecute);
                HenkatenDescription = "";
                ActionDescription = "";

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Capture Defect:Constructor " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        private void UpdatePredefinedHenkatenValues()
        {
            try
            {
                if (PredefinedHenkatenIndex > 1)
                {
                    var selectedHenkaten = PredefinedHenkatenList.Where(x => x.PK_ID == PredefinedHenkatenID).FirstOrDefault();
                    #region SelectedCategory
                    var selectedCategory = HenkatenCategoryList
         .FirstOrDefault(x => x.PK_ID == selectedHenkaten.PK_ID_HENKATHEN_CATEGORY);

                    var henkatenCategoryName = selectedCategory?.HENKATHEN_CATEGORY_NAME;
                    HenkatenCategoryIndex = HenkatenCategoryStringList.IndexOf(henkatenCategoryName);
                    #endregion

                    #region SelectedCondition
                    var selectedCondition = HenkatenConditionList
        .FirstOrDefault(x => x.PK_ID == selectedHenkaten.PK_ID_HENKATHEN_CONDITION);


                    var filteredCondition = HenkatenConditionList.Where(x =>  x.PK_ID_HENKATHEN_CATEGORY == selectedCategory.PK_ID).ToList();

                    // Update the LineStringList with the filtered lines
                    HenkatenConditionStringList = new List<string>() { StringResource.SelectText };
                    filteredCondition.ForEach(line => HenkatenConditionStringList.Add(line.HENKATHEN_CONDITION_NAME));
                    var tempList = HenkatenConditionStringList;
                    HenkatenConditionStringList = null;
                    HenkatenConditionStringList = tempList;



                    var henkatenConditionName = selectedCondition?.HENKATHEN_CONDITION_NAME;
                    HenkatenConditionIndex = HenkatenConditionStringList.IndexOf(henkatenConditionName);
                    IsConditionDropdownEnabled = false;
                    #endregion
                    //           var selectedActionCondition = HenkatenActionConditionList
                    //.FirstOrDefault(x => x.ACTION_CONDITION.ToLower() == selectedHenkaten.HENKATEN_ACTION.ToLower());

                    //           var actionCondition = selectedActionCondition?.ACTION_CONDITION;
                    //           HenkatenActionIndex = HenkatenActionStringList.IndexOf(actionCondition);

                    HenkatenDescription = selectedHenkaten.HENKATHEN_DESCRIPTION;
                    IsPredefinedHenkaten = false;
                    IsHenkatenDescriptionEnabled = false; 

                }
                else
                {
                    HenkatenConditionList = App.Database.GetHenkatenConditionList();
                    HenkatenConditionStringList = new List<string>() { StringResource.SelectText };
                    HenkatenConditionList.ForEach(x => HenkatenConditionStringList.Add(x.HENKATHEN_CONDITION_NAME));
                    HenkatenActionIndex = HenkatenCategoryIndex = HenkatenConditionIndex = 0;
                    HenkatenDescription = "";
                    IsConditionDropdownEnabled = false;
                    IsPredefinedHenkaten = true;
                    IsHenkatenDescriptionEnabled = true;
                }
            }
            catch (Exception ex)
            {

            }

        }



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

        private void FilterConditionBasedonCategory(int category)
        {
            try
            {
                var filteredcondition = HenkatenConditionList.Where(p => p.PK_ID_HENKATHEN_CATEGORY == category).ToList();
                HenkatenConditionStringList = new List<string>() { StringResource.SelectText };
                filteredcondition.ForEach(x => HenkatenConditionStringList.Add(x.HENKATHEN_CONDITION_NAME));
                var tempList = HenkatenConditionStringList;
                HenkatenConditionStringList = null;
                HenkatenConditionStringList = tempList;
                FilteredHenkatenConditionList = filteredcondition;
            }
            catch (Exception ex)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            
            {
                Console.WriteLine(ex.ToString());
            }

        }

        /// <summary>
        /// Submit action.
        /// </summary>
        public async Task SubmitAction()
        {
            if (IsSourceScreen == 1)
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading("Adding Henkaten...");
                    try
                    {
                        if ((IsNewDefinedHenkatenVisible && HenkatenCategoryIndex > 0 && HenkatenConditionIndex > 0 && HenkatenActionIndex > 0 && !string.IsNullOrWhiteSpace(HenkatenDescription) && !string.IsNullOrWhiteSpace(HenkatenName)) || (PredefinedHenkatenIndex > 1 && HenkatenActionIndex > 0))
                        {
                            if (processCategory == "Inspection Process" &&
                                HenkatenActionConditionList[HenkatenActionIndex - 1].ACTION_CONDITION.Equals("NOT MANAGED"))
                            {
                                await _pageDialogService.DisplayAlertAsync(
                                 "Alert!",
                                 "Declare the Inspection Process as 'Pending'.\nCurrently Declared as 'NOT MANAGED' due to Henkaten.",
                                 StringResource.OkText
                             );


                                HenkatenActionIndex = 0;

                            }
                            else if (PredefinedHenkatenList.Any(x => x.DEFINED_HENKATHEN_NAME.Equals(HenkatenName, StringComparison.OrdinalIgnoreCase)) && !(string.IsNullOrWhiteSpace(HenkatenName) && IsNewDefinedHenkatenVisible))
                            {
                                await _pageDialogService.DisplayAlertAsync(string.Empty, "Defined Henkaten with the same name already exists", StringResource.OkText);
                                CanExecute = true;
                                UserDialogs.Instance.HideLoading();
                                return;
                            }
                            TB_R_ADDHENKATEN_DETAILS tB_R_ADDHENKATEN_DETAILS = new TB_R_ADDHENKATEN_DETAILS();
                            tB_R_ADDHENKATEN_DETAILS.PK_ID = 1;
                            tB_R_ADDHENKATEN_DETAILS.PK_ID_PROCESS = Convert.ToInt32(HenkatenDetails.Henkaten_PK_ID_Process);
                            tB_R_ADDHENKATEN_DETAILS.HENKATEN_NAME = PredefinedHenkatenIndex > 1? PredefinedHenkatenList[PredefinedHenkatenIndex - 2].DEFINED_HENKATHEN_NAME : HenkatenName;
                            tB_R_ADDHENKATEN_DETAILS.PK_ID_CATEGORY = Convert.ToInt32(HenkatenCategoryList[HenkatenCategoryIndex - 1].PK_ID);
                            tB_R_ADDHENKATEN_DETAILS.PK_ID_CONDITION = Convert.ToInt32(FilteredHenkatenConditionList[HenkatenConditionIndex - 1].PK_ID);
                            tB_R_ADDHENKATEN_DETAILS.HENKATEN_ACTION = HenkatenActionConditionList[HenkatenActionIndex - 1].ACTION_CONDITION;
                            tB_R_ADDHENKATEN_DETAILS.HENKATEN_DESCRIPTION = HenkatenDescription;
                            tB_R_ADDHENKATEN_DETAILS.IsPredefinedHenkaten = PredefinedHenkatenIndex > 1 ? 1 : 0;
                            App.Database.SaveHenkatenAddDetails(tB_R_ADDHENKATEN_DETAILS);
                            

                            if (PredefinedHenkatenIndex > 1)
                            {
                                await NavigationService.NavigateAsync("HenkatenSelectionCriteriaPage");
                            }
                            else
                            {
                                await NavigationService.NavigateAsync("AddDefectPage");
                            }

                        }
                        else
                        {
                            if (HenkatenCategoryIndex == -1 || HenkatenCategoryIndex == 0)
                            {
                                await _pageDialogService.DisplayAlertAsync(string.Empty, "Please select Henkaten Category", StringResource.OkText);
                            }
                            else if (HenkatenConditionIndex == -1 || HenkatenConditionIndex == 0)
                            {
                                await _pageDialogService.DisplayAlertAsync(string.Empty, "Please select Henkaten Condition", StringResource.OkText);
                            }
                            else if (HenkatenActionIndex == -1 || HenkatenActionIndex == 0)
                            {
                                await _pageDialogService.DisplayAlertAsync(string.Empty, "Please select Henkaten Action", StringResource.OkText);
                            }

                            else if (string.IsNullOrEmpty(HenkatenDescription))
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
            else if (IsSourceScreen==2)
            {
                try 
                {
                    if(string.IsNullOrWhiteSpace(ActionDescription))
                    {
                        await _pageDialogService.DisplayAlertAsync(string.Empty, "Please enter Action Description", StringResource.OkText);
                    }
                    else if (IsClosed)
                    {
                        GlobalSettings.Instance.VehicleScanValidation = 1;
                        var navigationParameters = new Prism.Navigation.NavigationParameters
                                                {
                                                    { "UPDATEACTIONS", "CaptureHenkatenPage" },
                                                    { "PK_ID_HENKATEN", PK_ID_HENKATEN },
                                                    {"PK_ID_PROCESS", processID },
                                                    {"ACTIONDESCRIPTION", ActionDescription },
                                                    {"ISCLOSED",IsClosed }
                                                    
                                                };
                        await NavigationService.NavigateAsync("VehicleScanPage", navigationParameters);
                    }
                    else
                    {
                        var UpdateDetail = new PutHenkatenUpdateDetailsIP
                        {
                            pk_Id_Henkathen = Convert.ToDecimal(PK_ID_HENKATEN),
                            pk_Id_Process = processID,
                            userId = GlobalSettings.Instance.GlobalUserID,
                            action_Description = ActionDescription,
                            is_closed = Convert.ToDecimal(IsClosed),
                            vin = string.Empty,
                            subAssy_Part = string.Empty,
                            shift_Id = Convert.ToDecimal(GlobalSettings.Instance.GlobalShiftID)

                        };
                        var response = await _vDEMServices.PutHenkatenUpdateDetails(UpdateDetail);
                        if (response != null && response.returnValue < 0)
                            await _pageDialogService.DisplayAlertAsync(string.Empty, response.returnMessage, StringResource.OkText);
                        DependencyService.Get<IToastMessage>().Show("Updated  Details successfully");
                        await NavigationService.NavigateAsync("HenkatenDetailsPage");


                    }
                }
                catch (Exception ex)
                {
                    App.WriteLog.Log("Update Details " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                }
                finally
                {
                    UserDialogs.Instance.HideLoading();
                    CanExecute = true;
                }
            }
            else return;
        }

        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            if (parameters.ContainsKey("HenkatenDetails"))
            {
                HenkatenAction = "Capture Henkaten";
                IsConditionDropdownEnabled = false;
                IsNewDefinedHenkatenVisible = false;
                IsPredefinedHenkatenVisible = true;
                IsNewDefinedHenkatenEnabled = true;
                IsPredefinedHenkaten = true;
                IsHenkatenDescriptionEnabled = true;
                IsActionDesciptionVisible = false;
                IsActionDesciption = false;
                IsRegNoVisible = false;
                IsHenkatenActionEnabled = true;
                var henkatenDetails = parameters["HenkatenDetails"] as HenkatenDetailsModel;
                OnLoad(henkatenDetails);
            }
            else if (parameters.ContainsKey("UpdateAction"))
            {
                HenkatenAction = "Update Henkaten";
                HenkatenDefined = "Defined Henkaten";
                var action = parameters["UpdateAction"] as string;
                if (action == "CaptureHenkatenPage" && parameters.ContainsKey("PK_ID_HENKATEN"))
                {
                    PK_ID_HENKATEN = (double)parameters["PK_ID_HENKATEN"];
                    RegNo = (string)parameters["RegNo"];
                    if (parameters.ContainsKey("SwipeAction"))
                        {
                        HenkatenAction = "Close Henkaten";
                        SwipeAction = (string)parameters["SwipeAction"];
                        IsClosed = true;
                    }
                    OnLoad(null);
                }
            }
        }
        async void OnLoad(HenkatenDetailsModel henkatenDetails)
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                if (henkatenDetails != null)
                {
                    HenkatenDetails = henkatenDetails;
                    if (!string.IsNullOrWhiteSpace(henkatenDetails.Source_Screem))
                    {
                        if (HenkatenDetails.Source_Screem == "ProcessListScreen")
                        {
                            ProcessName = HenkatenDetails.Henkaten_Process_Name;
                            IsNewDefinedHenkatenVisible = false;
                            IsSourceScreen = 1;
                            processID = henkatenDetails.Henkaten_PK_ID_Process;
                            HenkatenRegNo = RegNo;
                             processCategory = App.Database.GetProcessCategoryById(processID);
                            if (processCategory == "Manufacturing Process")
                            {
                                HenkatenActionConditionList = new List<TB_M_HENKATEN_ACTION_CONDITION>();
                                HenkatenActionConditionList = App.Database.GetHenkatenActionConditionList();
                                string plantCode = GlobalSettings.Instance.GlobalPlantCode;
                                int pendingProcessId = App.Database.GetProcessPendingIdFromConfiguration(plantCode);
                                HenkatenActionConditionList = HenkatenActionConditionList
                                .Where(x => x.PK_ID != pendingProcessId)
                                .ToList();
                                HenkatenActionStringList = new List<string>() { StringResource.SelectText };
                                HenkatenActionConditionList.ForEach(x => HenkatenActionStringList.Add(x.ACTION_CONDITION));
                                var a = HenkatenActionStringList;
                                HenkatenActionStringList = new List<string>();
                                HenkatenActionStringList = a;
                            }
                        }
                    }
                }
                else
                {
                    var UpdateDetails = new GetUpdateDetailsIP { pk_Id_Henkaten = PK_ID_HENKATEN };
                    var response = await _vDEMServices.GetHenkatenUpdateDetails(UpdateDetails);
                    if (response != null)
                    {
                        if (response.returnValue >= 0)
                        {

                            ProcessName = response.process_Name;
                            HenkatenRegNo = RegNo;
                            HenkatenName = response.henkaten_Name;
                            HenkatenCategoryIndex = HenkatenCategoryList.FindIndex(x => x.PK_ID == response.category_id) + 1;
                            HenkatenConditionIndex = FilteredHenkatenConditionList.FindIndex(x => x.PK_ID == response.condition_id) + 1;
                            HenkatenActionIndex = HenkatenActionConditionList.FindIndex(x => x.ACTION_CONDITION?.ToUpper() == response.henkaten_Action?.ToUpper()) + 1;
                            HenkatenDescription = response.henkaten_Descritption;
                            processID = response.processID;
                        }
                    }
                    IsNewDefinedHenkatenVisible = true;
                    IsPredefinedHenkatenVisible = false;
                    IsNewDefinedHenkatenEnabled = false;
                    IsPredefinedHenkaten = false;
                    IsConditionDropdownEnabled = false;
                    IsHenkatenDescriptionEnabled = false;
                    IsActionDesciption = true;
                    IsRegNoVisible = true;
                    if (SwipeAction== "SwipeAction")
                    {
                        IsActionDesciptionVisible = true;
                    }
                    else
                    {
                        IsActionDesciptionVisible = false;
                    }

                        IsSourceScreen = 2;

                    IsHenkatenActionEnabled = false;
                    RequestScrollToActionDescription?.Invoke();
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectSummary ViewModel OnLoad: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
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

                    var page = new AbortActionPopup((x) => ConfirmAbort(x));
                    await PopupNavigation.Instance.PushAsync(page);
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

                if (GlobalSettings.Instance.FunctionalAccess == "Henkaten Management" || GlobalSettings.Instance.IsHenkatenManagement)
                {
                    App.Database.ClearHenkatenDetails();
                    await NavigationService.NavigateAsync("HenkatenListPage");
                }


                //To vehicle summary
            }
        }

        private async Task EditorDescriptionEntry()
        {
            try
            {
                if (CanExecute && IsHenkatenDescriptionEnabled)
                {
                    CanExecute = false;
                    DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();
                    MessagingCenter.Subscribe<AddDefectDescriptionDetail>(this, "PopUpData", async (value) =>
                    {
                        string receivedData = value.messageDescription;
                        HenkatenDescription = receivedData;
                        //await SubmitAction();
                        MessagingCenter.Unsubscribe<AddDefectDescriptionDetail>(this, "PopUpData");
                        //MyLabel.Text = receivedData;
                    });

                    var page = new AddDefectDescription(HenkatenDescription, "Henkaten Description*");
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

        private async Task ActionEditorDescriptionEntry()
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
                        ActionDescription = receivedData;
                        //await SubmitAction();
                        MessagingCenter.Unsubscribe<AddDefectDescriptionDetail>(this, "PopUpData");
                        //MyLabel.Text = receivedData;
                    });

                    var page = new AddDefectDescription(ActionDescription, "Action Description*");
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
    }
}
