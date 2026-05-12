using Acr.UserDialogs;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Interface.DefectDetailsInlineRepair;
using VDEM.Lib.Interface.HenkatenDetails;
using VDEM.Mobile.Database;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class HenkatenActionDetailsVM : ViewModelBase
    {
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }  
        private string _processName;
        public string ProcessName
        {
            get { return _processName; }
            set { SetProperty(ref _processName, value); }
        }
        private string _henkatenName;
        public string HenkatenName
        {
            get { return _henkatenName; }
            set { SetProperty(ref _henkatenName, value); }
        }
        private string _henkaten_RegNo;
        public string Henkaten_RegNo
        {
            get { return _henkaten_RegNo; }
            set { SetProperty(ref _henkaten_RegNo, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
       
        private bool _isVehicleInOtherShop;

        public bool IsVehicleInOtherShop

        {

            get { return _isVehicleInOtherShop; }

            set { SetProperty(ref _isVehicleInOtherShop, value); }

        }
        private string _vinText;

        public string VINTEXT

        {

            get { return _vinText; }

            set { SetProperty(ref _vinText, value); }

        }
      
        private double _PK_ID_HENKATEN;

        public double PK_ID_HENKATEN

        {

            get { return _PK_ID_HENKATEN; }

            set { _PK_ID_HENKATEN = value; }

        }
        private bool _isHenkatenErrorMsgVisible;
        public bool IsHenkatenErrorMsgVisible
        {
            get { return _isHenkatenErrorMsgVisible; }
            set { SetProperty(ref _isHenkatenErrorMsgVisible, value); }
        }
        private bool _isActionDescriptionVisible;
        public bool IsActionDescriptionVisible
        {
            get { return _isActionDescriptionVisible; }
            set { SetProperty(ref _isActionDescriptionVisible, value); }
        }
        private ObservableCollection<HenkatenActionModel> _henkatenActionList;
        public ObservableCollection<HenkatenActionModel> HenkatenActionList
        {
            get { return _henkatenActionList; }
            set { SetProperty(ref _henkatenActionList, value); }
        }

        public ICommand CancelCommand { get; }

        public HenkatenActionDetailsVM(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            CanExecute = true;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            IsVehicleInOtherShop = false;
            VINTEXT = "VIN ";
            CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
            HenkatenActionList = new ObservableCollection<HenkatenActionModel>();
            IsHenkatenErrorMsgVisible = false;
            IsActionDescriptionVisible = false;
        }
        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            if (parameters.ContainsKey("PK_ID_HENKATEN"))
            {
                PK_ID_HENKATEN = parameters.GetValue<double>("PK_ID_HENKATEN");
                ProcessName = parameters.GetValue<string>("Process_Name"); 
                HenkatenName = parameters.GetValue<string>("Henkaten_Name");
                Henkaten_RegNo = parameters.GetValue<string>("Henkaten_RegNo");
                OnLoad();
            }
        }

        async void OnLoad()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading...");

                // Prepare the input parameter with the required PK_ID_HENKATEN
                var defectDetails = new GetHenkatenActionDetailsIP
                {
                    PK_ID_HENKATEN = PK_ID_HENKATEN
                };

                // Call the service to get Henkaten action details
                var response = await _vDEMServices.GetHenkatenActionDetail(defectDetails);

                // Check for successful response
                HenkatenActionList.Clear();
                if (response != null )
                {


                    // Loop through all records in the response
                    foreach (var henkatenDetail in response.HenkatenDetails)
                    {

                        // Add each record to the collection (e.g., list or ObservableCollection)
                        HenkatenActionList.Add(new HenkatenActionModel
                        {
                           
                            ActionDescription = henkatenDetail.ActionDescription,
                            CreatedBy = henkatenDetail.CreatedBy,
                            CreatedDate = henkatenDetail.CreatedDate,
                            ShiftName = henkatenDetail.ShiftName,
                    });
                    }
                    if(HenkatenActionList != null && HenkatenActionList.Count > 0)
                    {
                        IsHenkatenErrorMsgVisible = false;
                        IsActionDescriptionVisible = true;
                    }
                    else
                    {
                        IsHenkatenErrorMsgVisible = true;
                        IsActionDescriptionVisible = false;
                    }
                                      
                }

            
                else
                {
                    await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                }
            }
            catch (Exception ex)
            {
                IsHenkatenErrorMsgVisible = true;
                IsActionDescriptionVisible = false;
                // Log the exception details for debugging
                App.WriteLog.Log($"Henkaten Action Details: {ex.Message}", ex.Source,
                    $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");
            }
            finally
            {
                // Hide loading spinner
                UserDialogs.Instance.HideLoading();
            }
        }

        public void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    NavigationService.NavigateAsync("HenkatenDetailsPage");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnCancel: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }
    }
}
