using Acr.UserDialogs;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Prism.Commands;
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
using VDEM.Lib.Interface.HenkatenManagement;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;
using VDEM.Mobile.Views;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;
using static VDEM.Lib.Interface.HenkatenManagement.AddHenkatenIP;


namespace VDEM.Mobile.ViewModels
{
    public class HenkatenStartVehicleConfirmationVM : ViewModelBase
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
        private string _shiftStartVIN;
        public string ShiftStartVIN
        {
            get { return _shiftStartVIN; }
            set { _shiftStartVIN = value; }
        }
        private string _scannedVIN;
        public string ScannedVIN
        {
            get { return _scannedVIN; }
            set { _scannedVIN = value; }
        }

        public ICommand CancelCommand { get; }

        public ICommand StartVehicleClicked { get; }

        public ICommand ScannedVINClicked { get; }
        public HenkatenStartVehicleConfirmationVM(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            Details = new ObservableCollection<FunctionSelectionModel>();
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            PageTitle = GlobalSettings.Instance.PageTitle;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            CancelCommand = new DelegateCommand(async () => OnCancel()).ObservesCanExecute(() => CanExecute);
            ScannedVINClicked = new DelegateCommand(() => OnScannedVINClicked()).ObservesCanExecute(() => CanExecute);
            StartVehicleClicked = new DelegateCommand(() => OnStartVehicleClicked()).ObservesCanExecute(() => CanExecute);
            ScannedVIN = GlobalSettings.Instance.IsSubAssyLine ? "Scanned Sub Assy \n" + GlobalSettings.Instance.GlobalSubAssyPart : "Scanned VIN\n"+ GlobalSettings.Instance.GlobalVehicleVIN;
            ShiftStartVIN = GlobalSettings.Instance.ShiftStartVehicle;

        }
        public async override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            await OnLoad();
        }

        async Task OnLoad()
        {
            try
            {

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
                    App.Database.ClearHenkatenDetails();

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
        private async void OnScannedVINClicked()
        {
            try
            {
                if (CanExecute)
                {
                    var addhenkaten = FormHenkatenInsertDetails();
                    addhenkaten.VIN = GlobalSettings.Instance.GlobalVehicleVIN;
                    addhenkaten.SUB_ASSY_PARTNUMBER = GlobalSettings.Instance.GlobalSubAssyPart ;
                    var res = await _vDEMServices.InsertHenkatenDetails(addhenkaten);
                    UserDialogs.Instance.HideLoading();
                    if (res != null)
                    {
                        if (res.returnValue >= 0)
                        {
                            string VIN = !string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalVehicleVIN) ? GlobalSettings.Instance.GlobalVehicleVIN : GlobalSettings.Instance.GlobalSubAssyPart;
                            await PopupNavigation.Instance.PushAsync(new HenkatenRandomVehicleConfirmationPopup(GlobalSettings.Instance.IsSubAssyLine, VIN, NavigationService));


                        }
                        else
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, res.returnMessage, StringResource.OkText);
                        }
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
        private async void OnStartVehicleClicked()
        {
            try
            {
                var popup = new VehicleMovedAlertPopup();
                await PopupNavigation.Instance.PushAsync(popup);

                bool proceed = await popup.WaitAsync();
                if (!proceed)
                {
                    //await NavigationService.GoBackAsync();   
                    return;
                }

                if (CanExecute)
                {
                    var addhenkaten= FormHenkatenInsertDetails();
                    addhenkaten.VIN = GlobalSettings.Instance.ShiftStartVehicle;
                    addhenkaten.SUB_ASSY_PARTNUMBER = GlobalSettings.Instance.ShiftStartSubAssy;
                    addhenkaten.IsShiftStartVehicle = true;
                    var res = await _vDEMServices.InsertHenkatenDetails(addhenkaten);
                    UserDialogs.Instance.HideLoading();
                    if (res != null)
                    {
                        
                        if (res.returnValue >= 0)
                        {
                            string VIN = !string.IsNullOrWhiteSpace(GlobalSettings.Instance.ShiftStartVehicle) ? GlobalSettings.Instance.ShiftStartVehicle : GlobalSettings.Instance.ShiftStartSubAssy;
                            await PopupNavigation.Instance.PushAsync(new HenkatenRandomVehicleConfirmationPopup(GlobalSettings.Instance.IsSubAssyLine, VIN, NavigationService));
                           

                        }
                        else
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, res.returnMessage, StringResource.OkText);
                        }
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
        public AddHenkatenIP FormHenkatenInsertDetails()
        {
            AddHenkatenIP addHenkatenIP = new AddHenkatenIP();
            UserDialogs.Instance.ShowLoading("Inserting Henkaten details..");
            var henkatenDetails = App.Database.GetAddHenkatenDetails();
            addHenkatenIP.PK_ID_PROCESS = henkatenDetails.PK_ID_PROCESS;
            addHenkatenIP.HENKATEN_NAME = henkatenDetails.HENKATEN_NAME;
            addHenkatenIP.PK_ID_CATEGORY = henkatenDetails.PK_ID_CATEGORY;
            addHenkatenIP.PK_ID_CONDITION = henkatenDetails.PK_ID_CONDITION;
            addHenkatenIP.HENKATEN_ACTION = henkatenDetails.HENKATEN_ACTION;
            addHenkatenIP.HENKATEN_DESCRIPTION = henkatenDetails.HENKATEN_DESCRIPTION;
            addHenkatenIP.HENKATEN_IMAGE_IN_BYTE = GlobalSettings.Instance.CapturedByteStream;
            addHenkatenIP.SELECTED_CRITERIA = henkatenDetails.SELECTED_CRITERIA;
            addHenkatenIP.SELECTED_TYPES = henkatenDetails.SELECTED_TYPES;
            addHenkatenIP.IsPredefinedHenkaten = henkatenDetails.IsPredefinedHenkaten == 1 ? true : false;
            addHenkatenIP.PK_ID_PROCESS = henkatenDetails.PK_ID_PROCESS;
            addHenkatenIP.source = "Mobile";
            addHenkatenIP.UserId = GlobalSettings.Instance.GlobalUserID;
            addHenkatenIP.SOURCE = 1;
            var henkatensuffixdetails = App.Database.GetHenkatenSuffixDetails();
            addHenkatenIP.PK_ID_SUFFIX = henkatensuffixdetails;
            var henkatencolordetails = App.Database.GetHenkatenColorDetails();
            addHenkatenIP.PK_ID_COLOR = henkatencolordetails;
            addHenkatenIP.PK_ID_MANUAL = App.Database.GetHenkatenManualIds();

            addHenkatenIP.ManualColorList = App.Database.GetHenkatenManualColorMapping()
                .Select(x => new ManualColorData { manual = x.manual, color = x.color })
                .ToList();
            return addHenkatenIP;
        }


    }
}
