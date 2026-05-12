using System;

namespace VDEM.Lib.Database
{
    public class TB_M_SPEC_CHECKLIST_MASTER
    {
        public TB_M_SPEC_CHECKLIST_MASTER()
        {

        }

        /// Column Comment...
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

        /// Column Comment...
        private decimal _PK_ID_DEPARTMENT;
        public virtual decimal PK_ID_DEPARTMENT
        {
            get
            {
                return this._PK_ID_DEPARTMENT;
            }
            set
            {
                this._PK_ID_DEPARTMENT = value;
            }
        }


        /// Column Comment...
        private decimal _PK_ID_INSPECTION_LINE;
        public virtual decimal PK_ID_INSPECTION_LINE
        {
            get
            {
                return this._PK_ID_INSPECTION_LINE;
            }
            set
            {
                this._PK_ID_INSPECTION_LINE = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_MODEL_CODE;
        public virtual decimal PK_ID_MODEL_CODE
        {
            get
            {
                return this._PK_ID_MODEL_CODE;
            }
            set
            {
                this._PK_ID_MODEL_CODE = value;
            }
        }

        /// Column Comment...
        private decimal? _PK_ID_VEHICLE_AREA;
        public virtual decimal? PK_ID_VEHICLE_AREA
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

        /// Column Comment...
        private decimal _PK_ID_INSPECTION_METHOD;
        public virtual decimal PK_ID_INSPECTION_METHOD
        {
            get
            {
                return this._PK_ID_INSPECTION_METHOD;
            }
            set
            {
                this._PK_ID_INSPECTION_METHOD = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_INSPECTION_FREQUENCY;
        public virtual decimal PK_ID_INSPECTION_FREQUENCY
        {
            get
            {
                return this._PK_ID_INSPECTION_FREQUENCY;
            }
            set
            {
                this._PK_ID_INSPECTION_FREQUENCY = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_DEFECT_RANK;
        public virtual decimal PK_ID_DEFECT_RANK
        {
            get
            {
                return this._PK_ID_DEFECT_RANK;
            }
            set
            {
                this._PK_ID_DEFECT_RANK = value;
            }
        }

        /// Column Comment...
        private decimal? _PK_ID_DEFECT_PRIORITY;
        public virtual decimal? PK_ID_DEFECT_PRIORITY
        {
            get
            {
                return this._PK_ID_DEFECT_PRIORITY;
            }
            set
            {
                this._PK_ID_DEFECT_PRIORITY = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_DEFECT_RESPONSIBILITY;
        public virtual decimal PK_ID_DEFECT_RESPONSIBILITY
        {
            get
            {
                return this._PK_ID_DEFECT_RESPONSIBILITY;
            }
            set
            {
                this._PK_ID_DEFECT_RESPONSIBILITY = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_VEHICLE_ZONE;
        public virtual decimal PK_ID_VEHICLE_ZONE
        {
            get
            {
                return this._PK_ID_VEHICLE_ZONE;
            }
            set
            {
                this._PK_ID_VEHICLE_ZONE = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_VEHICLE_SYSTEM;
        public virtual decimal PK_ID_VEHICLE_SYSTEM
        {
            get
            {
                return this._PK_ID_VEHICLE_SYSTEM;
            }
            set
            {
                this._PK_ID_VEHICLE_SYSTEM = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_VEHICLE_FUNCTION;
        public virtual decimal PK_ID_VEHICLE_FUNCTION
        {
            get
            {
                return this._PK_ID_VEHICLE_FUNCTION;
            }
            set
            {
                this._PK_ID_VEHICLE_FUNCTION = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_RE_INSPECTION_LOCATION;
        public virtual decimal PK_ID_RE_INSPECTION_LOCATION
        {
            get
            {
                return this._PK_ID_RE_INSPECTION_LOCATION;
            }
            set
            {
                this._PK_ID_RE_INSPECTION_LOCATION = value;
            }
        }

        /// Column Comment...
        private string _SPEC_CHECK_ITEM_NAME;
        public virtual string SPEC_CHECK_ITEM_NAME
        {
            get
            {
                return this._SPEC_CHECK_ITEM_NAME;
            }
            set
            {
                this._SPEC_CHECK_ITEM_NAME = value;
            }
        }

        /// Column Comment...
        private string _CVIS_NO;
        public virtual string CVIS_NO
        {
            get
            {
                return this._CVIS_NO;
            }
            set
            {
                this._CVIS_NO = value;
            }
        }

        /// Column Comment...
        private string _MANUFACTURING_LINE;
        public virtual string MANUFACTURING_LINE
        {
            get
            {
                return this._MANUFACTURING_LINE;
            }
            set
            {
                this._MANUFACTURING_LINE = value;
            }
        }

        /// Column Comment...
        private string _MANUFACTURING_PROCESS;
        public virtual string MANUFACTURING_PROCESS
        {
            get
            {
                return this._MANUFACTURING_PROCESS;
            }
            set
            {
                this._MANUFACTURING_PROCESS = value;
            }
        }

        /// Column Comment...
        private string _MANUFACTURING_PROCESS_CATEGORY;
        public virtual string MANUFACTURING_PROCESS_CATEGORY
        {
            get
            {
                return this._MANUFACTURING_PROCESS_CATEGORY;
            }
            set
            {
                this._MANUFACTURING_PROCESS_CATEGORY = value;
            }
        }

        /// Column Comment...
        private string _TEBA;
        public virtual string TEBA
        {
            get
            {
                return this._TEBA;
            }
            set
            {
                this._TEBA = value;
            }
        }

        /// Column Comment...
        private string _SOURCETYPE;
        public virtual string SOURCETYPE
        {
            get
            {
                return this._SOURCETYPE;
            }
            set
            {
                this._SOURCETYPE = value;
            }
        }
        /// Column Comment...
        private bool? _IS_ACTIVE;
        public virtual bool? IS_ACTIVE
        {
            get
            {
                return this._IS_ACTIVE;
            }
            set
            {
                this._IS_ACTIVE = value;
            }
        }

        /// Column Comment...
        private string _CREATED_BY;
        public virtual string CREATED_BY
        {
            get
            {
                return this._CREATED_BY;
            }
            set
            {
                this._CREATED_BY = value;
            }
        }

        /// Column Comment...
        private DateTime? _CREATED_DATE;
        public virtual DateTime? CREATED_DATE
        {
            get
            {
                return this._CREATED_DATE;
            }
            set
            {
                this._CREATED_DATE = value;
            }
        }

        /// Column Comment...
        private string _UPDATE_BY;
        public virtual string UPDATE_BY
        {
            get
            {
                return this._UPDATE_BY;
            }
            set
            {
                this._UPDATE_BY = value;
            }
        }

        /// Column Comment...
        private DateTime? _UPDATE_DATE;
        public virtual DateTime? UPDATE_DATE
        {
            get
            {
                return this._UPDATE_DATE;
            }
            set
            {
                this._UPDATE_DATE = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_PLANT;
        public virtual decimal PK_ID_PLANT
        {
            get
            {
                return this._PK_ID_PLANT;
            }
            set
            {
                this._PK_ID_PLANT = value;
            }
        }

        

        /// Column Comment...
        private decimal? _PK_ID_AREA_MAIN;
        public virtual decimal? PK_ID_AREA_MAIN
        {
            get
            {
                return this._PK_ID_AREA_MAIN;
            }
            set
            {
                this._PK_ID_AREA_MAIN = value;
            }
        }

        /// Column Comment...
        private string _JKK;
        public virtual string JKK
        {
            get
            {
                return this._JKK;
            }
            set
            {
                this._JKK = value;
            }
        }

        /// Column Comment...
        private string _WISNO;
        public virtual string WISNO
        {
            get
            {
                return this._WISNO;
            }
            set
            {
                this._WISNO = value;
            }
        }

        /// Column Comment...
        private string _REMARKS;
        public virtual string REMARKS
        {
            get
            {
                return this._REMARKS;
            }
            set
            {
                this._REMARKS = value;
            }
        }

        private bool _GALC_FLAG;
        public virtual bool GALC_FLAG
        {
            get
            {
                return this._GALC_FLAG;
            }
            set
            {
                this._GALC_FLAG = value;
            }
        }

        private string _GALC_STD_FIELD;
        public virtual string GALC_STD_FIELD
        {
            get
            {
                return this._GALC_STD_FIELD;
            }
            set
            {
                this._GALC_STD_FIELD = value;
            }
        }

        private bool _GALC_IS_MULTIPLE;
        public virtual bool GALC_IS_MULTIPLE
        {
            get
            {
                return this._GALC_IS_MULTIPLE;
            }
            set
            {
                this._GALC_IS_MULTIPLE = value;
            }
        }

        private bool _PART_SCAN_FLAG;
        public virtual bool PART_SCAN_FLAG
        {
            get
            {
                return this._PART_SCAN_FLAG;
            }
            set
            {
                this._PART_SCAN_FLAG = value;
            }
        }

        /// Column Comment...
        private decimal? _PK_ID_SPEC_ELEMENT;
        public virtual decimal? PK_ID_SPEC_ELEMENT
        {
            get
            {
                return this._PK_ID_SPEC_ELEMENT;
            }
            set
            {
                this._PK_ID_SPEC_ELEMENT = value;
            }
        }
        /// Column Comment...
        private decimal _PK_ID_DIVISION;
        public virtual decimal PK_ID_DIVISION
        {
            get
            {
                return this._PK_ID_DIVISION;
            }
            set
            {
                this._PK_ID_DIVISION = value;
            }
        }

        /// Column Comment...
        private decimal? _PK_ID_MANUFACTURING_PROCESS_CATEGORY;
        public virtual decimal? PK_ID_MANUFACTURING_PROCESS_CATEGORY
        {
            get
            {
                return this._PK_ID_MANUFACTURING_PROCESS_CATEGORY;
            }
            set
            {
                this._PK_ID_MANUFACTURING_PROCESS_CATEGORY = value;
            }
        }
        /// Column Comment...
        private bool? _IS_VHMS;
        public virtual bool? IS_VHMS
        {
            get
            {
                return this._IS_VHMS;
            }
            set
            {
                this._IS_VHMS = value;
            }
        }

    }
}
