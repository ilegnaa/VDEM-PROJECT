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


namespace VDEM.Mobile.ViewModels
{
    public class FilterDefectSummaryViewModel : ViewModelBase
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
        private ObservableCollection<DefectSummaryModel> _filteredDefectSummaryList;
        public ObservableCollection<DefectSummaryModel> FilteredDefectSummaryList
        {
            get { return _filteredDefectSummaryList; }
            set { SetProperty(ref _filteredDefectSummaryList, value); }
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


        public ICommand CancelCommand { get; }

        public ICommand VehicleInfoCommand { get; }

        public ICommand StartRepairCommend { get; }

        public ICommand StartDetail { get; }

        public ICommand StartDeclaration { get; }

        public ICommand TotalSummaryTapped { get; }


        public ICommand ItemTapped { get; set; }


        public FilterDefectSummaryViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
            VehicleInfoCommand = new DelegateCommand(OnVehicleInfo).ObservesCanExecute(() => CanExecute);
            StartRepairCommend = new DelegateCommand(OnStartRepair).ObservesCanExecute(() => CanExecute);
            StartDeclaration = new DelegateCommand(OnDeclaration).ObservesCanExecute(() => CanExecute);
            TotalSummaryTapped = new DelegateCommand(OnTotalSummaryTapped).ObservesCanExecute(() => CanExecute);
            PageTitle = "Defects List" + " - " + App.Database.Get_CriticalPartData()?.BODY_NO; DefectSummaryTitle = GlobalSettings.Instance.IsLineScanned == true ? GlobalSettings.Instance.GlobalLineName + " - Defect Summary" : (GlobalSettings.Instance.IsProcessScanned == true ? GlobalSettings.Instance.GlobalProcessName + " - Defect Summary" : GlobalSettings.Instance.GlobalGroupName + " - Defect Summary");
            StartDetail = new DelegateCommand(OnRepair).ObservesCanExecute(() => CanExecute);
            ItemTapped = new DelegateCommand<DefectSummaryModel>(ItemClickedAction).ObservesCanExecute(() => CanExecute);
            OnLoad();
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
                App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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
            }
            finally
            {
                CanExecute = true;
            }
        }

        private void OnTotalSummaryTapped()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    NavigationService.NavigateAsync("TotalDefectSummaryPage");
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
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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

        public void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    App.Database.DeleteDefects();
                    App.Database.Clear_CriticalPartData();
                    CanExecute = false;
                    NavigationService.NavigateAsync("DefectSummaryPage");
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
        private void OnLoad()
        {
            try
            {
                FilteredDefectSummaryList = new ObservableCollection<DefectSummaryModel>();
                var filtereddefectSummaryList = App.Database.GetFilteredDefectSummary();
                foreach (var defect in filtereddefectSummaryList)
                {
                    DefectSummaryModel defectSummaryModel = new DefectSummaryModel();
                    defectSummaryModel.Defect_Description = defect.DEFECT_DESCRIPTION;
                    defectSummaryModel.Body_No = defect.BODY_NO;
                    defectSummaryModel.VIN_NO = defect.VIN_NO;
                    defectSummaryModel.IsPriorityImageVisible = defect.PK_ID_CHK_ITEM_PRIORITY != 0 ? true : false;
                    if (defect.PK_ID_CHK_ITEM_PRIORITY != 0)
                    {
                        defectSummaryModel.Priority_Image = DependencyService.Get<IAccessFileService>().RetriveFile(App.Database.Get_DeefectPriority(Convert.ToDecimal(defect.PK_ID_CHK_ITEM_PRIORITY)));

                    }
                    defectSummaryModel.IsVehicleInQI = defect.IS_VEHICLE_IN_QI;
                    defectSummaryModel.PK_ID_VEHICLE = defect.PK_ID_VEHICLE;
                    defectSummaryModel.PK_ID_VEH_DEFECT_H = defect.PK_ID_VEH_DEFECT_H;
                    defectSummaryModel.PK_ID_SUBASSEMBLY = defect.PK_ID_SUBASSEMBLY;
                    defectSummaryModel.SUB_ASSEMBLY_PART_NUMBER = defect.SUB_ASSEMBLY_PART_NUMBER;
                    defectSummaryModel.DEFECT_RANK_NAME = defect.DEFECT_RANK_NAME;
                    FilteredDefectSummaryList.Add(defectSummaryModel);
                }
                if(FilteredDefectSummaryList != null && FilteredDefectSummaryList.Count > 0)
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
            catch(Exception ex)
            {
                App.WriteLog.Log("DefectSummary ViewModel OnLoad: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            
        }  
      
    }
}
