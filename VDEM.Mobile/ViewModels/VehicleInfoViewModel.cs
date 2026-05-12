using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using VDEM.Mobile.Views;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class VehicleInfoViewModel : ViewModelBase
    {
        #region Properties
        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private string _vehicleID = "Vehicle ID: ";
        public string VehicleID
        {
            get { return _vehicleID; }
            set { SetProperty(ref _vehicleID, value); }
        }

        private string _vehicleBodyNo = "Body No.: ";
        public string VehicleBodyNo
        {
            get { return _vehicleBodyNo; }
            set { SetProperty(ref _vehicleBodyNo, value); }
        }

        private string _suffixCode;
        public string SuffixCode
        {
            get { return _suffixCode; }
            set { SetProperty(ref _suffixCode, value); }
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

        private string _colorCode;
        public string ColorCode
        {
            get { return _colorCode; }
            set { SetProperty(ref _colorCode, value); }
        }

        private string _vehicleEngine;
        public string VehicleEngine
        {
            get { return _vehicleEngine; }
            set { SetProperty(ref _vehicleEngine, value); }
        }

        private string _vehicleGrade;
        public string VehicleGrade
        {
            get { return _vehicleGrade; }
            set { _vehicleGrade = value; }
        }

        private string _shiftName;
        public string ShiftName
        {
            get { return _shiftName; }
            set { _shiftName = value; }
        }

        public DateTime _date = DateTime.Now;
        public DateTime Date
        {
            get { return _date; }
        }

        #endregion
        #region Commands

        public ICommand CancelCommand { get; }
        #endregion
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="navigationService"></param>
        public VehicleInfoViewModel(INavigationService navigationService) : base(navigationService)
        {
            CancelCommand = new Command(OnCancel);
            VehicleID = GlobalSettings.Instance.GlobalVehicleID;
            VehicleBodyNo = GlobalSettings.Instance.GlobalVehicleBodyNo;
            if (string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalManualCode) || GlobalSettings.Instance.GlobalManualCode.Trim() == "#")
            {
                SuffixCode = GlobalSettings.Instance.GlobalVehicleSuffix;
            }
            else
            {
                SuffixCode = GlobalSettings.Instance.GlobalVehicleSuffix + GlobalSettings.Instance.GlobalManualCode;
            }
            VehicleVIN = GlobalSettings.Instance.GlobalVehicleVIN;
            ColorCode = GlobalSettings.Instance.GlobalVehicleColorCode;
            VehicleEngine += GlobalSettings.Instance.GlobalVehicleEngine;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            UserID = GlobalSettings.Instance.GlobalUserID;
        }

        #region Mehtods
        /// <summary>
        /// On click of cancel button
        /// </summary>
        public void OnCancel()
        {
            try
            {
                GlobalSettings.Instance.isVehicleInfo = false;
                if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                {
                    NavigationService.NavigateAsync("../DefectSummaryPage");
                }
                else if(GlobalSettings.Instance.IsHenkatenManagement || GlobalSettings.Instance.FunctionalAccess == "Henkaten Management")
                {
                    NavigationService.NavigateAsync("HenkatenListPage");
                }
                else
                {
                    if (GlobalSettings.Instance.IsPendingInspectionMain)
                    {
                        NavigationService.NavigateAsync("PendingSummaryPage");
                    }
                    else if(GlobalSettings.Instance.IsVehicleInspection)
                    {
                        NavigationService.NavigateAsync("ProcessSelectionPage");
                    }
                    else if (GlobalSettings.Instance.IsDefectSummary)
                    {
                        NavigationService.NavigateAsync("DefectSummaryPage");
                    }
                    else
                    {
                        NavigationService.NavigateAsync("../VehicleInspectionSummaryPage");
                    }
                    

                }
                
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Info: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        #endregion
    }
}
