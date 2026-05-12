using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;

namespace VDEM.Mobile.Models
{
    public class DefectSummaryModel : BindableBase
    {
        private string _body_No;
        public string Body_No
        {
            get { return _body_No; }
            set { SetProperty(ref _body_No, value); }
        }
        private string _VIN_NO;
        public string VIN_NO
        {
            get { return _VIN_NO; }
            set { SetProperty(ref _VIN_NO, value); }
        }
        private double _PK_ID_VEH_DEFECT_H;
        public double PK_ID_VEH_DEFECT_H
        {
            get { return _PK_ID_VEH_DEFECT_H; }
            set { SetProperty(ref _PK_ID_VEH_DEFECT_H, value); }
        }
        private double _PK_ID_VEHICLE;
        public double PK_ID_VEHICLE
        {
            get { return _PK_ID_VEHICLE; }
            set { SetProperty(ref _PK_ID_VEHICLE, value); }
        }

        private string _defect_Description;
        public string Defect_Description
        {
            get { return _defect_Description; }
            set { SetProperty(ref _defect_Description, value); }
        }
        private bool _isPriorityImageVisible;
        public bool IsPriorityImageVisible
        {
            get { return _isPriorityImageVisible; }
            set { SetProperty(ref _isPriorityImageVisible, value); }
        }
        private bool _isVehicleInQI;
        public bool IsVehicleInQI
        {
            get { return _isVehicleInQI; }
            set { SetProperty(ref _isVehicleInQI, value); }
        }

        private ImageSource _priority_Image;
        public ImageSource Priority_Image
        {
            get { return _priority_Image; }
            set { SetProperty(ref _priority_Image, value); }
        }
        private double _PK_ID_SUBASSEMBLY;
        public double PK_ID_SUBASSEMBLY
        {
            get { return _PK_ID_SUBASSEMBLY; }
            set { SetProperty(ref _PK_ID_SUBASSEMBLY, value); }
        }
        private string _sub_assy_part_number;
        public string SUB_ASSEMBLY_PART_NUMBER
        {
            get { return _sub_assy_part_number; }
            set { SetProperty(ref _sub_assy_part_number, value); }
        }
        private string _DEFECT_RANK_NAME;
        public string DEFECT_RANK_NAME
        {
            get { return _DEFECT_RANK_NAME; }
            set { SetProperty(ref _DEFECT_RANK_NAME, value); }
        }
    }
}
