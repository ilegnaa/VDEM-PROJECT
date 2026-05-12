using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Mobile.Models;
using VDEM.Mobile.Views;
using Xamarin.Forms;
using ZXing;
using Acr.UserDialogs;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Lib.Interface.VehicleTransaction;
using VDEM.Mobile.Services;
using System.Collections.ObjectModel;
using VDEM.Mobile.Models;
using VDEM.Mobile.Database;
using System.Linq;

namespace VDEM.Mobile.ViewModels
{
    public class VehicleScanViewModel : ViewModelBase
    {
        #region Properties
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMservices { get; set; }

        private string _shiftName;
        public string ShiftName
        {
            get { return _shiftName; }
            set { _shiftName = value; }
        }

        private string _VIN;
        public string VIN
        {
            get { return _VIN; }
            set { _VIN = value; }
        }
        private double _PK_ID_HENKATEN;

        public double PK_ID_HENKATEN

        {

            get { return _PK_ID_HENKATEN; }

            set { _PK_ID_HENKATEN = value; }

        }

        private int _PK_ID_PROCESS;

        public int PK_ID_PROCESS
        {
            get { return _PK_ID_PROCESS; }
            set { _PK_ID_PROCESS = value; }
        }

        private string _actionDescription;
        public string ActionDescription
        {
            get { return _actionDescription; }
            set { _actionDescription = value; }
        }
        private int _is_Closed;

        public int Is_Closed
        {
            get { return _is_Closed; }
            set { _is_Closed = value; }
        }
        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        
        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }

        private string _colorCode;
        public string ColorCode
        {
            get { return _colorCode; }
            set { SetProperty(ref _colorCode, value); }
        }

        private string _vehicleID;
        public string VehicleID
        {
            get { return _vehicleID; }
            set { SetProperty(ref _vehicleID, value); }
        }

        private string _vehicleBodyNo;
        public string VehicleBodyNo
        {
            get { return _vehicleBodyNo; }
            set { SetProperty(ref _vehicleBodyNo, value); }
        }

        private string _vehicleAssemblyNo;
        public string VehicleAssemblyNo
        {
            get { return _vehicleAssemblyNo; }
            set { SetProperty(ref _vehicleAssemblyNo, value); }
        }

        private string _vehicleKatashiki;
        public string VehicleKatashiki
        {
            get { return _vehicleKatashiki; }
            set { SetProperty(ref _vehicleKatashiki, value); }
        }

        private string _vehicleVIN;
        public string VehicleVIN
        {
            get { return _vehicleVIN; }
            set { SetProperty(ref _vehicleVIN, value); }
        }

        private string _vehicleEngine;
        public string VehicleEngine
        {
            get { return _vehicleEngine; }
            set { SetProperty(ref _vehicleEngine, value); }
        }

        private string _suffixCode;
        public string SuffixCode
        {
            get { return _suffixCode; }
            set { SetProperty(ref _suffixCode, value); }
        }
        private string barcode = string.Empty;
        public string Barcode
        {
            get { return barcode; }
            set { barcode = value; }
        }
        private string title = string.Empty;
        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        private bool _isAnalyze = true;
        public bool IsAnalyze
        {
            get { return _isAnalyze; }
            set
            {
                if (!Equals(_isAnalyze, value))
                {
                    _isAnalyze = value;
                }
            }
        }
        

        private ObservableCollection<InspectionMissedVehiclesModel> _vehiclePendingList;
        public ObservableCollection<InspectionMissedVehiclesModel> VehiclePendingList
        {
            get => _vehiclePendingList;
            set => SetProperty(ref _vehiclePendingList, value);
        }


        private bool _isScan = true;
        public bool IsScan
        {
            get { return _isScan; }
            set
            {
                if (!Equals(_isScan, value))
                {
                    _isScan = value;
                }
            }
        }
        private bool _isFromAddDefect;
        public bool IsFromAddDefect
        {
            get { return _isFromAddDefect; }
            set { SetProperty(ref _isFromAddDefect, value); }
        }
        public Result Result { get; set; }

        public DateTime _date = DateTime.Now;
        public DateTime Date
        {
            get { return _date; }
        }
        private bool _isInspectionMissListVisible;
        public bool IsInspectionMissListVisible
        {
            get { return _isInspectionMissListVisible; }
            set { SetProperty(ref _isInspectionMissListVisible, value); }
        }
        private bool _isVehicleImageVisible;
        public bool IsVehicleImageVisible
        {
            get { return _isVehicleImageVisible; }
            set { SetProperty(ref _isVehicleImageVisible, value); }
        }
        private string _placeHolderText;
        public string PlaceHolderText
        {
            get { return _placeHolderText; }
            set { _placeHolderText = value; }
        }
        #endregion


        #region Commands
        public ICommand CancelCommand { get; }
        


