using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using VDEM.Mobile.ViewModels;

namespace VDEM.Mobile.Models
{
    public class PendingSummaryModel : BindableBase
    {
        private string _INSPECTION_CHECK_ITEM;
        public string INSPECTION_CHECK_ITEM
        {
            get { return _INSPECTION_CHECK_ITEM; }
            set { SetProperty(ref _INSPECTION_CHECK_ITEM, value); }
        }

        private string _VEHICLE_AREA;
        public string VEHICLE_AREA
        {
            get { return _VEHICLE_AREA; }
            set { SetProperty(ref _VEHICLE_AREA, value); }
        }


        private string _PROCESS_NAME;
        public string PROCESS_NAME
        {
            get { return _PROCESS_NAME; }
            set { SetProperty(ref _PROCESS_NAME, value); }
        }
        private string _PROCESS_CODE;
        public string PROCESS_CODE
        {
            get { return _PROCESS_CODE; }
            set { SetProperty(ref _PROCESS_CODE, value); }
        }
        private int _IS_MANDATORY;
        public int IS_MANDATORY
        {
            get { return _IS_MANDATORY; }
            set { SetProperty(ref _IS_MANDATORY, value); }
        }
        public bool IsMandatoryVisible => IS_MANDATORY == 0;
        private string _REASON;
        public string REASON
        {
            get { return _REASON; }
            set { SetProperty(ref _REASON, value); }
        } 
        
        private string _BODY_NO;
        public string BODY_NO
        {
            get { return _BODY_NO; }
            set { SetProperty(ref _BODY_NO, value); }
        }
        
        private string _VIN_NO;
        public string VIN_NO
        {
            get { return _VIN_NO; }
            set { SetProperty(ref _VIN_NO, value); }
        }
       
        private decimal _PK_ID_VEHICLE_AREA;
        public decimal PK_ID_VEHICLE_AREA
        {
            get { return _PK_ID_VEHICLE_AREA; }
            set { SetProperty(ref _PK_ID_VEHICLE_AREA, value); }
        }
        private decimal _PK_ID_INSPECTION_CHECK_ITEM;
        public decimal PK_ID_INSPECTION_CHECK_ITEM
        {
            get { return _PK_ID_INSPECTION_CHECK_ITEM; }
            set { SetProperty(ref _PK_ID_INSPECTION_CHECK_ITEM, value); }
        } 
        private decimal _PK_ID_SPEC_CHECK_ITEM_MAP;
        public decimal PK_ID_SPEC_CHECK_ITEM_MAP
        {
            get { return _PK_ID_SPEC_CHECK_ITEM_MAP; }
            set { SetProperty(ref _PK_ID_SPEC_CHECK_ITEM_MAP, value); }
        }
        private decimal _DECLARATION_TYPE;
        public decimal DECLARATION_TYPE
        {
            get { return _DECLARATION_TYPE; }
            set { SetProperty(ref _DECLARATION_TYPE, value); }
        } 
        private decimal _PK_ID_PROBLEM_SRC;
        public decimal PK_ID_PROBLEM_SRC
        {
            get { return _PK_ID_PROBLEM_SRC; }
            set { SetProperty(ref _PK_ID_PROBLEM_SRC, value); }
        } 
        
        private decimal _PK_ID_SPEC_CHECK_ITEM;
        public decimal PK_ID_SPEC_CHECK_ITEM
        {
            get { return _PK_ID_SPEC_CHECK_ITEM; }
            set { SetProperty(ref _PK_ID_SPEC_CHECK_ITEM, value); }
        }
         private decimal _PK_ID_PROCESS;
        public decimal PK_ID_PROCESS
        { 
            get { return _PK_ID_PROCESS; }
            set { SetProperty(ref _PK_ID_PROCESS, value); }
        }
         private double _PK_ID_VEH_DEFECT_H;
        public double PK_ID_VEH_DEFECT_H
        { 
            get { return _PK_ID_VEH_DEFECT_H; }
            set { SetProperty(ref _PK_ID_VEH_DEFECT_H, value); }
        }
        private string _SUB_ASSEMBLY_PART_NUMBER;
        public string SUB_ASSEMBLY_PART_NUMBER
        {
            get { return _SUB_ASSEMBLY_PART_NUMBER; }
            set { SetProperty(ref _SUB_ASSEMBLY_PART_NUMBER, value); }
        }

        private string _PK_ID_ABNORMAL_CONDITIONS;
        public string PK_ID_ABNORMAL_CONDITIONS
        {
            get { return _PK_ID_ABNORMAL_CONDITIONS ; }
            set { SetProperty(ref _PK_ID_ABNORMAL_CONDITIONS, value); }
        } 
        private decimal _SPEC_FAMILY_DEFECT;
        public decimal SPEC_FAMILY_DEFECT
        {
            get { return _SPEC_FAMILY_DEFECT; }
            set { SetProperty(ref _SPEC_FAMILY_DEFECT, value); }
        }
        
        private decimal _PK_ID_SUBPART;
        public decimal PK_ID_SUBPART
        {
            get { return _PK_ID_SUBPART; }
            set { SetProperty(ref _PK_ID_SUBPART, value); }
        } 
        private decimal _PK_ID_SUBASSEMBLY;
        public decimal PK_ID_SUBASSEMBLY
        {
            get { return _PK_ID_SUBASSEMBLY; }
            set { SetProperty(ref _PK_ID_SUBASSEMBLY, value); }
        } 
        private string _PHOTO_PATH;
        public string PHOTO_PATH
        {
            get { return _PHOTO_PATH; }
            set { SetProperty(ref _PHOTO_PATH, value); }
        }
        private int _APPLICABLE_SCHEDULE_ID;
        public virtual int APPLICABLE_SCHEDULE_ID
        {
            get { return this._APPLICABLE_SCHEDULE_ID; }
            set { this._APPLICABLE_SCHEDULE_ID = value; }
        }

        private bool _IS_MOBILE_SYNC_APPLICABLE;
        public virtual bool IS_MOBILE_SYNC_APPLICABLE
        {
            get { return this._IS_MOBILE_SYNC_APPLICABLE; }
            set { this._IS_MOBILE_SYNC_APPLICABLE = value; }
        }

        private decimal _SCHEDULE_YEAR;
        public virtual decimal SCHEDULE_YEAR
        {
            get { return this._SCHEDULE_YEAR; }
            set { this._SCHEDULE_YEAR = value; }
        }
        private string _SCHEDULE_SEQUENCE;
        public virtual string SCHEDULE_SEQUENCE
        {
            get { return this._SCHEDULE_SEQUENCE; }
            set { this._SCHEDULE_SEQUENCE = value; }
        }
        public string Description
        {
            get
            {
                string availableValue;

                if (DECLARATION_TYPE == 11 && !string.IsNullOrWhiteSpace(SUB_ASSEMBLY_PART_NUMBER))
                {
                    availableValue = SUB_ASSEMBLY_PART_NUMBER;
                }
                else
                {
                    availableValue = !string.IsNullOrWhiteSpace(INSPECTION_CHECK_ITEM) ? INSPECTION_CHECK_ITEM :
                                     !string.IsNullOrWhiteSpace(VEHICLE_AREA) ? VEHICLE_AREA :
                                     !string.IsNullOrWhiteSpace(PROCESS_NAME) ? PROCESS_NAME :
                                     SUB_ASSEMBLY_PART_NUMBER;
                }

                return $"{availableValue} - {REASON}";
            }
        }




    }
}
