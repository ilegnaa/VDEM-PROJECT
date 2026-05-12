using Acr.UserDialogs;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views;
using Xamarin.Forms;
using System.Collections.ObjectModel;
using VDEM.Mobile.Interfaces;
using Acr.UserDialogs;
using VDEM.Lib.Interface.DefectSummary;
using System.Security.Policy;
using System.Threading.Tasks;


namespace VDEM.Mobile.ViewModels
{
    public class DefectSummaryViewModel : ViewModelBase
    {

        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        

        private bool _isRefreshing;
        public bool IsRefreshing
        {
            get => _isRefreshing;
            set => SetProperty(ref _isRefreshing, value);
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
            set { _shiftName = value; }
        }

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }
        private string _pageTitle;
        public string PageTitle
        {
            get { return _pageTitle; }
            set { _pageTitle = value; }
        }

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }
        private bool _isDefectErrorMsgVisible;
        public bool IsDefectErrorMsgVisible
        {
            get { return _isDefectErrorMsgVisible; }
            set { SetProperty(ref _isDefectErrorMsgVisible, value); }
        }
        private bool _isDefectListVisible;
        public bool IsDefectListVisible
        {
            get { return _isDefectListVisible; }
            set { SetProperty(ref _isDefectListVisible, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private int _selectedShopID;
        public int SelectedShopID
        {
            get { return _selectedShopID; }
            set { SetProperty(ref _selectedShopID, value); }
        }
        private string _shopSelection;
        public string ShopSelection
        {
            get { return _shopSelection; }
            set { SetProperty(ref _shopSelection, value); }
        }
        private string _defectSummaryTitle;
        public string DefectSummaryTitle
        {
            get { return _defectSummaryTitle; }
            set { SetProperty(ref _defectSummaryTitle, value); }
        }
        private int _userShopID;
        public int UserShopID
        {
            get { return _userShopID; }
            set { SetProperty(ref _userShopID, value); }
        }
        private ObservableCollection<DefectSummaryModel> _defectSummaryList;
        public ObservableCollection<DefectSummaryModel> DefectSummaryList
        {
            get { return _defectSummaryList; }
            set { SetProperty(ref _defectSummaryList, value); }
        }

        public ICommand CancelCommand { get; }
        public ICommand VehicleInfoCommand { get; }
        public ICommand StartRepairCommend { get; }
        public ICommand StartDeclaration { get; }
        public ICommand TotalSummaryTapped { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ItemTapped { get; set; }


        public DefectSummaryViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            try
            {
                _pageDialogService = pageDialogService;
                _vDEMServices = vDEMServices;
                UserID = GlobalSettings.Instance.GlobalUserID;
                ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
                CanExecute = true;
                DefectSummaryList = new ObservableCollection<DefectSummaryModel>();
                ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
                CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
                VehicleInfoCommand = new DelegateCommand(OnVehicleInfo).ObservesCanExecute(() => CanExecute);
                StartRepairCommend = new DelegateCommand(OnStartRepair).ObservesCanExecute(() => CanExecute);
                StartDeclaration = new DelegateCommand(OnDeclaration).ObservesCanExecute(() => CanExecute);
                TotalSummaryTapped = new DelegateCommand(OnTotalSummaryTapped).ObservesCanExecute(() => CanExecute);
                PageTitle = "Defects List" + " " + GlobalSettings.Instance.PageTitle;
                DefectSummaryTitle = GlobalSettings.Instance.IsLineScanned == true ? GlobalSettings.Instance.GlobalLineName + " - Defect Summary" : (GlobalSettings.Instance.IsProcessScanned == true ? GlobalSettings.Instance.GlobalProcessName + " - Defect Summary" : GlobalSettings.Instance.GlobalGroupName + " - Defect Summary");
                ItemTapped = new DelegateCommand<DefectSummaryModel>(ItemClickedAction).ObservesCanExecute(() => CanExecute);
                RefreshCommand = new DelegateCommand(OnRefresh);

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectSummaryViewModel: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            

        }

        private void ItemClickedAction(DefectSummaryModel model)
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    NavigationParameters np = new NavigationParameters();
                    np.Add("Defect_Detail", model);
                    NavigationService.NavigateAsync("DefectDetailsPage", np);
                }
                
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("ItemClickedAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }

        private void OnDeclaration()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.IsSingleDefectAddition = true;
                    
                    NavigationService.NavigateAsync("ProcessSelectionPage");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectSummaryViewModel OnDeclaration: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }

        private async void OnTotalSummaryTapped()
        {
            try
            {
                CanExecute = false; 

                await NavigationService.NavigateAsync("TotalDefectSummaryPage");
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnTotalSummaryTapped: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);

            }
            finally
            {
                CanExecute = true; 
            }
        }

        private void OnRepair()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    NavigationService.NavigateAsync("DefectDetailsPage");
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectSummaryViewModel OnRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }

        private void OnStartRepair()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.IsInlineRepairMain = true;
                    NavigationService.NavigateAsync("VehicleScanPage");
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectSummaryViewModel OnStartRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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
                App.WriteLog.Log("DefectSummaryViewModel OnVehicleInfo:" + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }

        public void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    App.Database.DeleteDefects();
                    App.Database.Clear_CriticalPartData();
                    NavigationService.NavigateAsync("ShopDefectCountPage");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectSummaryViewModel OnCancel: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }

        
        async void OnLoad()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");

                var defectSummaryIP = new GetDefectSummaryIP { userId = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };
                if (GlobalSettings.Instance.IsLineScanned)
                {
                    defectSummaryIP.lineID = Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID);

                }
                else if (GlobalSettings.Instance.IsGroupScanned)
                {
                    defectSummaryIP.groupID = Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                else
                {
                    defectSummaryIP.processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                defectSummaryIP.userDivID = GlobalSettings.Instance.UserDivId;
                defectSummaryIP.selectedShopID = GlobalSettings.Instance.SelectedShopId;
                defectSummaryIP.userShopID = GlobalSettings.Instance.UserShopId;
                defectSummaryIP.selectedDivID = GlobalSettings.Instance.SelectedDivId;
                defectSummaryIP.OnShopSelected = GlobalSettings.Instance.OnShopDeclared;
                defectSummaryIP.ByShopSelected = GlobalSettings.Instance.ByShopDeclared;
                defectSummaryIP.isSubAssy = GlobalSettings.Instance.IsSubAssyLine;
                var access = GlobalSettings.Instance.FunctionalAccess;
                defectSummaryIP.isInspectionProcess =(access == "Quality Inspection+Pending Inspection+Henkaten" || access == "Quality Gate+Pending Inspection+Inline Repair+Henkaten") ? 1 : 0;
                var response = await _vDEMServices.GetDefectSummary(defectSummaryIP);
                if (response != null)
                {
                    if (response.returnValue >= 0)      
                    {
                        App.Database.DeleteDefectSummary();
                        if (response.tB_M_DEFECT_SUMMARY != null && response.tB_M_DEFECT_SUMMARY.Count > 0)
                        {
                            DefectSummaryList = new ObservableCollection<DefectSummaryModel>();
                            App.Database.SaveDefect_SummaryBulk(response.tB_M_DEFECT_SUMMARY);
                            foreach (var defect in response.tB_M_DEFECT_SUMMARY)
                            {
                                DefectSummaryModel defectSummaryModel = new DefectSummaryModel();
                                defectSummaryModel.Defect_Description = defect.DEFECT_DESCRIPTION;
                                defectSummaryModel.Body_No = defect.BODY_NO;
                                defectSummaryModel.VIN_NO = defect?.VIN_NO;
                                defectSummaryModel.SUB_ASSEMBLY_PART_NUMBER = defect?.SUB_ASSEMBLY_PART_NUMBER;
                                defectSummaryModel.PK_ID_SUBASSEMBLY = defect.PK_ID_SUBASSEMBLY;
                                defectSummaryModel.IsPriorityImageVisible = defect.PK_ID_CHK_ITEM_PRIORITY != 0 ? true : false;
                                if (defect.PK_ID_CHK_ITEM_PRIORITY != 0)
                                {
                                    defectSummaryModel.Priority_Image = DependencyService.Get<IAccessFileService>().RetriveFile(App.Database.Get_DeefectPriority(Convert.ToDecimal(defect.PK_ID_CHK_ITEM_PRIORITY)));

                                }
                                defectSummaryModel.IsVehicleInQI = defect.IS_VEHICLE_IN_QI;
                                defectSummaryModel.PK_ID_VEHICLE = defect.PK_ID_VEHICLE;
                                defectSummaryModel.PK_ID_VEH_DEFECT_H = defect.PK_ID_VEH_DEFECT_H;
                                defectSummaryModel.Defect_Description = defect.DEFECT_DESCRIPTION;
                                defectSummaryModel.DEFECT_RANK_NAME = defect.DEFECT_RANK_NAME;
                                DefectSummaryList.Add(defectSummaryModel);

                            }
                        }
                        else
                        {
                            DefectSummaryList.Clear() ;
                        }
                        if(DefectSummaryList.Count > 0)
                        {
                            IsDefectErrorMsgVisible = false;
                            IsDefectListVisible = true;
                        }
                        else
                        {
                            IsDefectErrorMsgVisible = true;
                            IsDefectListVisible = false;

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
                App.WriteLog.Log("DefectSummary ViewModel OnLoad: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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

        private async void OnRefresh()
        {
            try
            {
                IsRefreshing = true;
                await Task.Delay(200);
                OnLoad();               
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnRefresh: " + ex.Message, ex.Source, "");
            }
            finally
            {
                IsRefreshing = false;
            }
        }
    }
}
