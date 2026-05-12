using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;

using System.Collections.ObjectModel;
using VDEM.Lib.Database;
using Xamarin.Forms;
using VDEM.Mobile.Models;
using Acr.UserDialogs;
using VDEM.Lib.Interface.ProcessDefectCount;
using VDEM.Lib.Interface.Notification;


namespace VDEM.Mobile.ViewModels
{
    public class ManagementViewModel : ViewModelBase

    {
        readonly IRequestProvider _requestProvider = new RequestProvider();
        private ObservableCollection<FunctionSelectionModel> _Details;
        private ObservableCollection<FunctionSelectionModel> Details
        {
            get { return _Details; }
            set { SetProperty(ref _Details, value); }
        }
        public bool IsBusy { get; set; }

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
        private string _Inspec;
        public string Number

        {
            get { return _Inspec; }
            set { SetProperty(ref _Inspec, value); }
        }
        private string _Defect;
        public string Number1

        {
            get { return _Defect; }
            set { SetProperty(ref _Defect, value); }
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
        private int _defectCount;
        public int DefectCount
        {
            get { return _defectCount; }
            set { SetProperty(ref _defectCount, value); }
        }
        private bool _canExecute;



        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }

        public ICommand CancelCommand { get; }

        public ICommand defectSummary { get; }

        public ICommand Henkatenmanagement { get; }

        public ManagementViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            Details = new ObservableCollection<FunctionSelectionModel>();
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            PageTitle = GlobalSettings.Instance.PageTitle;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
            defectSummary = new DelegateCommand(DefectSummary).ObservesCanExecute(() => CanExecute);
            Henkatenmanagement = new DelegateCommand(henkatenmanagement).ObservesCanExecute(() => CanExecute);
            GlobalSettings.Instance.IsHenkatenManagement = false;
            GlobalSettings.Instance.IsDefectSummary = false;
            App.Database.ClearAllDefects();
            GlobalSettings.Instance.GlobalVehicleVIN = string.Empty;
            GlobalSettings.Instance.GlobalSubAssyPart = string.Empty;


        }

        public async override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);


        }


        private async void DefectSummary()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.IsDefectSummary = true;
                    (Application.Current as App)?.StopHenkatenTimer();
                    await NavigationService.NavigateAsync("ShopDefectCountPage");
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
        private async void henkatenmanagement()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    GlobalSettings.Instance.IsHenkatenManagement = true;
                    (Application.Current as App)?.StartHenkatenTimer();
                    await NavigationService.NavigateAsync("HenkatenListPage");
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

        private void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    (Application.Current as App)?.StopHenkatenTimer();
                    NavigationService.NavigateAsync("ProcessScanPage");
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

    }
}