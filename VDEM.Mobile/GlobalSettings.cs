using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using VDEM.Mobile.Models;

namespace VDEM.Mobile
{
    public class GlobalSettings
    {
        private static readonly GlobalSettings _instance = new GlobalSettings();
        public static GlobalSettings Instance
        {
            get { return _instance; }
        }
        //Production URL = "http://192.168.242.207:90/"
        //Development URL = "http://192.168.242.116:92"
        //UAT Instance = "http://192.168.242.116:93"
        //TF server UR = "https://175.100.151.51:91/"
        public const string SocketURL = "ws://175.100.151.51:80/ws";
        public const string EndPointURL = "http://175.100.151.51:80/"; ////*http://192.168.31.11:62694/  http://192.168.254.141:90/*/ // https://175.100.151.51:91/ //New Ip  //  http://192.168.242.116:90/
        public string AccessToken { get; set; }
        public string BaseEndpoint { get; set; }
        public string Socket { get; set; }
        public bool IsVehicleScanned { get; set; }
        public string GlobalUserID { get; set; }
        public string GlobalShiftID { get; set; }

        public string GlobalShopName { get; set; }
        //Add Defect
        public byte[] CapturedByteStream { get; set; }
        public bool IsSingleDefectAddition { get; set; }

        public  string GlobalVehicleID { get; set; }
        public string GlobalVehicleBodyNo { get; set; }
        public string GlobalVehicleSuffix { get; set; }
        public string GlobalManualCode { get; set; }
        public string GlobalVehicleVIN { get; set; }
        public string GlobalSubAssyPart { get; set; }
        public string GlobalVehicleURN { get; set; }
        public string GlobalVehicleColorCode { get; set; }
        public string GlobalVehicleEngine { get; set; }
        public string PreviousVehicle { get; set; }

        public string GlobalShiftName { get; set; }
        public string GlobalProcessCode{ get; set; }
        public int Schedule_Year { get; set; }
        public string Schedule_Sequence { get; set; }
        public decimal QgPendingAreaId { get; set; }
        public decimal QgPendingSpecId { get; set; }
        public string GlobalLineCode { get; set; }
        public Dictionary<string, string> SubAssyList { get; set; }

        public string GlobalPlantCode { get; set; }
        public string Android_ID { get; set; }
        public string Windows_ID { get; set; }
        public string Device_ID { get; set; }
        public int TotalAreaPending { get; set; }
        public string GlobalProcessName { get; set; }
        public int GlobalVehicleEntry { get; set; }
        public bool IsDeptValidationFailed { get; set; }
        public bool IsProcessCategoryValidationFailed { get; set; }
        public bool IsGroupScanned { get; set; }
        public string GlobalGroupCode { get; set; }
        public string GlobalKatashikiCode { get; set; }
        public string GlobalLineName { get; set; }
        public string GlobalGroupName { get; set; }
        public bool IsProcessScanned { get; set; }
        public bool IsHenkatenSkipped { get; set; }
        public bool IsLineScanned { get; set; }
        public bool IsColorRequired { get; set; }
        public bool IsDeclaration { get; set; }
        public string PageTitle { get; set; }
        public string FirebaseToken { get; set; }
        public string DeptName { get; set; }
        public string DEFECT_NO { get; set; }
        public decimal SelectedLineId { get; set; }
        public decimal SelectedProcessId { get; set; }
        public decimal SelectedGroupId { get; set; }

        public ObservableCollection<SpecMainModel> GlobalSpecList { get; set; } //= new ObservableCollection<SpecMainModel>();
        public ObservableCollection<SpecMainModel> GlobalSpecItems { get; set; } //= new ObservableCollection<SpecMainModel>();
        public Dictionary<decimal, ObservableCollection<CheckItemModel>> GlobalCheckItemList { get; set; }
        public int GlobalCurrentSpecID { get; set; }
        public int ScanHistoryId { get; set; }

        public string AppVersion { get; set; }

        public int UserRoleID { get; set; }

        public bool isVehicleInfo { get; set; }

        public string RoleName { get; set; }
        public string Functionality_Access { get; set; }
        public int DepartmentID { get; set; }
        public int ShopID { get; set; }
        public string Barcodetype { get; set; }
        public string UserCategory { get; set; }
        public string VersionNumber { get; set; }
        public bool IsFirstLaunch { get; set; }
        public bool IsAllAreaPending { get; set; }

        public string apkURL { get; set; }
        public int CurrentAreaItem { get; set; }
        public int test { get; set; }

        public bool sliderNotDragged { get; set; } = false;
        public string CurrentVehicleQRCode { get; set; }
        public bool IsSpecInspecCompleted { get; set; }
        public bool IsAreaInspecCompleted { get; set; }
        public bool IsExportProcess { get; set; } = false;
        public bool IsCngProcess { get; set; } = false;
        public string FunctionalAccess { get; set; }
        public string ScannedVIN { get; set; }
        public bool OnShopDeclared { get; set; }
        public bool ByShopDeclared { get; set; }
        public bool IsInlineRepairMain { get; set; }
        public bool IsPendingInspectionMain { get; set; }
        public bool IsVehicleInspection { get; set; }
        public bool IsDefectSummary { get; set; }
        public bool IsHenkatenManagement { get; set; }
        public bool IsHenkatenCriticalCheckitem { get; set; }
        public bool IsSubAssyLine { get; set; }
        public string InspectedVIN { get; set; }
        public int UserDivId { get; set; }
        public int ApplicableId { get; set; }
        public bool Is_Mobile_NotSynced { get; set; }
        public int UserShopId { get; set; }
        public int SelectedShopId { get; set; }
        public int SelectedDivId { get; set; }
        public string ShiftStartVehicle { get; set; }
        public string ShiftStartSubAssy { get; set; }
        public bool IsAddHenkaten { get; set; }
        public int VehicleScanValidation {  get; set; }
        public bool IsInspectionProcessNotManaged { get; set; }
        public bool IsMarriageProcess { get; set; }
        public bool IsMarriageProcessCompleted { get; set; }
        public List<int> SubAssyPartId { get; set; }
        public string DefectProcessCode { get; set; }
        public int SyncDataExpiryDays { get; set; }
        public DateTime ServerDateTime { get; set; }
        public bool IsSyncPendingConfirmed { get; set; }
        public int syncCount { get; set; }



        public GlobalSettings()
        {
            BaseEndpoint = EndPointURL;
            apkURL = "http://192.168.242.116:83/";           //// http://192.168.242.207:85/VDEM.apk  http://tkm-lakshya.com/ApplicationFileVDEM.apk         TF- http://175.100.151.51:85/VDEM.apk  TKM - http://175.100.151.51:80/VDEM.apk
        }

    }
}
