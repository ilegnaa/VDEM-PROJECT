using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_R_VEH_DEFECT_H
    {
        public TB_R_VEH_DEFECT_H() { }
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
        private int _DEFECT_PROIRITY;
        public virtual int DEFECT_PROIRITY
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
        private int _REASON_PK_ID;
        public virtual int REASON_PK_ID
        {
            get
            {
                return this._REASON_PK_ID;
            }
            set
            {
                this._REASON_PK_ID = value;
            }
        }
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
        private bool _IS_CLOSED;
        public virtual bool IS_CLOSED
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
        private DateTime _CREATED_DATE;
        public virtual DateTime CREATED_DATE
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
        private DateTime _UPDATE_DATE;
        public virtual DateTime UPDATE_DATE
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

        private decimal _PK_ID_ZONE;
        public virtual decimal PK_ID_ZONE
        {
            get
            {
                return this._PK_ID_ZONE;
            }
            set
            {
                this._PK_ID_ZONE = value;
            }
        }
        private byte[] _DEFECT_IMAGE_IN_BYTE;
        public virtual byte[] DEFECT_IMAGE_IN_BYTE
        {
            get
            {
                return this._DEFECT_IMAGE_IN_BYTE;
            }
            set
            {
                this._DEFECT_IMAGE_IN_BYTE = value;
            }
        }

        private bool _IS_CHECKITEM_DEFECT;
        public virtual bool IS_CHECKITEM_DEFECT
        {
            get
            {
                return this._IS_CHECKITEM_DEFECT;
            }
            set
            {
                this._IS_CHECKITEM_DEFECT = value;
            }
        }

        private byte[] _CHECKDEFECT_IMAGE_IN_BYTE;
        public virtual byte[] CHECKDEFECT_IMAGE_IN_BYTE
        {
            get
            {
                return this._CHECKDEFECT_IMAGE_IN_BYTE;
            }
            set
            {
                this._CHECKDEFECT_IMAGE_IN_BYTE = value;
            }
        }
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
        private bool _IS_BASE_VALUE;
        public virtual bool IS_BASE_VALUE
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
        private bool _IS_STD_VALUE_MISMATCH;
        public virtual bool IS_STD_VALUE_MISMATCH
        {
            get
            {
                return this._IS_STD_VALUE_MISMATCH;
            }
            set
            {
                this._IS_STD_VALUE_MISMATCH = value;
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
        private decimal _PK_ID_SUB_ASSY_PART_MASTER;
        public virtual decimal PK_ID_SUB_ASSY_PART_MASTER
        {
            get
            {
                return this._PK_ID_SUB_ASSY_PART_MASTER;
            }
            set
            {
                this._PK_ID_SUB_ASSY_PART_MASTER = value;
            }
        }
        private string _SUB_ASSY_PART_NUMBER;
        public virtual string SUB_ASSY_PART_NUMBER
        {
            get
            {
                return this._SUB_ASSY_PART_NUMBER;
            }
            set
            {
                this._SUB_ASSY_PART_NUMBER = value;
            }
        }
    }
}
