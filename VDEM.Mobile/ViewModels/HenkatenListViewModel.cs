using System;
using System.Collections.Generic;
using System.Text;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using VDEM.Mobile.Services;
using VDEM.Mobile.Models;
using Acr.UserDialogs;
using VDEM.Lib.Interface.HenkathenList;
using System.Runtime.InteropServices;
using System.Linq;
using System.Threading.Tasks;


namespace VDEM.Mobile.ViewModels
{
    public class HenkatenListViewModel : ViewModelBase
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
        private bool _isDefectErrorMsgVisible;
        public bool IsErrorMsgVisible
        {
            get { return _isDefectErrorMsgVisible; }
            set { SetProperty(ref _isDefectErrorMsgVisible, value); }
        }
        private bool _isHenkatenListVisible;
        public bool IsHenkatenListVisible
        {
            get { return _isHenkatenListVisible; }
            set { SetProperty(ref _isHenkatenListVisible, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private ObservableCollection<HenkatenListModel> _henkatenList;
        public ObservableCollection<HenkatenListModel> HenkatenList
        {
            get { return _henkatenList; }
            set { SetProperty(ref _henkatenList, value); }
        }
        public ICommand CancelCommand { get; }

        public ICommand VehicleInfoCommand { get; }
        public ICommand DeclareHenkatenCommand { get; }
        public ICommand ItemTapped { get; set; }


        public HenkatenListViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            try
            {
                _pageDialogService = pageDialogService;
                _vDEMServices = vDEMServices;
                UserID = GlobalSettings.Instance.GlobalUserID;
                ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
                CanExecute = true;
                HenkatenList = new ObservableCollection<HenkatenListModel>();
                ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
                CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
                VehicleInfoCommand = new DelegateCommand(OnVehicleInfo).ObservesCanExecute(() => CanExecute);
                DeclareHenkatenCommand = new DelegateCommand(OnDeclareHenaten).ObservesCanExecute(() => CanExecute);
                PageTitle = "Henkaten List" + " " + GlobalSettings.Instance.PageTitle;
                ItemTapped = new DelegateCommand<HenkatenListModel>(ItemClickedAction).ObservesCanExecute(() => CanExecute);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectSummaryViewModel: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }


        }
        private void OnDeclareHenaten()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    NavigationService.NavigateAsync("ProcessListPage");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("HenkatenViewModel OnDeclareHenaten: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }
        private async void ItemClickedAction(HenkatenListModel model)
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    NavigationParameters np = new NavigationParameters();
                    np.Add("Defect_Detail", model.PkID_Henkaten);
                    await NavigationService.NavigateAsync("HenkatenDetailsPage", np);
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
                    if(GlobalSettings.Instance.FunctionalAccess == "Henkaten Management" )
                    {
                        NavigationService.NavigateAsync("ProcessScanPage");
                    }
                    else if(GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                    {
                        NavigationService.NavigateAsync("ManagementPage");
                    }
                    else if(GlobalSettings.Instance.FunctionalAccess == "Quality Gate+Pending Inspection+Inline Repair+Henkaten" || GlobalSettings.Instance.FunctionalAccess == "Quality Inspection+Pending Inspection+Henkaten")
                    {
                        NavigationService.NavigateAsync("FunctionSelectionPage");
                    }
                    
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
                var getHenkathenListIP = new GetHenkathenListIP { userId = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };
                if (GlobalSettings.Instance.IsLineScanned)
                {
                    getHenkathenListIP.pkIdLine = Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID);

                }
                else if (GlobalSettings.Instance.IsGroupScanned)
                {
                    getHenkathenListIP.pkIdGroup = Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                else
                {
                    getHenkathenListIP.pkIdProcess = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                await LoadHenkatenListAsync(getHenkathenListIP);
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
        public async Task LoadHenkatenListAsync(GetHenkathenListIP getHenkathenListIP)
        {
            try
            {
                var response = await _vDEMServices.GetHenkathenList(getHenkathenListIP);

                if (response != null && response.HenkathenList != null && response.HenkathenList.Count >0)
                {
                    var mappedList = response.HenkathenList.Select(item => new HenkatenListModel
                    {
                        PkID_Henkaten = item.pkIdHenkathen,
                        Henkaten_Title = item.henkatenRegNo,
                        Henkaten_Description = item.henkatenDescription,
                        Henkaten_Process = item.processName
                    });

                    HenkatenList = new ObservableCollection<HenkatenListModel>(mappedList);
                }
                else
                {
                    HenkatenList = new ObservableCollection<HenkatenListModel>();
                }
                if (HenkatenList != null && HenkatenList.Count > 0)
                {
                    IsHenkatenListVisible = true;
                    IsErrorMsgVisible = false;
                }
                else
                {
                    IsHenkatenListVisible = false;
                    IsErrorMsgVisible = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading HenkatenList: {ex.Message}");
            }
        }
    }
}