    #endregion
    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="navigationService"></param>
    public VehicleScanViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            GlobalSettings.Instance.IsVehicleScanned = false;
            _pageDialogService = pageDialogService;
            _vDEMservices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            VehiclePendingList = new ObservableCollection<InspectionMissedVehiclesModel>();
            CancelCommand = new Command(OnCancel);
            GlobalSettings.Instance.CurrentAreaItem = 0;
            PlaceHolderText = GlobalSettings.Instance.IsSubAssyLine == true ? "Scan Sub Assembly QR" : "Scan Vehicle QR";
            Title = GlobalSettings.Instance.IsSubAssyLine == true ? "SCAN SUB-ASSY PART" : "SCAN VEHICLE";
            if(GlobalSettings.Instance.FunctionalAccess == "Quality Gate" && !GlobalSettings.Instance.IsSingleDefectAddition && VehiclePendingList != null && VehiclePendingList.Count > 0)
            {
                IsInspectionMissListVisible = true;
                IsVehicleImageVisible = false;

            }
            else
            {
                IsInspectionMissListVisible = false;
                IsVehicleImageVisible = true;
            }
           
        }
        #region Methods
        /// <summary>
        /// Navigate to Vehicle summary page on click of cancel
        /// </summary>
        async void OnCancel()
        {
            try
            {
               
                GlobalSettings.Instance.IsSingleDefectAddition = false;
                GlobalSettings.Instance.IsDeclaration = false;
                GlobalSettings.Instance.isVehicleInfo = false;
                GlobalSettings.Instance.VehicleScanValidation = 0;
                if (GlobalSettings.Instance.IsVehicleInspection)
                {
                    await NavigationService.NavigateAsync("VehicleInspectionSummaryPage");
                }
                else if(GlobalSettings.Instance.FunctionalAccess == "Quality Gate")
                {
                    await NavigationService.NavigateAsync("VehicleInspectionSummaryPage");
                }
                else
                {
                    await NavigationService.GoBackAsync();
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        /// <summary>
        /// OnNavigatedTo[]
        /// </summary>
        /// <param name="parameters"></param>

        async Task GetInspectionMissVehicles()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");
                VehiclePendingList = new ObservableCollection<InspectionMissedVehiclesModel>();
                var inspMissVehicleDetailsIP = new GetInspMissVehicleDetailsIP { userId = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile", IsSubAssy = GlobalSettings.Instance.IsSubAssyLine };
                var response = await _vDEMservices.GetInspMissVehicleDetails(inspMissVehicleDetailsIP);
                if (response != null)
                {
                    if (response.returnValue >= 0)
                    {
                        if (response.pendingVehicleDetails != null && response.pendingVehicleDetails.Count > 0)
                        {
                            int serialNumber = 1;
                            List<TB_R_INSP_MISS_VEHICLES> tB_R_INSP_MISS_VEHICLEs = new List<TB_R_INSP_MISS_VEHICLES>();
                            if (App.Database.Get_INSP_MISS_VEHICLES().Count > 0)
                            {

                                tB_R_INSP_MISS_VEHICLEs = App.Database.Get_INSP_MISS_VEHICLES();

                            }
                            foreach (var item in response.pendingVehicleDetails)
                            {
                                if (tB_R_INSP_MISS_VEHICLEs != null && tB_R_INSP_MISS_VEHICLEs.Count > 0 && tB_R_INSP_MISS_VEHICLEs.Any(x => x.VIN_NO == item.VIN_NO))
                                {
                                    continue;
                                }
                                InspectionMissedVehiclesModel inspectionMissedVehiclesModel = new InspectionMissedVehiclesModel();
                                inspectionMissedVehiclesModel.AssyNO = !string.IsNullOrWhiteSpace(item.ASSY_NO) ? item.ASSY_NO : "-";
                                inspectionMissedVehiclesModel.BodyNO = item.BODY_NO;
                                inspectionMissedVehiclesModel.VINNO = item.VIN_NO;
                                inspectionMissedVehiclesModel.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                                inspectionMissedVehiclesModel.IsSubAssy = GlobalSettings.Instance.IsSubAssyLine;
                                inspectionMissedVehiclesModel.SerialNumber = Convert.ToString(serialNumber);
                                VehiclePendingList.Add(inspectionMissedVehiclesModel);
                                serialNumber++;
                            }
                            if(VehiclePendingList != null && VehiclePendingList.Count > 0)
                            {
                                IsInspectionMissListVisible = true;
                                IsVehicleImageVisible = false;
                            }
                            else
                            {
                                IsInspectionMissListVisible = false;
                                IsVehicleImageVisible = true;
                            }
                            
                        }
                        else
                        {
                            VehiclePendingList = new ObservableCollection<InspectionMissedVehiclesModel>();
                            IsInspectionMissListVisible = false;
                            IsVehicleImageVisible = true;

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
        public override async void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            try
            {
                if (parameters.ContainsKey("Pending_Detail"))
                {

                    var defect = parameters["Pending_Detail"] as PendingSummaryModel;
                    VIN = defect.VIN_NO;


                }
                else if((GlobalSettings.Instance.FunctionalAccess == "Quality Gate" ||( GlobalSettings.Instance.FunctionalAccess == "Quality Gate+Pending Inspection+Inline Repair+Henkaten" && GlobalSettings.Instance.IsVehicleInspection)) && !GlobalSettings.Instance.IsSingleDefectAddition)
                {

                    await GetInspectionMissVehicles();
                }
                else if(parameters.ContainsKey("UPDATEACTIONS"))
                {
                    PK_ID_HENKATEN = parameters.GetValue<double>("PK_ID_HENKATEN");
                    PK_ID_PROCESS = parameters.GetValue<int>("PK_ID_PROCESS");
                    ActionDescription = parameters.GetValue<string>("ACTIONDESCRIPTION");
                    Is_Closed = parameters.GetValue<int>("ISCLOSED");
                }
                if (parameters.ContainsKey("PK_ID_HENKATEN"))
                {
                    PK_ID_HENKATEN= parameters.GetValue<double>("PK_ID_HENKATEN");
                    PK_ID_PROCESS = parameters.GetValue<int>("PK_ID_PROCESS");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("VehicleScanViewMode OnNavigatedTO: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        #endregion
    }
}
