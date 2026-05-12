using Acr.UserDialogs;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Interface.VehicleTransaction;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using Xamarin.Forms;
using ZXing.QrCode.Internal;
using static Android.Media.Audiofx.DynamicsProcessing;

namespace VDEM.Mobile.ViewModels
{
    public class ReInspectionViewModel :ViewModelBase
    {
        #region Properties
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
        private string _vehicleNumber;
        public string VehicleNumber
        {
            get { return _vehicleNumber; }
            set { SetProperty(ref _vehicleNumber, value); }
        }
        private int _entryCount;
        public int EntryCount
        {
            get { return _entryCount; }
            set { SetProperty(ref _entryCount, value); }
        }
        private DateTime _date;
        public DateTime Date
        {
            get { return _date; }
            set { SetProperty(ref _date, value); }
        }
        private string _processName;
        public string ProcessName
        {
            get { return _processName; }
            set { SetProperty(ref _processName, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        public IVDEMServices _iVDEMServices { get; set; }
        public IPageDialogService _pageDialogService { get; set; }
        #endregion
        #region Commands
        public ICommand NoInspecCommand { get; set; }
        public ICommand ContinueInspecCommand { get; set; }
        #endregion
        /// <summary>
        /// Initializes a new instance of the <see cref="ReInspectionViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="iVDEMServices">The i vdem services.</param>
        /// <param name="pageDialogService">The page dialog service.</param>
        public ReInspectionViewModel(INavigationService navigationService, IVDEMServices iVDEMServices, IPageDialogService pageDialogService) : base(navigationService)
        {
            _iVDEMServices = iVDEMServices;
            _pageDialogService = pageDialogService;
            Date = DateTime.Now;
            UserID = GlobalSettings.Instance.GlobalUserID;
            CanExecute = true;
            ProcessName = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;

            if (string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalManualCode) || GlobalSettings.Instance.GlobalManualCode.Trim() == "#")
            {
                VehicleNumber = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + " - ";
            }
            else
            {
                VehicleNumber = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + GlobalSettings.Instance.GlobalManualCode + " - ";
            }
            EntryCount = GlobalSettings.Instance.GlobalVehicleEntry;
            NoInspecCommand = new DelegateCommand(async() => await ContinueInspecAction("NoInspec")).ObservesCanExecute(() => CanExecute);
            ContinueInspecCommand = new DelegateCommand(async() => await ContinueInspecAction("ContinueInspec")).ObservesCanExecute(() => CanExecute);
        }
        #region Methods
        ///// <summary>
        ///// To navigate back to summary page
        ///// </summary>
        //public async void NoInspecAction()
        //{
        //    try
        //    {
        //        if(CanExecute)
        //        {
        //            CanExecute = false;
        //            await NavigationService.GoBackAsync();

        //        }
        //    }
        //    catch(Exception ex)
        //    {
        //        App.WriteLog.Log("ReInspection Page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
        //    }
        //    finally
        //    {
        //        CanExecute = true;
        //    }
        //}
        /// <summary>
        /// Continues Inspection.
        /// </summary>
        public async Task ContinueInspecAction(string ButtonName)
        {
            if (!CanExecute) return;
            try
            {
                if(CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading("Loading..");
                    var modelCode = App.Database.GetModelCode(GlobalSettings.Instance.GlobalKatashikiCode, GlobalSettings.Instance.GlobalVehicleSuffix);
                    var vehicleDetails = new PostVehicleTransactionDetailsIP
                    {
                        source = "Mobile",
                        userId = GlobalSettings.Instance.GlobalUserID,
                        processCode = GlobalSettings.Instance.GlobalProcessCode,
                        vin = GlobalSettings.Instance.GlobalVehicleVIN,
                        isReEntryConfirmed = true,
                        deviceId = GlobalSettings.Instance.Device_ID,
                        lineCode = GlobalSettings.Instance.GlobalLineCode,
                        vehicleInfoCode = GlobalSettings.Instance.CurrentVehicleQRCode,
                        plant_code = GlobalSettings.Instance.GlobalPlantCode,
                        user_division_id = GlobalSettings.Instance.UserDivId,
                        user_shop_cd = App.Database.GetShopCode(GlobalSettings.Instance.UserShopId),
                        shiftId = Convert.ToInt32(GlobalSettings.Instance.GlobalShiftID),
                        process_Id= Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID),
                        line_Id= Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID) ,
                        group_Id= Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID),
                        PK_ID_MODEL = modelCode,
                        SyncDataExpiryDays = GlobalSettings.Instance.SyncDataExpiryDays

                    };
                    var response = await _iVDEMServices.PostVehicleTransactionDetails(vehicleDetails);
                    if (response != null)
                    {
                        if (response.returnValue >= 0)
                        {
                            GlobalSettings.Instance.ScanHistoryId = response.scanHistoryId;
                            if (ButtonName == "NoInspec")
                                await NavigationService.GoBackAsync();
                            else if(ButtonName == "ContinueInspec")
                            {
                                if (response.APPLICABLE_ID <= 0 && !vehicleDetails.isSingleDefect && response.returnValue >= 0 && !vehicleDetails.is_Inline_Repair && !vehicleDetails.is_Pending_Inspection)
                                {
                                   


                                    GlobalSettings.Instance.ScannedVIN = GlobalSettings.Instance.IsSubAssyLine ? response.subAssyDetails.SUB_ASSEMBLY_PART_NUMBER : response.vehicleDetails.VIN;
                                    if (!GlobalSettings.Instance.IsSubAssyLine)
                                    {
                                        App.Database.Save_CriticalPartData("", response.vehicleDetails.ENG_NO, response.vehicleDetails.VIN, response.vehicleDetails.KEY_NO, response.vehicleDetails.ENG_PREFIX, response.vehicleDetails.CNG_TANK_NUMBER,    response.vehicleDetails.FUEL_TYPE, response.vehicleDetails?.VINMS, response.vehicleDetails?.BODY_NO, response.APPLICABLE_ID);
                                    }
                                    else
                                    {
                                        App.Database.Save_CriticalPartData(response.subAssyDetails.SUB_ASSEMBLY_PART_NUMBER, "", "", "", "", "", "", "", "", response.APPLICABLE_ID);
                                    }
                                    GlobalSettings.Instance.GlobalVehicleEntry = response.vehicleEntryCount == 0 ? 1 : response.vehicleEntryCount;
                                    GlobalSettings.Instance.ScanHistoryId = response.scanHistoryId;
                                    NavigationParameters np = new NavigationParameters();
                                    np.Add("NoSchedule", "NoSchedule");
                                    await NavigationService.NavigateAsync("CheckListPage", np);
                                    return;
                                }
                                if (response.isMarriageProcess && !response.isMarriageProcessCompleted && App.Database.GetMarriageItems().Count > 0)
                                {
                                    NavigationParameters np = new NavigationParameters();
                                    np.Add("isMarriageProcessCompleted", response.isMarriageProcessCompleted);
                                    await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);
                                }
                                else if (response.isMarriageProcess && response.isMarriageProcessCompleted && response.subAssyPartId != null && response.subAssyPartId.Count > 0)
                                {
                                    NavigationParameters np = new NavigationParameters();
                                    np.Add("subAssyPartID", response.subAssyPartId);
                                    np.Add("isMarriageProcessCompleted", response.isMarriageProcessCompleted);
                                    await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);

                                }
                                else
                                {
                                    await NavigationService.NavigateAsync("../CheckListPage");

                                }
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
               
            }
            catch(Exception ex)
            {
                App.WriteLog.Log("ReInspection Page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }
        #endregion
    }
}
