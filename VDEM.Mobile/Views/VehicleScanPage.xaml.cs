using Acr.UserDialogs;
using Prism.Mvvm;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenManagement;
using VDEM.Lib.Interface.HenkatenUpdateDetails;
using VDEM.Lib.Interface.TransactionWeb;
using VDEM.Lib.Interface.VehicleTransaction;
using VDEM.Mobile.Database;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.ViewModels;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;
using static VDEM.Lib.Interface.HenkatenManagement.AddHenkatenIP;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class VehicleScanPage : ContentPage
    {
        #region Properties
        public IVDEMServices _vDEMservices { get; set; }
        public INavigationService NavigationService { get; private set; }
        private IPageDialogService _pageDialogService { get; set; }

        private readonly INavigationService navigationService;

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { _processCode = value; }
        }
       
        private string _colorCode;
        public string ColorCode
        {
            get { return _colorCode; }
            set { _colorCode = value; }
        }



        private string _vehicleID;
        public string VehicleID
        {
            get { return _vehicleID; }
            set { _vehicleID = value; }
        }



        private string _vehicleBodyNo;
        public string VehicleBodyNo
        {
            get { return _vehicleBodyNo; }
            set { _vehicleBodyNo = value; }
        }



        private string _vehicleAssemblyNo;
        public string VehicleAssemblyNo
        {
            get { return _vehicleAssemblyNo; }
            set { _vehicleAssemblyNo = value; }
        }


       

        private string _vehicleKatashiki;
        public string VehicleKatashiki
        {
            get { return _vehicleKatashiki; }
            set { _vehicleKatashiki = value; }
        }
        private string _marriageCondition;
        public string SubAssyCondition
        {
            get { return _marriageCondition; }
            set { _marriageCondition = value; }
        }



        private string _vehicleVIN;
        public string VehicleVIN
        {
            get { return _vehicleVIN; }
            set { _vehicleVIN = value; }
        }
        private string _subAssyPart;
        public string SubAssyPartNo
        {
            get { return _subAssyPart; }
            set { _subAssyPart = value; }
        } 
        private string _katashikiCode;
        public string KatashikiCode
        {
            get { return _katashikiCode; }
            set { _katashikiCode = value; }
        }




        private string _vehicleEngine;
        public string VehicleEngine
        {
            get { return _vehicleEngine; }
            set { _vehicleEngine = value; }
        }



        private string _suffixCode;
        public string SuffixCode
        {
            get { return _suffixCode; }
            set { _suffixCode = value; }
        }
        private string _manualCode;
        public string ManualCode
        {
            get { return _manualCode; }
            set { _manualCode = value; }
        }
        private string barcode = string.Empty;
        public string Barcode
        {
            get { return barcode; }
            set { barcode = value; }
        }
        private bool _IsScanning;
        public bool IsScanning
        {
            get { return _IsScanning; }
            set { _IsScanning = value; }
        }
        private string _katashiki;
        public string Katashiki
        {
            get { return _katashiki; }
            set { _katashiki = value; }
        }
        private decimal _PK_ID_SUB_ASSY_PART_MASTER;
        public decimal PK_ID_SUB_ASSY_PART_MASTER
        {
            get { return _PK_ID_SUB_ASSY_PART_MASTER; }
            set { _PK_ID_SUB_ASSY_PART_MASTER = value; }
        }
        #endregion
        public VehicleScanPage() { }
        public VehicleScanViewModel vehicleScanViewModel;
       
           


            /// <summary>
            /// Initializes a new instance of the <see cref="VehicleScanPage"/> class.
            /// </summary>
            /// <param name="navigationService">The navigation service.</param>
            /// <param name="vDEMServices">The v dem services.</param>
            public VehicleScanPage(INavigationService navigationService, IVDEMServices vDEMServices, IPageDialogService pageDialogService)
            {
            try
            {
                InitializeComponent();
                NavigationService = navigationService;
                _vDEMservices = vDEMServices;
                _pageDialogService = pageDialogService;
                BindingContext = vehicleScanViewModel = new VehicleScanViewModel(navigationService, pageDialogService, vDEMServices);
                PK_ID_SUB_ASSY_PART_MASTER = 0;
               
            }
            catch (Exception ex)
            {

            }


            }
        

        #region Methods        
     
        void seperateData(TB_M_CONFIGURATION tB_M_CONFIGURATION)
        {
            try
            {
                decimal lineId = 0;
                if (GlobalSettings.Instance.IsLineScanned)
                {
                    lineId = App.Database.GetLineId(GlobalSettings.Instance.GlobalLineCode, "line");

                }
                else if (GlobalSettings.Instance.IsGroupScanned)
                {
                    lineId = App.Database.GetLineId(GlobalSettings.Instance.GlobalGroupCode, "group");
                }
                else if (GlobalSettings.Instance.IsProcessScanned)
                {
                    lineId = App.Database.GetLineId(GlobalSettings.Instance.GlobalProcessCode, "process");
                }

                
                
                ProcessCode = GlobalSettings.Instance.GlobalProcessCode;
                if (GlobalSettings.Instance.IsSubAssyLine)
                {
                   
                    TB_M_SUB_ASSEMBLY_PART_MASTER tB_M_SUB_ASSEMBLY_PART_MASTER = new TB_M_SUB_ASSEMBLY_PART_MASTER();
                    tB_M_SUB_ASSEMBLY_PART_MASTER = App.Database.Get_SUBASSY_DETAILS(Barcode.Length, lineId, Katashiki);
                    if (tB_M_SUB_ASSEMBLY_PART_MASTER != null && Barcode.Length == tB_M_SUB_ASSEMBLY_PART_MASTER.QRCODE_LENGTH)
                    {
                        bool colorRequired = false;
                        if (GlobalSettings.Instance.IsInlineRepairMain || GlobalSettings.Instance.IsDefectSummary || GlobalSettings.Instance.IsPendingInspectionMain)
                        {
                            if (GlobalSettings.Instance.IsLineScanned)
                            {
                                colorRequired = App.Database.GetSubAssyLine(GlobalSettings.Instance.GlobalLineCode, "line");

                            }
                            else if (GlobalSettings.Instance.IsGroupScanned)
                            {
                                colorRequired = App.Database.GetSubAssyLine(GlobalSettings.Instance.GlobalGroupCode, "group");
                            }
                            else if (GlobalSettings.Instance.IsProcessScanned)
                            {
                                colorRequired = App.Database.GetSubAssyLine(GlobalSettings.Instance.GlobalProcessCode, "process");
                            }
                        }
                        else
                        {
                            colorRequired = App.Database.GetSubAssyLine(GlobalSettings.Instance.GlobalProcessCode, "process");

                        }


                        string rawSuffix = Barcode.Substring(Convert.ToInt32(tB_M_SUB_ASSEMBLY_PART_MASTER.SUFFIX_FROM - 1),
                          Convert.ToInt32(tB_M_SUB_ASSEMBLY_PART_MASTER.SUFFIX_TO) -
                          Convert.ToInt32(tB_M_SUB_ASSEMBLY_PART_MASTER.SUFFIX_FROM - 1));

                        GlobalSettings.Instance.GlobalVehicleSuffix = SuffixCode = rawSuffix.Substring(0, 2);

                        if (colorRequired)
                        {
                            int colorFrom = Convert.ToInt32(tB_M_SUB_ASSEMBLY_PART_MASTER.COLOR_FROM - 1);
                            int colorTo = Convert.ToInt32(tB_M_SUB_ASSEMBLY_PART_MASTER.COLOR_TO);

                            // Correct substring extraction
                            GlobalSettings.Instance.GlobalVehicleColorCode = ColorCode =Barcode.Substring(colorFrom, (colorTo - colorFrom));
                        }

                        else
                        {

                                GlobalSettings.Instance.GlobalVehicleColorCode = ColorCode = tB_M_CONFIGURATION.Alt_Color_Code;
                        }

                        if (rawSuffix.Length == 3)
                        {
                            GlobalSettings.Instance.GlobalManualCode = ManualCode = rawSuffix.Substring(2, 1);
                        }
                        else
                        {
                            GlobalSettings.Instance.GlobalManualCode = tB_M_CONFIGURATION.Alt_Manual_Code;
                        }
                        GlobalSettings.Instance.GlobalSubAssyPart = SubAssyPartNo =Barcode.Substring(
                                                                                Convert.ToInt32(tB_M_SUB_ASSEMBLY_PART_MASTER.SUBASSPARTNO_FROM - 1),
                                                                                Convert.ToInt32(tB_M_SUB_ASSEMBLY_PART_MASTER.SUBASSPARTNO_TO) -
                                                                                Convert.ToInt32(tB_M_SUB_ASSEMBLY_PART_MASTER.SUBASSPARTNO_FROM - 1));
                        int start = Convert.ToInt32(tB_M_SUB_ASSEMBLY_PART_MASTER.KATASHIKI_FROM - 1);
                        int length = Convert.ToInt32(tB_M_SUB_ASSEMBLY_PART_MASTER.KATASHIKI_TO) - start;

                        if (Barcode.Length >= start + length)
                        {
                            KatashikiCode = Barcode.Substring(start, length);
                            if (!string.IsNullOrWhiteSpace(KatashikiCode))
                            {
                                KatashikiCode = KatashikiCode.Trim();
                            }
                        }
                        else
                        {
                            KatashikiCode = null;
                        }

                        GlobalSettings.Instance.GlobalKatashikiCode = KatashikiCode;
                        PK_ID_SUB_ASSY_PART_MASTER = tB_M_SUB_ASSEMBLY_PART_MASTER.PK_ID;






                    }
                }
                
                else
                {
                    GlobalSettings.Instance.GlobalVehicleID = VehicleID = Barcode.Substring(tB_M_CONFIGURATION.VEHID_START_POSITION, tB_M_CONFIGURATION.VEHID_LENGTH);
                    GlobalSettings.Instance.GlobalVehicleBodyNo = VehicleBodyNo = Barcode.Substring(tB_M_CONFIGURATION.BODYNO_START_POSITION, tB_M_CONFIGURATION.BODYNO_LENGTH);
                    GlobalSettings.Instance.GlobalVehicleSuffix = SuffixCode = Barcode.Substring(tB_M_CONFIGURATION.SUFFIXCD_START_POSITION, tB_M_CONFIGURATION.SUFFIXCD_LENGTH);
                    GlobalSettings.Instance.GlobalVehicleVIN = VehicleVIN = Barcode.Substring(tB_M_CONFIGURATION.VIN_START_POSITION, tB_M_CONFIGURATION.VIN_LENGTH);
                    GlobalSettings.Instance.GlobalVehicleColorCode = ColorCode = Barcode.Substring(tB_M_CONFIGURATION.COLORCD_START_POSITION, tB_M_CONFIGURATION.COLORCD_LENGTH);
                    if (Barcode.Length == tB_M_CONFIGURATION.VEH_KATASHIKI_LENGTH || Barcode.Length == tB_M_CONFIGURATION.VEH_KATASHIKI_LENGTH)
                    {
                        GlobalSettings.Instance.GlobalKatashikiCode = KatashikiCode = Barcode.Substring(tB_M_CONFIGURATION.KATASHIKICD_START_POSITION, tB_M_CONFIGURATION.KATASHIKICD_LENGTH).Trim();
                    }
                    else
                    {
                        GlobalSettings.Instance.GlobalKatashikiCode = KatashikiCode = string.Empty;
                    }
                    GlobalSettings.Instance.GlobalManualCode = ManualCode = tB_M_CONFIGURATION.IS_MANUAL_CD_PRESENT == 0 ? tB_M_CONFIGURATION.Alt_Manual_Code : Barcode.Substring(tB_M_CONFIGURATION.MANUALCD_START_POSITION, tB_M_CONFIGURATION.MANUALCD_LENGTH);
                }
                


            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle scan - Seperate Data: " + DateTime.Now, ex.Message.ToString(), ex.Source.ToString());
            }

        }
        #endregion
        protected override void OnAppearing()
        {
            base.OnAppearing();
            
        }
        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            //GC.Collect();
            //GC.WaitForPendingFinalizers();
            //GC.Collect();
        }
       
        protected override bool OnBackButtonPressed()
        {
            GlobalSettings.Instance.IsSingleDefectAddition = false;
            GlobalSettings.Instance.isVehicleInfo = false;
            GlobalSettings.Instance.ScannedVIN = string.Empty;
            GlobalSettings.Instance.VehicleScanValidation = 0;
            return base.OnBackButtonPressed();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            IsScanning = false;
            //StartScanning();
        }


        private void ScanNavigation(string result)
        {
            GlobalSettings.Instance.ScannedVIN = string.Empty;
            bool IsKatashikiValid = false;
            Device.BeginInvokeOnMainThread(async () =>
            {
                App.WriteLog.Log("Open", "Device Invoked ", "");

                UserDialogs.Instance.ShowLoading("Loading vehicle data..");
                App.WriteLog.Log("Vehicle scan Open: " + DateTime.Now, "", "");
                Barcode = result;
                var viewModel = (VehicleScanViewModel)BindingContext;
                string storedVin = viewModel.VIN;

                TB_M_CONFIGURATION tB_M_CONFIGURATION = new TB_M_CONFIGURATION();
                tB_M_CONFIGURATION = App.Database.Get_Configuration(GlobalSettings.Instance.GlobalPlantCode);
                if(result.Length > tB_M_CONFIGURATION.KATASHIKI_LENGTH)
                {
                    Katashiki = result.Substring(0, tB_M_CONFIGURATION.KATASHIKI_LENGTH);
                    IsKatashikiValid = App.Database.ValidateKatashiki(Katashiki);
                }
                else
                {
                    IsKatashikiValid = false;
                }

                if ((!GlobalSettings.Instance.IsSubAssyLine && (Barcode.Length == tB_M_CONFIGURATION.VEHICLE_CD_LENGTH || Barcode.Length == tB_M_CONFIGURATION.VEH_KATASHIKI_LENGTH)) || (GlobalSettings.Instance.IsSubAssyLine && IsKatashikiValid))
                {
                    GlobalSettings.Instance.IsMarriageProcess = false;
                    GlobalSettings.Instance.IsMarriageProcessCompleted = false;
                    GlobalSettings.Instance.SubAssyPartId = new List<int>();
                    GlobalSettings.Instance.SubAssyList = new Dictionary<string, string>();
                    seperateData(tB_M_CONFIGURATION);
                    GlobalSettings.Instance.IsVehicleScanned = true;
                    var colorList = App.Database.GetAllVehicleColorCode(ColorCode, SuffixCode, KatashikiCode);
                    var suffixList = App.Database.GetAllVehicleSuffixCode(SuffixCode, KatashikiCode);
                    var manualList = App.Database.GetAllManualCode(SuffixCode, GlobalSettings.Instance.GlobalManualCode, KatashikiCode);
                    var modelCode = App.Database.GetModelCode(KatashikiCode, SuffixCode);

                    if (colorList != null && suffixList != null && ((manualList != null && tB_M_CONFIGURATION.IS_MANUAL_CD_PRESENT == 1) || (tB_M_CONFIGURATION.IS_MANUAL_CD_PRESENT == 0)) && ((!GlobalSettings.Instance.IsSubAssyLine && !string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalVehicleVIN)) || (GlobalSettings.Instance.IsSubAssyLine && !string.IsNullOrWhiteSpace(SubAssyPartNo))))
                    {

                        var req = new PostVehicleTransactionDetailsIP { source = "Mobile", userId = GlobalSettings.Instance.GlobalUserID, lineCode = GlobalSettings.Instance.GlobalLineCode, processCode = GlobalSettings.Instance.GlobalProcessCode, vehicleInfoCode = Barcode, deviceId = GlobalSettings.Instance.Device_ID, plant_code = GlobalSettings.Instance.GlobalPlantCode, user_division_id = GlobalSettings.Instance.UserDivId, user_shop_cd = App.Database.GetShopCode(GlobalSettings.Instance.UserShopId), shiftId = Convert.ToInt32(GlobalSettings.Instance.GlobalShiftID), isSubAssy = GlobalSettings.Instance.IsSubAssyLine, marriage_Condition = GlobalSettings.Instance.IsSubAssyLine ? SubAssyCondition : "", PK_ID_MODEL = modelCode, SyncDataExpiryDays = GlobalSettings.Instance.SyncDataExpiryDays, PK_ID_SUB_ASSY_PART_MASTER = PK_ID_SUB_ASSY_PART_MASTER };
                        if (GlobalSettings.Instance.IsSingleDefectAddition)
                        {
                            req.isReEntryConfirmed = false;
                            req.actionInitiated = 2;
                            req.isSingleDefect = true;
                        }
                        if (GlobalSettings.Instance.IsInlineRepairMain)
                        {
                            req.is_Inline_Repair = true;
                            if (GlobalSettings.Instance.IsProcessScanned)
                            {
                                var codelist = App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId);
                                if (codelist != null)
                                {
                                    req.process_Id = Convert.ToInt32(codelist.PK_ID);
                                }
                            }
                            else if (GlobalSettings.Instance.IsLineScanned)
                            {
                                var codelist = App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId);
                                if (codelist != null)
                                {
                                    req.line_Id = Convert.ToInt32(codelist.PK_ID);
                                }
                            }
                            else if (GlobalSettings.Instance.IsGroupScanned)
                            {
                                var codelist = App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId);
                                if (codelist != null)
                                {
                                    req.group_Id = Convert.ToInt32(codelist.PK_ID);
                                }

                            }
                        }
                        if (GlobalSettings.Instance.isVehicleInfo)
                        {

                            if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten" || GlobalSettings.Instance.IsHenkatenManagement || GlobalSettings.Instance.IsDefectSummary)
                            {
                                await NavigationService.NavigateAsync("VehicleInfoPage");
                            }
                            else
                            {
                                await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage/VehicleInfoPage");

                            }

                        }
                        else
                        {
                            var input = new GetTransactionWebDetailIP();
                            input.vinNo = GlobalSettings.Instance.GlobalVehicleVIN;
                            input.PK_ID_MODEL = modelCode;
                            if (GlobalSettings.Instance.IsExportProcess && !GlobalSettings.Instance.IsSubAssyLine)
                            {
                                var exportRes = await _vDEMservices.GetExportVehicleInfo(input);
                                if (exportRes != null)
                                {
                                    if (!exportRes.isExportVehicle)
                                    {
                                        await DisplayAlert("Error", "Vehicle not valid. Select another vehicle", "Ok");
                                        IsScanning = false;
                                        scannerText.Focus();
                                        scannerText.Text = string.Empty;
                                        UserDialogs.Instance.HideLoading();
                                        return;
                                    }
                                    else
                                    {
                                        if (!exportRes.isVehKaku)
                                        {
                                            await DisplayAlert("Error", "Please Complete Plant Inspection", "Ok");
                                            IsScanning = false;
                                            scannerText.Focus();
                                            scannerText.Text = string.Empty;
                                            UserDialogs.Instance.HideLoading();
                                            return;
                                        }
                                    }
                                }
                            }
                            if (GlobalSettings.Instance.FunctionalAccess == "Henkaten Management" || GlobalSettings.Instance.IsHenkatenManagement)
                            {

                                UserDialogs.Instance.HideLoading();

                                if (GlobalSettings.Instance.VehicleScanValidation == 2)
                                {
                                    await AddVehcile();
                                    GlobalSettings.Instance.VehicleScanValidation = 0;
                                }
                                else if (GlobalSettings.Instance.VehicleScanValidation == 1)
                                {
                                    await UpdateAction();

                                }
                                else
                                {
                                    await InsertHenkatenDetails();
                                }
                                return;
                            }
                            if (GlobalSettings.Instance.FunctionalAccess == "Quality Gate" || GlobalSettings.Instance.FunctionalAccess == "Quality Inspection" || GlobalSettings.Instance.IsPendingInspectionMain || GlobalSettings.Instance.IsVehicleInspection || GlobalSettings.Instance.IsSingleDefectAddition)
                            {
                                if (GlobalSettings.Instance.IsPendingInspectionMain)
                                {
                                    req.is_Pending_Inspection = true;
                                }
                                if (GlobalSettings.Instance.IsProcessScanned)
                                {
                                    var codelist = App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId);
                                    if (codelist != null)
                                    {
                                        req.process_Id = Convert.ToInt32(codelist.PK_ID);


                                    }

                                }
                                else if (GlobalSettings.Instance.IsLineScanned)
                                {
                                    var codelist = App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId);
                                    if (codelist != null)
                                    {
                                        req.line_Id = Convert.ToInt32(codelist.PK_ID);


                                    }

                                }
                                else if (GlobalSettings.Instance.IsGroupScanned)
                                {
                                    var codelist = App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId);
                                    if (codelist != null)
                                    {
                                        req.group_Id = Convert.ToInt32(codelist.PK_ID);


                                    }

                                }
                            }
                            if (GlobalSettings.Instance.IsSubAssyLine)
                            {
                                req.colorCode = GlobalSettings.Instance.GlobalVehicleColorCode;
                                req.suffixCode = GlobalSettings.Instance.GlobalVehicleSuffix;
                                req.manualCode = GlobalSettings.Instance.GlobalManualCode;
                                req.sub_Assy_Part_No = GlobalSettings.Instance.GlobalSubAssyPart;
                                req.katashikiCode = GlobalSettings.Instance.GlobalKatashikiCode;
                            }
                            var res = await _vDEMservices.PostVehicleTransactionDetails(req);
                            if (res != null)
                            {


                                if (res.returnValue >= 0)
                                {
                                    if (!res.isVehicleSuffixValid)
                                    {
                                        UserDialogs.Instance.HideLoading();

                                        if (GlobalSettings.Instance.IsSubAssyLine)
                                        {
                                            await DisplayAlert("Error", "SubAssemblyPart not valid. Select another SubAssemblyPart", "Ok");

                                        }
                                        else
                                        {
                                            await DisplayAlert("Error", "Vehicle not valid. Select another vehicle", "Ok");

                                        }
                                        IsScanning = false;
                                        scannerText.Focus();
                                        scannerText.Text = string.Empty;
                                        return;
                                    }
                                    

                                    GlobalSettings.Instance.ApplicableId = res.APPLICABLE_ID;
                                    var IS_Mobile_Sync_Pending = App.Database.CheckScheduleSyncStatus(GlobalSettings.Instance.ApplicableId);

                                    GlobalSettings.Instance.Is_Mobile_NotSynced = IS_Mobile_Sync_Pending;

                                    GlobalSettings.Instance.Schedule_Sequence = res.SCHEDULE_SEQUENCE;
                                    GlobalSettings.Instance.Schedule_Year = Convert.ToInt32(res.SCHEDULE_YEAR);
                                    GlobalSettings.Instance.CurrentVehicleQRCode = Barcode;

                                    GlobalSettings.Instance.ScannedVIN = GlobalSettings.Instance.IsSubAssyLine ? res.subAssyDetails.SUB_ASSEMBLY_PART_NUMBER : res.vehicleDetails.VIN;
                                    if (!GlobalSettings.Instance.IsSubAssyLine)
                                    {
                                        App.Database.Save_CriticalPartData("", res.vehicleDetails.ENG_NO, res.vehicleDetails.VIN, res.vehicleDetails.KEY_NO, res.vehicleDetails.ENG_PREFIX, res.vehicleDetails.CNG_TANK_NUMBER, res.vehicleDetails.FUEL_TYPE, res.vehicleDetails?.VINMS, res.vehicleDetails?.BODY_NO, res.APPLICABLE_ID);
                                    }
                                    else
                                    {
                                        App.Database.Save_CriticalPartData(res.subAssyDetails.SUB_ASSEMBLY_PART_NUMBER, "", "", "", "", "", "", "", "", res.APPLICABLE_ID);
                                    }
                                    GlobalSettings.Instance.GlobalVehicleEntry = res.vehicleEntryCount == 0 ? 1 : res.vehicleEntryCount;
                                    GlobalSettings.Instance.ScanHistoryId = res.scanHistoryId;



                                    GlobalSettings.Instance.GlobalVehicleEntry = res.vehicleEntryCount == 0 ? 1 : res.vehicleEntryCount;
                                    GlobalSettings.Instance.ScanHistoryId = res.scanHistoryId;

                                    if (GlobalSettings.Instance.IsSingleDefectAddition)
                                    {
                                        if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                                        {
                                            await NavigationService.NavigateAsync("AddDefectPage");
                                        }
                                        else
                                        {
                                            await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage/AddDefectPage");

                                        }

                                    }
                                    else if (GlobalSettings.Instance.IsInlineRepairMain)
                                    {
                                        if((App.Database.Get_DEFECT_DETAILS()!=null) && (GlobalSettings.Instance.IsSubAssyLine && (App.Database.Get_CriticalPartData().SUB_ASSY_PART_NUMBER == App.Database.Get_DEFECT_DETAILS().SUB_ASSEMBLY_PART_NUMBER) ||
                                           !GlobalSettings.Instance.IsSubAssyLine && (App.Database.Get_CriticalPartData().VIN==App.Database.Get_DEFECT_DETAILS().VIN_NO)))
                                            await NavigationService.NavigateAsync("DefectRepairStatusPage");
                                        else
                                        await NavigationService.NavigateAsync("FilterDefectSummaryPage");
                                    }
                                    else if (GlobalSettings.Instance.IsPendingInspectionMain)
                                    {
                                        if (GlobalSettings.Instance.IsDeclaration)
                                        {
                                            await NavigationService.NavigateAsync("AddDefectPage");
                                        }
                                        else
                                        {
                                            GlobalSettings.Instance.GlobalSpecList = new System.Collections.ObjectModel.ObservableCollection<Models.SpecMainModel>();
                                            await NavigationService.NavigateAsync("FilterPendingSummaryPage");
                                        }

                                    }
                                    else if (res.pendingDefectsInOtherLine)
                                    {
                                        MessagingCenter.Subscribe<DefectPendingPopupPage>(this, "DefectAlert", (args) =>
                                        {
                                            IsScanning = false;
                                            //await Task.Delay(600);
                                            scannerText.Focus();
                                            scannerText.Text = string.Empty;
                                        });
                                        var page = new DefectPendingPopupPage();
                                        await PopupNavigation.Instance.PushAsync(page);

                                    }

                                    else
                                    {
                                        GlobalSettings.Instance.IsMarriageProcess = res.isMarriageProcess;
                                        GlobalSettings.Instance.IsMarriageProcessCompleted = res.isMarriageProcessCompleted;
                                        GlobalSettings.Instance.SubAssyPartId = res.subAssyPartId;

                                        if (res.pendingVehicleDetails != null && res.pendingVehicleDetails.Count > 0 && GlobalSettings.Instance.UserDivId != 2 && GlobalSettings.Instance.FunctionalAccess == "Quality Gate" || (GlobalSettings.Instance.FunctionalAccess == "Quality Gate+Pending Inspection+Inline Repair+Henkaten" && GlobalSettings.Instance.IsVehicleInspection))
                                        {
                                            if (string.IsNullOrWhiteSpace(GlobalSettings.Instance.InspectedVIN) || ((!GlobalSettings.Instance.IsSubAssyLine && GlobalSettings.Instance.InspectedVIN != res.vehicleDetails?.VIN) || (GlobalSettings.Instance.InspectedVIN != res.subAssyDetails?.SUB_ASSEMBLY_PART_NUMBER && GlobalSettings.Instance.IsSubAssyLine)))
                                            {
                                                if (App.Database.Get_INSP_MISS_VEHICLES().Count > 0)
                                                {
                                                    List<TB_R_INSP_MISS_VEHICLES> tB_R_INSP_MISS_VEHICLEs = new List<TB_R_INSP_MISS_VEHICLES>();
                                                    tB_R_INSP_MISS_VEHICLEs = App.Database.Get_INSP_MISS_VEHICLES();
                                                    foreach (var vehicle in tB_R_INSP_MISS_VEHICLEs)
                                                    {
                                                        var vehicleToRemove = res.pendingVehicleDetails.FirstOrDefault(x => x.VIN_NO == vehicle.VIN_NO);

                                                        if (vehicleToRemove != null)
                                                        {
                                                            res.pendingVehicleDetails.Remove(vehicleToRemove); // Remove only the matching entry
                                                        }
                                                    }
                                                }
                                                if (res.pendingVehicleDetails.Count > 0)
                                                {
                                                    NavigationParameters np = new NavigationParameters();
                                                    np.Add("PendingVehicleList", res.pendingVehicleDetails);
                                                    await NavigationService.NavigateAsync("InspectionMissedVehiclesPage", np);

                                                }
                                                else
                                                {

                                                    GlobalSettings.Instance.GlobalSpecList = new System.Collections.ObjectModel.ObservableCollection<Models.SpecMainModel>();
                                                    if (res.vehicleEntryCount == 0)
                                                    {

                                                        GlobalSettings.Instance.GlobalSpecList = new System.Collections.ObjectModel.ObservableCollection<Models.SpecMainModel>();
                                                        if (res.vehicleEntryCount == 0)
                                                        {
                                                            if (res.APPLICABLE_ID <= 0 && !req.isSingleDefect && res.returnValue >= 0 && !req.is_Inline_Repair && !req.is_Pending_Inspection)
                                                            {
                                                                UserDialogs.Instance.HideLoading();

                                                                NavigationParameters np = new NavigationParameters();
                                                                np.Add("NoSchedule", "NoSchedule");
                                                                await NavigationService.NavigateAsync("CheckListPage", np);
                                                                return;
                                                            }

                                                            if (res.isMarriageProcess && !res.isMarriageProcessCompleted && App.Database.GetMarriageItems().Count > 0)
                                                            {
                                                                NavigationParameters np = new NavigationParameters();
                                                                np.Add("isMarriageProcessCompleted", res.isMarriageProcessCompleted);

                                                                await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);
                                                            }
                                                            else if (res.isMarriageProcess && res.isMarriageProcessCompleted && res.subAssyPartId != null && res.subAssyPartId.Count > 0)
                                                            {
                                                                NavigationParameters np = new NavigationParameters();
                                                                np.Add("subAssyPartID", res.subAssyPartId);
                                                                np.Add("isMarriageProcessCompleted", res.isMarriageProcessCompleted);

                                                                await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);

                                                            }
                                                            else
                                                            {
                                                                await NavigationService.NavigateAsync("../CheckListPage");

                                                            }

                                                        }
                                                        else
                                                        {
                                                            await NavigationService.NavigateAsync("../ReInspectionPage");//VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage/ReInspectionPage");
                                                        }
                                                        // await NavigationService.NavigateAsync("../CheckListPage");
                                                    }

                                                    else
                                                    {
                                                        await NavigationService.NavigateAsync("../ReInspectionPage");//VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage/ReInspectionPage");
                                                    }


                                                }


                                            }
                                            else
                                            {
                                                GlobalSettings.Instance.GlobalSpecList = new System.Collections.ObjectModel.ObservableCollection<Models.SpecMainModel>();
                                                if (res.vehicleEntryCount == 0)
                                                {
                                                    App.WriteLog.Log("Open", "if vehicle re-entry count = 0", "");
                                                    if (res.APPLICABLE_ID <= 0 && !req.isSingleDefect && res.returnValue >= 0 && !req.is_Inline_Repair && !req.is_Pending_Inspection)
                                                    {
                                                        UserDialogs.Instance.HideLoading();

                                                        NavigationParameters np = new NavigationParameters();
                                                        np.Add("NoSchedule", "NoSchedule");
                                                        await NavigationService.NavigateAsync("CheckListPage", np);
                                                        return;
                                                    }
                                                    if (res.isMarriageProcess && !res.isMarriageProcessCompleted && App.Database.GetMarriageItems().Count > 0)
                                                    {
                                                        NavigationParameters np = new NavigationParameters();
                                                        np.Add("isMarriageProcessCompleted", res.isMarriageProcessCompleted);
                                                        await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);
                                                    }
                                                    else if (res.isMarriageProcess && res.isMarriageProcessCompleted && res.subAssyPartId != null && res.subAssyPartId.Count > 0)
                                                    {
                                                        NavigationParameters np = new NavigationParameters();
                                                        np.Add("subAssyPartID", res.subAssyPartId);
                                                        np.Add("isMarriageProcessCompleted", res.isMarriageProcessCompleted);
                                                        await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);

                                                    }
                                                    else
                                                    {
                                                        await NavigationService.NavigateAsync("../CheckListPage");

                                                    }
                                                }
                                                else
                                                {
                                                    await NavigationService.NavigateAsync("../ReInspectionPage");//VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage/ReInspectionPage");
                                                }

                                            }
                                            GlobalSettings.Instance.InspectedVIN = string.Empty;



                                        }
                                        else
                                        {
                                            GlobalSettings.Instance.GlobalSpecList = new System.Collections.ObjectModel.ObservableCollection<Models.SpecMainModel>();
                                            if (res.vehicleEntryCount == 0)
                                            {
                                                App.WriteLog.Log("Open", "if vehicle re-entry count = 0", "");
                                                if (res.APPLICABLE_ID <= 0 && !req.isSingleDefect && res.returnValue >= 0 && !req.is_Inline_Repair && !req.is_Pending_Inspection)
                                                {
                                                    UserDialogs.Instance.HideLoading();

                                                    IsScanning = false;
                                                    scannerText.Focus();
                                                    scannerText.Text = string.Empty;
                                                    GlobalSettings.Instance.CurrentVehicleQRCode = Barcode;

                                                    GlobalSettings.Instance.ScannedVIN = GlobalSettings.Instance.IsSubAssyLine ? res.subAssyDetails.SUB_ASSEMBLY_PART_NUMBER : res.vehicleDetails.VIN;
                                                    if (!GlobalSettings.Instance.IsSubAssyLine)
                                                    {
                                                        App.Database.Save_CriticalPartData("", res.vehicleDetails.ENG_NO, res.vehicleDetails.VIN, res.vehicleDetails.KEY_NO, res.vehicleDetails.ENG_PREFIX, res.vehicleDetails.CNG_TANK_NUMBER, res.vehicleDetails.FUEL_TYPE, res.vehicleDetails?.VINMS, res.vehicleDetails?.BODY_NO, res.APPLICABLE_ID);
                                                    }
                                                    else
                                                    {
                                                        App.Database.Save_CriticalPartData(res.subAssyDetails.SUB_ASSEMBLY_PART_NUMBER, "", "", "", "", "", "", "", "", res.APPLICABLE_ID);
                                                    }
                                                    GlobalSettings.Instance.GlobalVehicleEntry = res.vehicleEntryCount == 0 ? 1 : res.vehicleEntryCount;
                                                    GlobalSettings.Instance.ScanHistoryId = res.scanHistoryId;
                                                    NavigationParameters np = new NavigationParameters();
                                                    np.Add("NoSchedule", "NoSchedule");
                                                    await NavigationService.NavigateAsync("CheckListPage", np);
                                                    return;
                                                }
                                                if (res.isMarriageProcess && !res.isMarriageProcessCompleted && App.Database.GetMarriageItems().Count > 0)
                                                {
                                                    NavigationParameters np = new NavigationParameters();
                                                    np.Add("isMarriageProcessCompleted", res.isMarriageProcessCompleted);
                                                    await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);
                                                }
                                                else if (res.isMarriageProcess && res.isMarriageProcessCompleted && res.subAssyPartId != null && res.subAssyPartId.Count > 0)
                                                {
                                                    NavigationParameters np = new NavigationParameters();
                                                    np.Add("subAssyPartID", res.subAssyPartId);
                                                    np.Add("isMarriageProcessCompleted", res.isMarriageProcessCompleted);
                                                    await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);

                                                }
                                                else
                                                {
                                                    await NavigationService.NavigateAsync("../CheckListPage");

                                                }

                                            }
                                            else
                                            {
                                                await NavigationService.NavigateAsync("../ReInspectionPage");//VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage/ReInspectionPage");
                                            }
                                        }


                                    }
                                    scannerText.Unfocus();
                                }
                                else
                                {
                                    UserDialogs.Instance.HideLoading();
                                    await DisplayAlert("Error", res.returnMessage, "Ok");
                                    IsScanning = false;
                                    scannerText.Focus();
                                    scannerText.Text = string.Empty;
                                    return;
                                }

                            }
                            else
                            {
                                DependencyService.Get<IToastMessage>().Show(StringResource.NetworkIssue);
                                IsScanning = false;
                                await Task.Delay(600);
                                scannerText.Focus();
                                scannerText.Text = string.Empty;
                            }
                        }

                    }
                    else
                    {
                        DependencyService.Get<IToastMessage>().Show(StringResource.InvalidQRCode);
                        IsScanning = false;
                        await Task.Delay(600);
                        scannerText.Focus();
                        scannerText.Text = string.Empty;
                    }
                }
                else
                {
                    DependencyService.Get<IToastMessage>().Show(StringResource.InvalidQRCode);
                    IsScanning = false;
                    await Task.Delay(600);
                    scannerText.Focus();
                    scannerText.Text = string.Empty;
                }
                App.WriteLog.Log("Vehicle scan Close: " + DateTime.Now, "", "");
                UserDialogs.Instance.HideLoading();
            });
        }
        private async Task AddVehcile()
        {
            try
            {
                var viewModel = (VehicleScanViewModel)BindingContext;
                double PK_ID_HENKATEN = viewModel.PK_ID_HENKATEN;
                double PK_ID_PROCESS = viewModel.PK_ID_PROCESS;
                var addVehicle = new PutHenkathenAddVehicleIP
                {
                    pk_Id_Henkathen = Convert.ToDecimal(PK_ID_HENKATEN),
                    pk_Id_Process = Convert.ToDecimal(PK_ID_PROCESS),
                    userId = GlobalSettings.Instance.GlobalUserID,
                    is_closed = 0,
                    vin = GlobalSettings.Instance.GlobalVehicleVIN,
                    subAssy_Part = GlobalSettings.Instance.GlobalSubAssyPart,
                };
                var res = await _vDEMservices.PutHenkathenAddVehicle(addVehicle);
                if(res==null)
                    await _pageDialogService.DisplayAlertAsync(string.Empty, res.returnMessage, StringResource.OkText);
                else if (res!=null && res.returnValue < 0)
                    await _pageDialogService.DisplayAlertAsync(string.Empty, res.returnMessage, StringResource.OkText);
                else if (res!=null && res.returnValue >= 0)
                DependencyService.Get<IToastMessage>().Show("Vehicle Added successfully");
                await NavigationService.NavigateAsync("HenkatenDetailsPage");
            }
            catch (Exception ex)
            {
            }
        }

        private async Task UpdateAction()
        {
            try
            {
                var popup = new HenkatenEndVehiclePopup();
                bool proceed = false;

                // Create a TaskCompletionSource to handle the popup response asynchronously
                var tcs = new TaskCompletionSource<bool>();

                // Subscribe to the popup's OnPopupClosed event
                popup.OnPopupClosed += (result) =>
                {
                    proceed = result;
                    tcs.SetResult(proceed); // Complete the task with the result of the popup
                };

                // Show the popup and wait for the result
                await PopupNavigation.Instance.PushAsync(popup);

                // Wait for the task to be completed by the user interaction
                await tcs.Task;

                // If user selected 'No', exit the method
                if (!proceed)
                {
                    IsScanning = false;
                    await Task.Delay(600);
                    scannerText.Focus();
                    scannerText.Text = string.Empty;
                    return;
                }

                // If the user clicked "Yes", proceed with the update logic
                else
                {
                    var viewModel = (VehicleScanViewModel)BindingContext;
                    double PK_ID_HENKATEN = viewModel.PK_ID_HENKATEN;
                    double PK_ID_PROCESS = viewModel.PK_ID_PROCESS;
                    string ActionDescription = viewModel.ActionDescription;
                    int Isclosed = viewModel.Is_Closed;

                    var UpdateDetail = new PutHenkatenUpdateDetailsIP
                    {
                        pk_Id_Henkathen = Convert.ToDecimal(PK_ID_HENKATEN),
                        pk_Id_Process = Convert.ToDecimal(PK_ID_PROCESS),
                        userId = GlobalSettings.Instance.GlobalUserID,
                        action_Description = ActionDescription,
                        is_closed = Convert.ToDecimal(Isclosed),
                        vin = GlobalSettings.Instance.GlobalVehicleVIN,
                        subAssy_Part = GlobalSettings.Instance.GlobalSubAssyPart,
                        shift_Id = Convert.ToDecimal(GlobalSettings.Instance.GlobalShiftID)
                    };

                    var response = await _vDEMservices.PutHenkatenUpdateDetails(UpdateDetail);

                    if (response != null)
                    {
                        if(response.returnValue >= 0)
                        {
                            DependencyService.Get<IToastMessage>().Show("Henkaten Closed successfully");
                            GlobalSettings.Instance.VehicleScanValidation = 0;
                            App.Database.CloseHenkaten();
                            await NavigationService.NavigateAsync("HenkatenDetailsPage");
                        }
                        else
                        {
                            await _pageDialogService.DisplayAlertAsync("", response.returnMessage, StringResource.OkText);
                            IsScanning = false;
                            await Task.Delay(600);
                            scannerText.Focus();
                            scannerText.Text = string.Empty;
                        }
                        
                    }
                    else
                    {
                        await _pageDialogService.DisplayAlertAsync("Error", "Failed to update Henkaten details.", StringResource.OkText);
                        IsScanning = false;
                        await Task.Delay(600);
                        scannerText.Focus();
                        scannerText.Text = string.Empty;
                    }
                    
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions appropriately
                await _pageDialogService.DisplayAlertAsync("Error", "An error occurred while updating details.", StringResource.OkText);
                IsScanning = false;
                await Task.Delay(600);
                scannerText.Focus();
                scannerText.Text = string.Empty;
            }
        }


        private async Task InsertHenkatenDetails()
        {
            UserDialogs.Instance.ShowLoading("Inserting Henkaten details..");
            var henkatenDetails = App.Database.GetAddHenkatenDetails();

            try
            {
                var req = new AddHenkatenIP();
                if (henkatenDetails.SELECTED_CRITERIA == 1)
                {
                    var addehenkatenIP = FormAddHenkatenIP(henkatenDetails);

                    // Ensure no duplicate manual-color pairs
                    addehenkatenIP.ManualColorList = addehenkatenIP.ManualColorList
                        .GroupBy(x => new { x.manual, x.color })
                        .Select(g => g.First())
                        .ToList();

                    var res = await _vDEMservices.InsertHenkatenDetails(addehenkatenIP);
                    if (res != null)
                    {
                        if (res.returnValue >= 0)
                        {
                            if (res.returnValue == 10)
                            {
                                await _pageDialogService.DisplayAlertAsync(string.Empty, res.returnMessage, StringResource.OkText);
                                IsScanning = false;
                                await Task.Delay(600);
                                scannerText.Focus();
                                scannerText.Text = string.Empty;
                                await NavigationService.NavigateAsync("HenkatenListPage");
                            }
                            else
                            {
                                string VIN = !string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalVehicleVIN) ? GlobalSettings.Instance.GlobalVehicleVIN : GlobalSettings.Instance.GlobalSubAssyPart;
                                await PopupNavigation.Instance.PushAsync(new HenkatenRandomVehicleConfirmationPopup(GlobalSettings.Instance.IsSubAssyLine, VIN, NavigationService));
                            }
                        }
                        else
                        {
                            UserDialogs.Instance.HideLoading();
                            await _pageDialogService.DisplayAlertAsync(string.Empty, res.returnMessage, StringResource.OkText);
                            IsScanning = false;
                            await Task.Delay(600);
                            scannerText.Focus();
                            scannerText.Text = string.Empty;
                        }
                    }
                }
                else if (henkatenDetails.SELECTED_CRITERIA == 2)
                {
                    var confirmStartVehicleIP = new ConfirmStartVehicleIP
                    {
                        VIN = GlobalSettings.Instance.GlobalVehicleVIN,
                        SUB_ASSY_PARTNUMBER = GlobalSettings.Instance.GlobalSubAssyPart
                    };

                    var processdetails = App.Database.GetProcessDetails(henkatenDetails.PK_ID_PROCESS);
                    confirmStartVehicleIP.PK_ID_LINE = Convert.ToInt32(processdetails?.PK_ID_LINE);
                    confirmStartVehicleIP.PK_ID_DIVISION = Convert.ToInt32(processdetails?.PK_ID_DIVISION);

                    var res = await _vDEMservices.ValidateStartVehicle(confirmStartVehicleIP);
                    if (res != null)
                    {
                        if (res.returnValue >= 0)
                        {
                            if (res.IsSameVehicle)
                            {
                                var addhenkatenIP = FormAddHenkatenIP(henkatenDetails);
                                addhenkatenIP.ManualColorList = addhenkatenIP.ManualColorList
                                    .GroupBy(x => new { x.manual, x.color })
                                    .Select(g => g.First())
                                    .ToList();

                                var result = await _vDEMservices.InsertHenkatenDetails(addhenkatenIP);
                                if (result.returnValue >= 0)
                                {
                                    if (result.returnValue == 10)
                                    {
                                        await _pageDialogService.DisplayAlertAsync(string.Empty, result.returnMessage, StringResource.OkText);
                                        IsScanning = false;
                                        await Task.Delay(600);
                                        scannerText.Focus();
                                        scannerText.Text = string.Empty;
                                        await NavigationService.NavigateAsync("HenkatenListPage");
                                    }
                                    else
                                    {
                                        string VIN = !string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalVehicleVIN) ? GlobalSettings.Instance.GlobalVehicleVIN : GlobalSettings.Instance.GlobalSubAssyPart;
                                        await PopupNavigation.Instance.PushAsync(new HenkatenRandomVehicleConfirmationPopup(GlobalSettings.Instance.IsSubAssyLine, VIN, NavigationService));
                                    }
                                }
                                else
                                {
                                    UserDialogs.Instance.HideLoading();
                                    await _pageDialogService.DisplayAlertAsync(string.Empty, result.returnMessage, StringResource.OkText);
                                    IsScanning = false;
                                    await Task.Delay(600);
                                    scannerText.Focus();
                                    scannerText.Text = string.Empty;
                                }
                            }
                            else
                            {
                                GlobalSettings.Instance.ShiftStartVehicle = res.StartVIN;
                                GlobalSettings.Instance.ShiftStartSubAssy = res.Start_SUB_ASSY;

                                if ((!string.IsNullOrWhiteSpace(res.StartVIN) || !string.IsNullOrWhiteSpace(res.Start_SUB_ASSY)) && res.IsSameVehicle == false)
                                {
                                    await NavigationService.NavigateAsync("HenkatenStartVehicleConfirmationPage");
                                }
                                else
                                {
                                    var addehenkatenIP = FormAddHenkatenIP(henkatenDetails);
                                    addehenkatenIP.ManualColorList = addehenkatenIP.ManualColorList
                                        .GroupBy(x => new { x.manual, x.color })
                                        .Select(g => g.First())
                                        .ToList();

                                    var result = await _vDEMservices.InsertHenkatenDetails(addehenkatenIP);
                                    if (result != null)
                                    {
                                        if (result.returnValue >= 0)
                                        {
                                            if (result.returnValue == 10)
                                            {
                                                await _pageDialogService.DisplayAlertAsync("Alert", result.returnMessage, StringResource.OkText);
                                                IsScanning = false;
                                                await Task.Delay(600);
                                                scannerText.Focus();
                                                scannerText.Text = string.Empty;
                                                await NavigationService.NavigateAsync("HenkatenListPage");
                                            }
                                            else
                                            {
                                                string VIN = !string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalVehicleVIN) ? GlobalSettings.Instance.GlobalVehicleVIN : GlobalSettings.Instance.GlobalSubAssyPart;
                                                await PopupNavigation.Instance.PushAsync(new HenkatenRandomVehicleConfirmationPopup(GlobalSettings.Instance.IsSubAssyLine, VIN, NavigationService));
                                            }
                                        }
                                        else
                                        {
                                            UserDialogs.Instance.HideLoading();
                                            await _pageDialogService.DisplayAlertAsync(string.Empty, result.returnMessage, StringResource.OkText);
                                            IsScanning = false;
                                            await Task.Delay(600);
                                            scannerText.Focus();
                                            scannerText.Text = string.Empty;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            UserDialogs.Instance.HideLoading();
                            await _pageDialogService.DisplayAlertAsync("Alert", res.returnMessage, StringResource.OkText);
                            IsScanning = false;
                            await Task.Delay(600);
                            scannerText.Focus();
                            scannerText.Text = string.Empty;
                        }
                    }
                    else
                    {
                        UserDialogs.Instance.HideLoading();
                        await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                        IsScanning = false;
                        await Task.Delay(600);
                        scannerText.Focus();
                        scannerText.Text = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                IsScanning = false;
                await Task.Delay(600);
                scannerText.Focus();
                scannerText.Text = string.Empty;
                await _pageDialogService.DisplayAlertAsync(string.Empty, "Failed to Add Henkaten", StringResource.OkText);
            }
            finally
            {
                GlobalSettings.Instance.IsAddHenkaten = false;
                UserDialogs.Instance.HideLoading();
            }
        }
        public AddHenkatenIP FormAddHenkatenIP(TB_R_ADDHENKATEN_DETAILS henkatenDetails)
        {
            AddHenkatenIP addHenkatenIP = new AddHenkatenIP();
            try
            {
                addHenkatenIP.PK_ID_PROCESS = henkatenDetails.PK_ID_PROCESS;
                addHenkatenIP.HENKATEN_NAME = henkatenDetails.HENKATEN_NAME;
                addHenkatenIP.PK_ID_CATEGORY = henkatenDetails.PK_ID_CATEGORY;
                addHenkatenIP.PK_ID_CONDITION = henkatenDetails.PK_ID_CONDITION;
                addHenkatenIP.HENKATEN_ACTION = henkatenDetails.HENKATEN_ACTION;
                addHenkatenIP.HENKATEN_DESCRIPTION = henkatenDetails.HENKATEN_DESCRIPTION;
                addHenkatenIP.HENKATEN_IMAGE_IN_BYTE = GlobalSettings.Instance.CapturedByteStream;
                addHenkatenIP.SELECTED_CRITERIA = henkatenDetails.SELECTED_CRITERIA;
                addHenkatenIP.SELECTED_TYPES = henkatenDetails.SELECTED_TYPES;
                addHenkatenIP.IsPredefinedHenkaten = henkatenDetails.IsPredefinedHenkaten == 1;
                addHenkatenIP.VIN = GlobalSettings.Instance.GlobalVehicleVIN;
                addHenkatenIP.SUB_ASSY_PARTNUMBER = GlobalSettings.Instance.GlobalSubAssyPart;
                addHenkatenIP.UserId = GlobalSettings.Instance.GlobalUserID;
                addHenkatenIP.source = "Mobile";

                // Manual-related
                var henkatensuffixdetails = App.Database.GetHenkatenSuffixDetails();
                addHenkatenIP.PK_ID_SUFFIX = henkatensuffixdetails;
                var henkatencolordetails = App.Database.GetHenkatenColorDetails();
                addHenkatenIP.PK_ID_COLOR = henkatencolordetails;

                addHenkatenIP.PK_ID_MANUAL = App.Database.GetHenkatenManualIds();

                addHenkatenIP.ManualColorList = App.Database.GetHenkatenManualColorMapping()
                    .Select(x => new ManualColorData { manual = x.manual, color = x.color })
                    .ToList();
            }
            catch (Exception ex)
            {
                // log if needed
            }
            return addHenkatenIP;
        }

        private void scannerText_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(scannerText.Text))
            {
                ScanNavigation(scannerText.Text);
            }
        }
        /// <summary>
        /// Vehicle scan through Camera
        /// </summary>
        private void CameraScan()
        {
            var options = new MobileBarcodeScanningOptions
            {
                AutoRotate = false,
                UseFrontCameraIfAvailable = false,
                TryHarder = true,
                UseNativeScanning = true,
            };

            var scannerPage = new ZXingScannerPage(options)
            {
                DefaultOverlayTopText = "Align the barcode within the frame",
                DefaultOverlayBottomText = string.Empty,
                DefaultOverlayShowFlashButton = true,

            };

            scannerPage.OnScanResult += (result) =>
            {
                // Stop scanning
                scannerPage.IsScanning = false;
                //GC.Collect();
                // Pop the page and show the result
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PopAsync(true);
                    scannerText.Text = result.Text;
                });
            };

            scannerPage.Title = "Scan " + Title;
            Navigation.PushAsync(scannerPage);
        }

        void Handle_CameraButtonClicked(object sender, EventArgs e)
        {
            CameraScan();
        }
    }
}