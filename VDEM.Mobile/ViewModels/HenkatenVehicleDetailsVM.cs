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
    public class HenkatenVehicleDetailsVM: ViewModelBase
    {
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }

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

        private ObservableCollection<HenkatenVehicleModel> _henkatenVehicleList;
        public ObservableCollection<HenkatenVehicleModel> HenkatenVehicleList
        {
            get { return _henkatenVehicleList; }
            set { SetProperty(ref _henkatenVehicleList, value); }
        }
        private bool _isHenkatenVehicleDetailsVisible;

        public bool IsHenkatenVehicleDetailsVisible

        {

            get { return _isHenkatenVehicleDetailsVisible; }

            set { SetProperty(ref _isHenkatenVehicleDetailsVisible, value); }
        }
        private bool _isHenkatenErrorMsgVisible;

        public bool IsHenkatenErrorMsgVisible
        {
            get { return _isHenkatenErrorMsgVisible; }
            set { SetProperty(ref _isHenkatenErrorMsgVisible, value); }
        }

        private bool _IS_SUBLINE;
        public bool IS_SUBLINE
        {
            get { return _IS_SUBLINE; }
            set { SetProperty(ref _IS_SUBLINE, value); }
        }
        private string _pageTitle;
        public string PageTitle
        {
            get { return _pageTitle; }
            set { SetProperty(ref _pageTitle, value); }
        }
        private string _henkatenName;
        public string HenkatenName
        {
            get { return _henkatenName; }
            set { SetProperty(ref _henkatenName, value); }
        }
        private string _regNo;
        public string RegNo
        {
            get { return _regNo; }
            set { SetProperty(ref _regNo, value); }
        }



        public ICommand StartRepairCommand { get; }

      
        public ICommand CancelCommand { get; }

        public HenkatenVehicleDetailsVM(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            CanExecute = true;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            IsVehicleInOtherShop = false;
            VINTEXT = "VIN ";
            CancelCommand = new DelegateCommand(() => OnClose()).ObservesCanExecute(() => CanExecute);
            HenkatenVehicleList=new ObservableCollection<HenkatenVehicleModel>();
           


        }


        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            if (parameters.ContainsKey("PK_ID_HENKATEN"))
            {
                PK_ID_HENKATEN = parameters.GetValue<double>("PK_ID_HENKATEN");
                HenkatenName = parameters.GetValue<string>("Henkaten_Name");
                RegNo = (string)parameters["RegNo"];
                PageTitle = HenkatenName + "- Affected Vehicles";
                OnLoad();
            }
        }
        async void OnLoad()
        {
            try
            {
                
                UserDialogs.Instance.ShowLoading("Loading...");

                var defectDetails = new GetHenkatenVehicleDetailsIP { PK_ID_HENKATEN = PK_ID_HENKATEN };

                var response = await _vDEMServices.GetHenkatenVehicleDetail(defectDetails);

                if (response != null)
                {
                   
                    HenkatenVehicleList = new ObservableCollection<HenkatenVehicleModel>();

                    int totalCount = response.VehicleDetails.Count;
                    int serialNo = totalCount;

                    foreach (var vehicleDetail in response.VehicleDetails)
                    {
                        HenkatenVehicleList.Add(new HenkatenVehicleModel
                        {
                            SerialNo = serialNo--, 
                            VIN = vehicleDetail.VIN,
                            Body_Assy_No = $"{vehicleDetail.BodyNo} /{vehicleDetail.AssemblySeqNo}",
                            Suffix_Color = $"{vehicleDetail.SuffixCd} /{vehicleDetail.ColorCd}",
                            CreatedDate = vehicleDetail.CreatedDate,
                            Model_Brand = $"{vehicleDetail.Model} /{vehicleDetail.Brand}",
                        });
                    }

                    if (HenkatenVehicleList != null && HenkatenVehicleList.Count > 0)
                    {
                        IsHenkatenVehicleDetailsVisible = true;
                        IsHenkatenErrorMsgVisible = false;
                    }
                    else
                    {
                        IsHenkatenVehicleDetailsVisible = false;
                        IsHenkatenErrorMsgVisible = true;
                    }

                    IS_SUBLINE = GlobalSettings.Instance.IsSubAssyLine;
                }

                else
                {
                    await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log($"Henkaten Vehicle Details: {ex.Message}", ex.Source,
                    $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }

        public void OnClose()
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
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }
    }
}
