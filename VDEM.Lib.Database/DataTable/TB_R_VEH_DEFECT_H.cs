using System;

namespace VDEM.Lib.Database
{
    public class TB_R_VEH_DEFECT_H
    {
        public TB_R_VEH_DEFECT_H()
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
        private decimal _PK_ID_CHEKITEM_GR_ABR_CON;
        public virtual decimal PK_ID_CHEKITEM_GR_ABR_CON
        {
            get
            {
                return this._PK_ID_CHEKITEM_GR_ABR_CON;
            }
            set
            {
                this._PK_ID_CHEKITEM_GR_ABR_CON = value;
            }
        }


        /// Column Comment...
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

        /// Column Comment...
        private decimal _PK_ID_SELECTED_SPEC_CON;
        public virtual decimal PK_ID_SELECTED_SPEC_CON
        {
            get
            {
                return this._PK_ID_SELECTED_SPEC_CON;
            }
            set
            {
                this._PK_ID_SELECTED_SPEC_CON = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_VEHICLE;
        public virtual decimal PK_ID_VEHICLE
        {
            get
            {
                return this._PK_ID_VEHICLE;
            }
            set
            {
                this._PK_ID_VEHICLE = value;
            }
        }

        /// Column Comment...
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

        /// Column Comment...
        private string _DEFECT_NO;
        public virtual string DEFECT_NO
        {
            get
            {
                return this._DEFECT_NO;
            }
            set
            {
                this._DEFECT_NO = value;
            }
        }

        /// Column Comment...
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

        /// Column Comment...
        private decimal _DEFECT_SOURCE;
        public virtual decimal DEFECT_SOURCE
        {
            get
            {
                return this._DEFECT_SOURCE;
            }
            set
            {
                this._DEFECT_SOURCE = value;
            }
        }

        /// Column Comment...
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

        /// Column Comment...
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

        /// Column Comment...
        private string _ABNORMILITY_CONDITION;
        public virtual string ABNORMILITY_CONDITION
        {
            get
            {
                return this._ABNORMILITY_CONDITION;
            }
            set
            {
                this._ABNORMILITY_CONDITION = value;
            }
        }

        /// Column Comment...
        private string _ACTUAL_VALUE;
        public virtual string ACTUAL_VALUE
        {
            get
            {
                return this._ACTUAL_VALUE;
            }
            set
            {
                this._ACTUAL_VALUE = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_PHOTO_PATH;
        public virtual string DEFECT_PHOTO_PATH
        {
            get
            {
                return this._DEFECT_PHOTO_PATH;
            }
            set
            {
                this._DEFECT_PHOTO_PATH = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_RANK;
        public virtual string DEFECT_RANK
        {
            get
            {
                return this._DEFECT_RANK;
            }
            set
            {
                this._DEFECT_RANK = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_PROIRITY;
        public virtual string DEFECT_PROIRITY
        {
            get
            {
                return this._DEFECT_PROIRITY;
            }
            set
            {
                this._DEFECT_PROIRITY = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_RESP_SHOP;
        public virtual string DEFECT_RESP_SHOP
        {
            get
            {
                return this._DEFECT_RESP_SHOP;
            }
            set
            {
                this._DEFECT_RESP_SHOP = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_CATAGORY;
        public virtual string DEFECT_CATAGORY
        {
            get
            {
                return this._DEFECT_CATAGORY;
            }
            set
            {
                this._DEFECT_CATAGORY = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_DESCRIPTION;
        public virtual string DEFECT_DESCRIPTION
        {
            get
            {
                return this._DEFECT_DESCRIPTION;
            }
            set
            {
                this._DEFECT_DESCRIPTION = value;
            }
        }

        /// Column Comment...
        private string _INSPECTION_DEPT;
        public virtual string INSPECTION_DEPT
        {
            get
            {
                return this._INSPECTION_DEPT;
            }
            set
            {
                this._INSPECTION_DEPT = value;
            }
        }

        /// Column Comment...
        private string _PROCESS_CD;
        public virtual string PROCESS_CD
        {
            get
            {
                return this._PROCESS_CD;
            }
            set
            {
                this._PROCESS_CD = value;
            }
        }

        /// Column Comment...
        private bool? _IS_CLOSED;
        public virtual bool? IS_CLOSED
        {
            get
            {
                return this._IS_CLOSED;
            }
            set
            {
                this._IS_CLOSED = value;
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
        private decimal _PK_ID_AREA;
        public virtual decimal PK_ID_AREA
        {
            get
            {
                return this._PK_ID_AREA;
            }
            set
            {
                this._PK_ID_AREA = value;
            }
        }

        /// Column Comment...
        private decimal _VEHICLE_ENTRY;
        public virtual decimal VEHICLE_ENTRY
        {
            get
            {
                return this._VEHICLE_ENTRY;
            }
            set
            {
                this._VEHICLE_ENTRY = value;
            }
        }

        /// Column Comment...
        private bool? _IS_REOCCURED;
        public virtual bool? IS_REOCCURED
        {
            get
            {
                return this._IS_REOCCURED;
            }
            set
            {
                this._IS_REOCCURED = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_REASON;
        public virtual decimal PK_ID_REASON
        {
            get
            {
                return this._PK_ID_REASON;
            }
            set
            {
                this._PK_ID_REASON = value;
            }
        }

        /// Column Comment...
        private string _VEHICLE_ZONE;
        public virtual string VEHICLE_ZONE
        {
            get
            {
                return this._VEHICLE_ZONE;
            }
            set
            {
                this._VEHICLE_ZONE = value;
            }
        }

        /// Column Comment...
        private decimal _SL_NO;
        public virtual decimal SL_NO
        {
            get
            {
                return this._SL_NO;
            }
            set
            {
                this._SL_NO = value;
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
        private decimal _PK_ID_DEFECT_PROIRITY;
        public virtual decimal PK_ID_DEFECT_PROIRITY
        {
            get
            {
                return this._PK_ID_DEFECT_PROIRITY;
            }
            set
            {
                this._PK_ID_DEFECT_PROIRITY = value;
            }
        }
        /// Column Comment...
        private decimal _PK_ID_DEFECT_RESP_SHOP;
        public virtual decimal PK_ID_DEFECT_RESP_SHOP
        {
            get
            {
                return this._PK_ID_DEFECT_RESP_SHOP;
            }
            set
            {
                this._PK_ID_DEFECT_RESP_SHOP = value;
            }
        }
        /// Column Comment...
        private decimal _PK_ID_DEFECT_CATAGORY;
        public virtual decimal PK_ID_DEFECT_CATAGORY
        {
            get
            {
                return this._PK_ID_DEFECT_CATAGORY;
            }
            set
            {
                this._PK_ID_DEFECT_CATAGORY = value;
            }
        }
        /// Column Comment...
        private decimal _PK_ID_INSPECTION_DEPT;
        public virtual decimal PK_ID_INSPECTION_DEPT
        {
            get
            {
                return this._PK_ID_INSPECTION_DEPT;
            }
            set
            {
                this._PK_ID_INSPECTION_DEPT = value;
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
        private decimal _PK_ID_CONDITION;
        public virtual decimal PK_ID_CONDITION
        {
            get
            {
                return this._PK_ID_CONDITION;
            }
            set
            {
                this._PK_ID_CONDITION = value;
            }
        }
        /// Column Comment...
        private decimal _PK_ID_CHECKITEM;
        public virtual decimal PK_ID_CHECKITEM
        {
            get
            {
                return this._PK_ID_CHECKITEM;
            }
            set
            {
                this._PK_ID_CHECKITEM = value;
            }
        }
        /// Column Comment...
        private string _TEMP_DEFECT_NO;
        public virtual string TEMP_DEFECT_NO
        {
            get
            {
                return this._TEMP_DEFECT_NO;
            }
            set
            {
                this._TEMP_DEFECT_NO = value;
            }
        }

        private decimal _PK_ID_DEFECT_RESP_LINE;
        public virtual decimal PK_ID_DEFECT_RESP_LINE
        {
            get
            {
                return this._PK_ID_DEFECT_RESP_LINE;
            }
            set
            {
                this._PK_ID_DEFECT_RESP_LINE = value;
            }
        }
        private decimal _PK_ID_DEFECT_RESP_PROCESS;
        public virtual decimal PK_ID_DEFECT_RESP_PROCESS
        {
            get
            {
                return this._PK_ID_DEFECT_RESP_PROCESS;
            }
            set
            {
                this._PK_ID_DEFECT_RESP_PROCESS = value;
            }
        }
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
        private bool _IS_INLINE_DEFECT;
        public virtual bool IS_INLINE_DEFECT
        {
            get
            {
                return this._IS_INLINE_DEFECT;
            }
            set
            {
                this._IS_INLINE_DEFECT = value;
            }
        }
        private decimal _PK_ID_DEFECT_REF;
        public virtual decimal PK_ID_DEFECT_REF
        {
            get
            {
                return this._PK_ID_DEFECT_REF;
            }
            set
            {
                this._PK_ID_DEFECT_REF = value;
            }
        }

        private decimal _PK_ID_SUBASSEMBLY;
        public virtual decimal PK_ID_SUBASSEMBLY
        {
            get
            {
                return this._PK_ID_SUBASSEMBLY;
            }
            set
            {
                this._PK_ID_SUBASSEMBLY = value;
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

        private decimal _PK_ID_HENKATEN;
        public virtual decimal PK_ID_HENKATEN
        {
            get
            {
                return this._PK_ID_HENKATEN;
            }
            set
            {
                this._PK_ID_HENKATEN = value;
            }
        }
        private decimal _PK_ID_SUB_ASSY_PART;
        public virtual decimal PK_ID_SUB_ASSY_PART
        {
            get
            {
                return this._PK_ID_SUB_ASSY_PART;
            }
            set
            {
                this._PK_ID_SUB_ASSY_PART = value;
            }
        }
        private string _QHOLD_NO;
        public virtual string QHOLD_NO
        {
            get
            {
                return this._QHOLD_NO;
            }
            set
            {
                this._QHOLD_NO = value;
            }
        }
        
         private decimal? _PK_ID_QHOLD_NO;
        public virtual decimal? PK_ID_QHOLD_NO
        {
            get
            {
                return this._PK_ID_QHOLD_NO;
            }
            set
            {
                this._PK_ID_QHOLD_NO = value;
            }
        }
        
    }


    public class TB_R_FAMILY_VEH_DEFECT_H
    {
        public TB_R_FAMILY_VEH_DEFECT_H()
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

        /// Column Comment...
        private decimal _PK_ID_SELECTED_SPEC_CON;
        public virtual decimal PK_ID_SELECTED_SPEC_CON
        {
            get
            {
                return this._PK_ID_SELECTED_SPEC_CON;
            }
            set
            {
                this._PK_ID_SELECTED_SPEC_CON = value;
            }
        }

        /// Column Comment...
        private decimal? _PK_ID_VEHICLE;
        public virtual decimal? PK_ID_VEHICLE
        {
            get
            {
                return this._PK_ID_VEHICLE;
            }
            set
            {
                this._PK_ID_VEHICLE = value;
            }
        }

        /// Column Comment...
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

        /// Column Comment...
        private string _DEFECT_NO;
        public virtual string DEFECT_NO
        {
            get
            {
                return this._DEFECT_NO;
            }
            set
            {
                this._DEFECT_NO = value;
            }
        }

        /// Column Comment...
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

        /// Column Comment...
        private decimal _DEFECT_SOURCE;
        public virtual decimal DEFECT_SOURCE
        {
            get
            {
                return this._DEFECT_SOURCE;
            }
            set
            {
                this._DEFECT_SOURCE = value;
            }
        }

        /// Column Comment...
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

        /// Column Comment...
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

        /// Column Comment...
        private string _ABNORMALITY_CONDITION;
        public virtual string ABNORMALITY_CONDITION
        {
            get
            {
                return this._ABNORMALITY_CONDITION;
            }
            set
            {
                this._ABNORMALITY_CONDITION = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_DESCRIPTION;
        public virtual string DEFECT_DESCRIPTION
        {
            get
            {
                return this._DEFECT_DESCRIPTION;
            }
            set
            {
                this._DEFECT_DESCRIPTION = value;
            }
        }

        /// Column Comment...
        private bool? _IS_CLOSED;
        public virtual bool? IS_CLOSED
        {
            get
            {
                return this._IS_CLOSED;
            }
            set
            {
                this._IS_CLOSED = value;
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
        private decimal _VEHICLE_ENTRY;
        public virtual decimal VEHICLE_ENTRY
        {
            get
            {
                return this._VEHICLE_ENTRY;
            }
            set
            {
                this._VEHICLE_ENTRY = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_CHECKITEM;
        public virtual decimal PK_ID_CHECKITEM
        {
            get
            {
                return this._PK_ID_CHECKITEM;
            }
            set
            {
                this._PK_ID_CHECKITEM = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_CONDITION;
        public virtual decimal PK_ID_CONDITION
        {
            get
            {
                return this._PK_ID_CONDITION;
            }
            set
            {
                this._PK_ID_CONDITION = value;
            }
        }

        /// Column Comment...
        private string _FAMILY_NAME;
        public virtual string FAMILY_NAME
        {
            get
            {
                return this._FAMILY_NAME;
            }
            set
            {
                this._FAMILY_NAME = value;
            }
        }

        private bool? _IS_BASE_VALUE;
        public virtual bool? IS_BASE_VALUE
        {
            get
            {
                return this._IS_BASE_VALUE;
            }
            set
            {
                this._IS_BASE_VALUE = value;
            }
        }

        /// Column Comment...
        private string _PROCESS_CD;
        public virtual string PROCESS_CD
        {
            get
            {
                return this._PROCESS_CD;
            }
            set
            {
                this._PROCESS_CD = value;
            }
        }

        private string _STD_BASE_VALUE;
        public virtual string STD_BASE_VALUE
        {
            get
            {
                return this._STD_BASE_VALUE;
            }
            set
            {
                this._STD_BASE_VALUE = value;
            }
        }

        private string _DEFECT_STATUS;
        public virtual string DEFECT_STATUS
        {
            get
            {
                return this._DEFECT_STATUS;
            }
            set
            {
                this._DEFECT_STATUS = value;
            }
        }
        /// Column Comment...
        private decimal _PK_ID_SUBASSEMBLY;
        public virtual decimal PK_ID_SUBASSEMBLY
        {
            get
            {
                return this._PK_ID_SUBASSEMBLY;
            }
            set
            {
                this._PK_ID_SUBASSEMBLY = value;
            }
        }

        ///// Column Comment...
        //private decimal _PK_ID_QHOLD_NO;
        //public virtual decimal PK_ID_QHOLD_NO
        //{
        //    get
        //    {
        //        return this._PK_ID_QHOLD_NO;
        //    }
        //    set
        //    {
        //        this._PK_ID_QHOLD_NO = value;
        //    }
        //}

    }
}
