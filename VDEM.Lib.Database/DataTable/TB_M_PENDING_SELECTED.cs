using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{ 
    public class TB_M_PENDING_SELECTED
    {
        public TB_M_PENDING_SELECTED()
        {



        }
        private decimal _PK_ID;

        public virtual decimal PK_ID
        {
            get
            {
                return this._PK_ID;
            }
            set
            {
                this._PK_ID = value;
            }
        }
        private string _INSPECTION_CHECK_ITEM;
        public virtual string INSPECTION_CHECK_ITEM
        {
            get
            {
                return this._INSPECTION_CHECK_ITEM;
            }
            set
            {
                this._INSPECTION_CHECK_ITEM = value;
            }
        }
        private string _VEHICLE_AREA;
        public virtual string VEHICLE_AREA
        {
            get
            {
                return this._VEHICLE_AREA;
            }
            set
            {
                this._VEHICLE_AREA = value;
            }
        }

        private string _PROCESS_NAME;
        public virtual string PROCESS_NAME
        {
            get
            {
                return this._PROCESS_NAME;
            }
            set
            {
                this._PROCESS_NAME = value;
            }
        }

        private string _PROCESS_CODE;
        public virtual string PROCESS_CODE
        {
            get
            {
                return this._PROCESS_CODE;
            }
            set
            {
                this._PROCESS_CODE = value;
            }
        }

        private int _IS_MANDATORY;
        public virtual int IS_MANDATORY
        {
            get
            {
                return this._IS_MANDATORY;
            }
            set
            {
                this._IS_MANDATORY = value;
            }
        }

        private string _REASON;
        public virtual string REASON
        {
            get
            {
                return this._REASON;
            }
            set
            {
                this._REASON = value;
            }
        }


        private string _BODY_NO;
        public virtual string BODY_NO
        {
            get
            {
                return this._BODY_NO;
            }
            set
            {
                this._BODY_NO = value;
            }
        }

        private string _VIN_NO;
        public virtual string VIN_NO
        {
            get
            {
                return this._VIN_NO;
            }
            set
            {
                this._VIN_NO = value;
            }
        }

        private decimal _PK_ID_VEHICLE_AREA;
        public virtual decimal PK_ID_VEHICLE_AREA
        {
            get
            {
                return this._PK_ID_VEHICLE_AREA;
            }
            set
            {
                this._PK_ID_VEHICLE_AREA = value;
            }
        }

        private decimal _PK_ID_SPEC_CHECK_ITEM;
        public virtual decimal PK_ID_SPEC_CHECK_ITEM
        {
            get
            {
                return this._PK_ID_SPEC_CHECK_ITEM;
            }
            set
            {
                this._PK_ID_SPEC_CHECK_ITEM = value;
            }
        }
        private decimal _PK_ID_PROCESS;
        public virtual decimal PK_ID_PROCESS
        {
            get
            {
                return this._PK_ID_PROCESS;
            }
            set
            {
                this._PK_ID_PROCESS = value;
            }
        }
        private double _PK_VEH_DEFECT_H;
        public virtual double PK_ID_VEH_DEFECT_H
        {
            get
            {
                return this._PK_VEH_DEFECT_H;
            }
            set
            {
                this._PK_VEH_DEFECT_H = value;
            }
        }

        private string _SUB_ASSEMBLY_PART_NUMBER;
        public virtual string SUB_ASSEMBLY_PART_NUMBER
        {
            get
            {
                return this._SUB_ASSEMBLY_PART_NUMBER;
            }
            set
            {
                this._SUB_ASSEMBLY_PART_NUMBER = value;
            }
        }
       

        private decimal _PK_ID_INSPECTION_CHECK_ITEM;
        public virtual decimal PK_ID_INSPECTION_CHECK_ITEM
        {
            get
            {
                return this._PK_ID_INSPECTION_CHECK_ITEM;
            }
            set
            {
                this._PK_ID_INSPECTION_CHECK_ITEM = value;
            }
        }
        private decimal _PK_ID_SPEC_CHECK_ITEM_MAP;
        public virtual decimal PK_ID_SPEC_CHECK_ITEM_MAP
        {
            get
            {
                return this._PK_ID_SPEC_CHECK_ITEM_MAP;
            }
            set
            {
                this._PK_ID_SPEC_CHECK_ITEM_MAP = value;
            }
        }

        private decimal _DECLARATION_TYPE;
        public virtual decimal DECLARATION_TYPE
        {
            get
            {
                return this._DECLARATION_TYPE;
            }
            set
            {
                this._DECLARATION_TYPE = value;
            }
        }
        private decimal _PK_ID_PROBLEM_SRC;
        public virtual decimal PK_ID_PROBLEM_SRC
        {
            get
            {
                return this._PK_ID_PROBLEM_SRC;
            }
            set
            {
                this._PK_ID_PROBLEM_SRC = value;
            }
        }
       
        private string _PK_ID_ABNORMAL_CONDITIONS;
        public virtual string PK_ID_ABNORMAL_CONDITIONS
        {
            get { return this._PK_ID_ABNORMAL_CONDITIONS; }
            set { this._PK_ID_ABNORMAL_CONDITIONS = value; }
        }
        private decimal _SPEC_FAMILY_DEFECT;
        public virtual decimal SPEC_FAMILY_DEFECT
        {
            get { return this._SPEC_FAMILY_DEFECT; }
            set { this._SPEC_FAMILY_DEFECT = value; }
        }

        private decimal _PK_ID_SUBPART;
        public virtual decimal PK_ID_SUBPART
        {
            get { return this._PK_ID_SUBPART; }
            set { this._PK_ID_SUBPART = value; }
        }  
        private decimal _PK_ID_SUBASSEMBLY;
        public virtual decimal PK_ID_SUBASSEMBLY
        {
            get { return this._PK_ID_SUBASSEMBLY; }
            set { this._PK_ID_SUBASSEMBLY = value; }
        }

        private string _PHOTO_PATH;
        public virtual string PHOTO_PATH
        {
            get { return this._PHOTO_PATH; }
            set { this._PHOTO_PATH = value; }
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
    }
}
