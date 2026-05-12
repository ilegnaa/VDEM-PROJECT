using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Xamarin.Forms;
using VDEM.Mobile.Models;
using Prism.Navigation;
using Prism.Services;
using System;
using VDEM.Mobile.Services;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using VDEM.Mobile.Resources.AppResources;
using static Android.App.Assist.AssistStructure;
using Rg.Plugins.Popup.Services;
using VDEM.Mobile.Views.Popup;
using System.ComponentModel;
using Xamarin.Essentials;
using Acr.UserDialogs;
using VDEM.Lib.Interface.HenkatenManagement;
using static Android.Graphics.ColorSpace;
using VDEM.Mobile.Interfaces;

namespace VDEM.Mobile.ViewModels
{
    public class ProcessListViewModel : ViewModelBase
    {
        private ObservableCollection<InspectionProcessModel> _lists;
        
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }

        public DateTime _date = DateTime.Now;
        public DateTime Date => _date;

        private string _shiftName;
        public string ShiftName
        {
            get { return _shiftName; }
            set { SetProperty(ref _shiftName, value); }
        }
        
        

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { SetProperty(ref _userID, value); }
        }

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }

        private string _selectedProcessCode;
        public string SelectedProcessCode
        {
            get => _selectedProcessCode;
            set => SetProperty(ref _selectedProcessCode, value);
        }

        // private List<TB_M_PROCESS_MASTER> _processList;
        private List<string> _processStringList;


        public List<string> ProcessStringList
        {
            get => _processStringList;
            set => SetProperty(ref _processStringList, value);
        }

        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
       
        public ObservableCollection<InspectionProcessModel> Lists
        {
            get => _lists;
            set => SetProperty(ref _lists, value);
        }

        private bool _isSelectAllChecked;
        public bool IsSelectAllChecked
        {
            get { return _isSelectAllChecked; }
            set { SetProperty(ref _isSelectAllChecked, value); }

        }
        private bool _isAddHenkatenVisible;
        public bool IsAddHenkatenVisible
        {
            get { return _isAddHenkatenVisible; }
            set { SetProperty(ref _isAddHenkatenVisible, value); }

        }
        private bool _isSelectAllProcessing;
        public bool IsSelectAllProcessing
        {
            get { return _isSelectAllProcessing; }
            set { SetProperty(ref _isSelectAllProcessing, value); }

        }
        private bool _isIndividualCheckboxProcessing;
        public bool IsIndividualCheckboxProcessing
        {
            get { return _isIndividualCheckboxProcessing; }
            set { SetProperty(ref _isIndividualCheckboxProcessing, value); }

        }
        private List<OpenHenkatenModel> _openhenkatenList;
        public List<OpenHenkatenModel> OpenHenkatenLists
        {
            get => _openhenkatenList;
            set => SetProperty(ref _openhenkatenList, value);
        }

        public ICommand CancelCommand { get; }

        public ICommand AddHenkatenCommand { get; set; }
        public ICommand DeclareNoChangeCommand { get; set; }
        public ICommand ProcessSelectedCommand { get; }
        public ICommand ToggleSelectAllCommand { get; }


        public ProcessListViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices)
            : base(navigationService)
        {
            try
            {
                _pageDialogService = pageDialogService;
                _vDEMServices = vDEMServices;
                IsAddHenkatenVisible = true;
                // Initialize properties
                UserID = GlobalSettings.Instance.GlobalUserID;
                ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
                CanExecute = true;
                ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
                // Initialize commands
                CancelCommand = new DelegateCommand(OnCancel).ObservesCanExecute(() => CanExecute);
                AddHenkatenCommand = new DelegateCommand(async () => await AddHenkatenClicked()).ObservesCanExecute(() => CanExecute);
                DeclareNoChangeCommand = new DelegateCommand(async () => await DeclareNoChangeClicked()).ObservesCanExecute(() => CanExecute);
                // Load process list from the database
                LoadProcessListAsync();
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("ProcessListViewModel Constructor: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
           


          
        }
        

        private async Task LoadProcessListAsync()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");

                var henkatenprocessdetailsIP = new GetProcessListIP { userId = GlobalSettings.Instance.GlobalUserID, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };
                if (GlobalSettings.Instance.IsLineScanned)
                {
                    henkatenprocessdetailsIP.lineID = Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID);

                }
                else if (GlobalSettings.Instance.IsGroupScanned)
                {
                    henkatenprocessdetailsIP.groupID = Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                else
                {
                    henkatenprocessdetailsIP.processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                henkatenprocessdetailsIP.Functional_Access = GlobalSettings.Instance.FunctionalAccess;
                var response = await _vDEMServices.GetHenkatenProcessDetails(henkatenprocessdetailsIP);
                if (response != null)
                {
                    if (response.returnValue >= 0)
                    {
                        
                        if (response.henkatenProcessDetails != null && response.henkatenProcessDetails.Count > 0)
                        {
                            Lists = new ObservableCollection<InspectionProcessModel>();
                            foreach (var defect in response.henkatenProcessDetails)
                            {
                               InspectionProcessModel model = new InspectionProcessModel();
                                model.Process = defect.Process_Name;
                                model.ProcessId = defect.PK_ID_PROCESS;
                                model.ColorCode = defect.Henkaten_Status == "Henkaten Not Declared" ? "#FFFFFF" : (defect.Henkaten_Status == "Henkaten Declared" ? "#FCE6D8" : "#DEF1CA");
                                model.BordercolorCode = defect.Henkaten_Status == "Henkaten Not Declared" ? "#000000" : (defect.Henkaten_Status == "Henkaten Declared" ? "#FF0000" : "#008000");
                                model.Henkaten_Status = defect.Henkaten_Status == "Henkaten Not Declared" ? 0 : (defect.Henkaten_Status == "Henkaten Declared" ? 1 : 2);
                                Lists.Add(model);
                            }
                            OpenHenkatenLists = new List<OpenHenkatenModel>();
                            foreach (var defect in response.openHenkaten)
                            {
                                OpenHenkatenModel model = new OpenHenkatenModel();
                                model.Process_Name = defect.Process_Name;
                                model.PK_ID_PROCESS = defect.PK_ID_PROCESS;
                                model.Henkaten_Description = defect.Henkaten_Description;
                                model.Henkaten_Reg_No = defect.Henkaten_Reg_No;
                                model.Prev_Henkaten_Id = defect.PK_ID_PREV_HENKATEN;
                                OpenHenkatenLists.Add(model);
                            }

                        }
                        else
                        {
                            Lists.Clear();
                        }
                        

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
                App.WriteLog.Log("ProcessListViewModel ViewModel OnLoad: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }

        }
        private async Task AddHenkatenClicked()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");
                if (CanExecute)
                {
                    CanExecute = false;
                    if(Lists.Where(x=>x.IsSelected).Count() == 1)
                    {
                        var selectedprocess = Lists.Where(x => x.IsSelected).FirstOrDefault();
                        if (selectedprocess != null) 
                        {
                            HenkatenDetailsModel henkatenDetailsModel = new HenkatenDetailsModel();
                            henkatenDetailsModel.Henkaten_PK_ID_Process = selectedprocess.ProcessId;
                            henkatenDetailsModel.Henkaten_Process_Name = selectedprocess.Process;
                            henkatenDetailsModel.Source_Screem = "ProcessListScreen";
                            var navigationParams = new NavigationParameters();
                            navigationParams.Add("HenkatenDetails", henkatenDetailsModel);
                            if (OpenHenkatenLists.Where(x => x.PK_ID_PROCESS == selectedprocess.ProcessId).Count() > 0)
                            {
                                var popup = new HenkatenAddProcessPopup(OpenHenkatenLists.Where(x => x.PK_ID_PROCESS == selectedprocess.ProcessId).ToList(), NavigationService);

                                // Subscribe to the popup's event
                                popup.OnPopupClosed += async (s, response) =>
                                {
                                    if (response == "Add New")
                                    {

                                        await NavigationService.NavigateAsync("CaptureHenkatenPage", navigationParams);
                                    }
                                    else if (response == "Cancel")
                                    {
                                        await LoadProcessListAsync();
                                       
                                    }
                                };

                                // Show the popup
                                await PopupNavigation.Instance.PushAsync(popup);
                              
                            }
                            else
                            {
                                await NavigationService.NavigateAsync("CaptureHenkatenPage", navigationParams);
                            }
                            
                            
                        }
                    } 
                    else
                    {
                        await _pageDialogService.DisplayAlertAsync(string.Empty, "Please select one process to proceed", StringResource.OkText);
                    }
                    
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("HenkatenViewModel AddHenkatenClicked: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }
        private async Task DeclareNoChangeClicked()
        {
          
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");
                if (CanExecute)
                {
                    if (Lists.Count(x => x.IsSelected && (x.Henkaten_Status == 0)) > 0)
                    {
                        var NotDeclaredList = Lists.Where(x => x.IsSelected && x.Henkaten_Status == 0).ToList();
                        var filteredOpenHenkatenList = OpenHenkatenLists
                    .Where(openHenkaten => NotDeclaredList.Any(process => process.ProcessId == openHenkaten.PK_ID_PROCESS))
                    .ToList();
                        if (filteredOpenHenkatenList.Any())
                        {
                            var popup = new PreviousHenkatenMapPopup(filteredOpenHenkatenList.ToList(), NavigationService);

                            // Subscribe to the popup's event
                            popup.OnPopupClosed += async (s, res) =>
                            {
                                if (res == "OK")
                                {
                                    ProcessDeclareNoChange();

                                }
                                
                            };
                            await PopupNavigation.Instance.PushAsync(popup);

                        }
                        else
                        {
                            ProcessDeclareNoChange();
                        }
                       
                    }
                    else if(Lists.Count(x => x.IsSelected && x.Henkaten_Status != 0) > 0)
                    {
                        await _pageDialogService.DisplayAlertAsync(string.Empty, "Henkaten already declared for the process", StringResource.OkText);
                        foreach (var item in Lists)
                        {
                            item.IsSelected = false;
                        }
                        IsSelectAllChecked = false;
                    }
                    else
                    {
                        await _pageDialogService.DisplayAlertAsync(string.Empty, "Please select one process to proceed", StringResource.OkText);
                    }


                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("HenkatenViewModel DeclareNoChangeClicked: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }
        private async void ProcessDeclareNoChange()
        {
            List<int> processId = new List<int>();
            Dictionary<int, List<decimal>> keyValuePairs = new Dictionary<int, List<decimal>>();
            try
            {
                foreach (var item in Lists)
                {
                    if (item.IsSelected && item.Henkaten_Status == 0)
                    {
                        processId.Add(Convert.ToInt32(item.ProcessId));
                        if (OpenHenkatenLists.Where(x => x.PK_ID_PROCESS == item.ProcessId).Count() > 0)
                        {
                            var henkatenRefs = OpenHenkatenLists.Where(x => x.PK_ID_PROCESS == item.ProcessId).Select(x => x.Prev_Henkaten_Id).ToList();
                            if (keyValuePairs.ContainsKey(Convert.ToInt32(item.ProcessId)))
                            {

                                keyValuePairs[Convert.ToInt32(item.ProcessId)].AddRange(henkatenRefs);
                            }
                            else
                            {

                                keyValuePairs.Add(Convert.ToInt32(item.ProcessId), henkatenRefs);
                            }
                        }
                        else
                        {
                            if (!keyValuePairs.ContainsKey(Convert.ToInt32(item.ProcessId)))
                            {
                                keyValuePairs.Add(Convert.ToInt32(item.ProcessId), null);
                            }
                        }
                    }


                }

                var openHenkatenIP = new MapOpenHenkatenDetailsIP { User_Id = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };
                if (processId.Count > 0)
                {
                    var tbmProcessdtls = App.Database.GetProcessDetails(Convert.ToDecimal(processId[0]));
                    if (tbmProcessdtls != null)
                    {
                        openHenkatenIP.PK_ID_PLANT = Convert.ToInt32(tbmProcessdtls.PK_ID_PLANT);
                        openHenkatenIP.PK_ID_LINE = Convert.ToInt32(tbmProcessdtls.PK_ID_LINE);
                        openHenkatenIP.divisionId = Convert.ToInt32(tbmProcessdtls.PK_ID_DIVISION);
                    }
                }
                openHenkatenIP.PK_ID_PROCESS_LIST = processId;
                openHenkatenIP.PK_ID_HENKATEN_REF_MAP = keyValuePairs;
                var response = await _vDEMServices.DeclareHenkatenAsNoChange(openHenkatenIP);
                if (response != null && response.returnValue >= 0)
                {
                    DependencyService.Get<IToastMessage>().Show("No change declared successfully");
                    await LoadProcessListAsync();
                }
                else
                {
                    await _pageDialogService.DisplayAlertAsync("Alert", response.returnMessage, StringResource.OkText);
                }
                IsAddHenkatenVisible = true;
                IsSelectAllChecked = false;


            }
            catch (Exception ex)
            {

            }

        }
        private async void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                   await NavigationService.NavigateAsync("HenkatenListPage");
                    
                    
                    
                }
            }
            catch (Exception ex)
            {
                // Handle the exception
            }
            finally
            {
                CanExecute = true;
            }
        }


        public void UpdateSelectAllCheckbox()
        {
            try
            {
                IsIndividualCheckboxProcessing = true;
                if (!IsSelectAllProcessing)
                {
                    if(Lists.Where(x => x.Henkaten_Status == 0).Count() > 0)
                    IsSelectAllChecked = IsSelectAllChecked = Lists.Where(item => item.Henkaten_Status == 0).All(item => item.IsSelected);
                }

                if (Lists.Where(x => x.IsSelected).Count() > 1)
                {
                    IsAddHenkatenVisible = false;
                }
                else
                {

                    IsAddHenkatenVisible = true;
                }
                IsIndividualCheckboxProcessing = false;
            }
            catch (Exception ex)
            {
                // Handle the exception
            }
            finally
            {
                CanExecute = true;
            }

        }

        public void SelectAllChecked()
        {
            try
            {
                IsSelectAllProcessing = true;
                if (!IsIndividualCheckboxProcessing)
                {
                    foreach (var process in Lists)
                    {
                        if (IsSelectAllChecked)
                        {
                            if (process.Henkaten_Status == 0)
                                process.IsSelected = IsSelectAllChecked;
                        }
                        else
                        {
                            process.IsSelected = false;
                        }
                        
                    }
                    
                }
                IsSelectAllProcessing = false;
                if (Lists.Where(x => x.IsSelected).Count() > 1)
                {
                    IsAddHenkatenVisible = false;
                }
                else
                {
                    IsAddHenkatenVisible = true;
                }
               
            }
            catch (Exception ex)
            {
               
            }
        }
    }
}
