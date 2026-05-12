using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_M_SPEC_CHECKLIST_MASTER
    {
        public TB_M_SPEC_CHECKLIST_MASTER() { }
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
        private decimal _PK_ID_DEFECT_PRIORITY;
        public virtual decimal PK_ID_DEFECT_PRIORITY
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
        private decimal _PK_ID_DEFECT_CATEGORY;
        public virtual decimal PK_ID_DEFECT_CATEGORY
        {
            get
            {
                return this._PK_ID_DEFECT_CATEGORY;
            }
            set
            {
                this._PK_ID_DEFECT_CATEGORY = value;
            }
        }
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
        private decimal _PK_ID_REINSPECTION_LOCATION;
        public virtual decimal PK_ID_REINSPECTION_LOCATION
        {
            get
            {
                return this._PK_ID_REINSPECTION_LOCATION;
            }
            set
            {
                this._PK_ID_REINSPECTION_LOCATION = value;
            }
        }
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
        private string _MANUFACTURING_JOINT_TYPE;
        public virtual string MANUFACTURING_JOINT_TYPE
        {
            get
            {
                return this._MANUFACTURING_JOINT_TYPE;
            }
            set
            {
                this._MANUFACTURING_JOINT_TYPE = value;
            }
        }
        private string _ADDED_SOURCE_TYPE;
        public virtual string ADDED_SOURCE_TYPE
        {
            get
            {
                return this._ADDED_SOURCE_TYPE;
            }
            set
            {
                this._ADDED_SOURCE_TYPE = value;
            }
        }
        private bool _IS_ACTIVE;
        public virtual bool IS_ACTIVE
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
        private DateTime _CREATED_DATETIME;
        public virtual DateTime CREATED_DATETIME
        {
            get
            {
                return this._CREATED_DATETIME;
            }
            set
            {
                this._CREATED_DATETIME = value;
            }
        }
        private string _LAST_UPDATE_BY;
        public virtual string LAST_UPDATE_BY
        {
            get
            {
                return this._LAST_UPDATE_BY;
            }
            set
            {
                this._LAST_UPDATE_BY = value;
            }
        }
        private DateTime _LAST_UPDATE_DATETIME;
        public virtual DateTime LAST_UPDATE_DATETIME
        {
            get
            {
                return this._LAST_UPDATE_DATETIME;
            }
            set
            {
                this._LAST_UPDATE_DATETIME = value;
            }
        }
    }
}
