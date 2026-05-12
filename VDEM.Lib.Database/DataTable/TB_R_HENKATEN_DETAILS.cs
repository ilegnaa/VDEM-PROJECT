using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
     public class TB_R_HENKATEN_DETAILS
    {
        public TB_R_HENKATEN_DETAILS()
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
        private decimal _PK_ID_LINE;
        public virtual decimal PK_ID_LINE
        {
            get
            {
                return this._PK_ID_LINE;
            }
            set
            {
                this._PK_ID_LINE = value;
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
        private string _HENKATEN_REG_NO;
        public virtual string HENKATEN_REG_NO
        {
            get
            {
                return this._HENKATEN_REG_NO;
            }
            set
            {
                this._HENKATEN_REG_NO = value;
            }
        } 
        private decimal _PK_ID_SHIFT;
        public virtual decimal PK_ID_SHIFT
        {
            get
            {
                return this._PK_ID_SHIFT;
            }
            set
            {
                this._PK_ID_SHIFT = value;
            }
        }
        private bool? _IS_HENKATEN_DECLARED;
        public virtual bool? IS_HENKATEN_DECLARED
        {
            get
            {
                return this._IS_HENKATEN_DECLARED;
            }
            set
            {
                this._IS_HENKATEN_DECLARED = value;
            }
        }
        //private string _HENKATEN_CATEGORY;
        //public virtual string HENKATEN_CATEGORY
        //{
        //    get
        //    {
        //        return this._HENKATEN_CATEGORY;
        //    }
        //    set
        //    {
        //        this._HENKATEN_CATEGORY = value;
        //    }
        //}
        private decimal _PK_ID_HENKATEN_CONDITION;
        public virtual decimal PK_ID_HENKATEN_CONDITION
        {
            get
            {
                return this._PK_ID_HENKATEN_CONDITION;
            }
            set
            {
                this._PK_ID_HENKATEN_CONDITION = value;
            }
        }
        private string _HENKATEN_DESCRIPTION;
        public virtual string HENKATEN_DESCRIPTION
        {
            get
            {
                return this._HENKATEN_DESCRIPTION;
            }
            set
            {
                this._HENKATEN_DESCRIPTION = value;
            }
        }
        private string _HENKATEN_ACTION;
        public virtual string HENKATEN_ACTION
        {
            get
            {
                return this._HENKATEN_ACTION;
            }
            set
            {
                this._HENKATEN_ACTION = value;
            }
        }
        private decimal _SELECTION_CRITERIA;
        public virtual decimal SELECTION_CRITERIA
        {
            get
            {
                return this._SELECTION_CRITERIA;
            }
            set
            {
                this._SELECTION_CRITERIA = value;
            }
        }
        private string _PHOTO_PATH;
        public virtual string PHOTO_PATH
        {
            get
            {
                return this._PHOTO_PATH;
            }
            set
            {
                this._PHOTO_PATH = value;
            }
        }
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
        private decimal _START_PK_ID_VEHICLE;
        public virtual decimal START_PK_ID_VEHICLE
        {
            get
            {
                return this._START_PK_ID_VEHICLE;
            }
            set
            {
                this._START_PK_ID_VEHICLE = value;
            }
        }
        private decimal _END_PK_ID_VEHICLE;
        public virtual decimal END_PK_ID_VEHICLE
        {
            get
            {
                return this._END_PK_ID_VEHICLE;
            }
            set
            {
                this._END_PK_ID_VEHICLE = value;
            }
        } 
        private decimal _START_PK_ID_SUB_ASSY;
        public virtual decimal START_PK_ID_SUB_ASSY
        {
            get
            {
                return this._START_PK_ID_SUB_ASSY;
            }
            set
            {
                this._START_PK_ID_SUB_ASSY = value;
            }
        } 
        private decimal _END_PK_ID_SUB_ASSY;
        public virtual decimal END_PK_ID_SUB_ASSY
        {
            get
            {
                return this._END_PK_ID_SUB_ASSY;
            }
            set
            {
                this._END_PK_ID_SUB_ASSY = value;
            }
        }
        private string _Created_By;
        public virtual string Created_By
        {
            get
            {
                return this._Created_By;
            }
            set
            {
                this._Created_By = value;
            }
        }

        /// Column Comment...
        private DateTime? _Created_Date;
        public virtual DateTime? Created_Date
        {
            get
            {
                return this._Created_Date;
            }
            set
            {
                this._Created_Date = value;
            }
        }

        /// Column Comment...
        private string _Update_BY;
        public virtual string Update_BY
        {
            get
            {
                return this._Update_BY;
            }
            set
            {
                this._Update_BY = value;
            }
        }

        /// Column Comment...
        private DateTime? _UpdateDate;
        public virtual DateTime? UpdateDate
        {
            get
            {
                return this._UpdateDate;
            }
            set
            {
                this._UpdateDate = value;
            }
        }
        private decimal _PK_ID_HENKATEN_CATEGORY;
        public virtual decimal PK_ID_HENKATEN_CATEGORY
        {
            get
            {
                return this._PK_ID_HENKATEN_CATEGORY;
            }
            set
            {
                this._PK_ID_HENKATEN_CATEGORY = value;
            }
        }
        private string _SELECTED_TYPES;
        public virtual string SELECTED_TYPES
        {
            get
            {
                return this._SELECTED_TYPES;
            }
            set
            {
                this._SELECTED_TYPES = value;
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
        private decimal _PK_ID_DEFINED_HENKATHEN;
        public virtual decimal PK_ID_DEFINED_HENKATHEN
        {
            get
            {
                return this._PK_ID_DEFINED_HENKATHEN;
            }
            set
            {
                this._PK_ID_DEFINED_HENKATHEN = value;
            }
        }
        private decimal _SOURCE_TYPE;
        public virtual decimal SOURCE_TYPE
        {
            get
            {
                return this._SOURCE_TYPE;
            }
            set
            {
                this._SOURCE_TYPE = value;
            }
        }
        private string _HENKATHEN_NAME;
        public virtual string HENKATHEN_NAME
        {
            get
            {
                return this._HENKATHEN_NAME;
            }
            set
            {
                this._HENKATHEN_NAME = value;
            }
        }
       
        private bool _IS_HENKATEN_COMPLETED;
        public virtual bool IS_HENKATEN_COMPLETED
        {
            get
            {
                return this._IS_HENKATEN_COMPLETED;
            }
            set
            {
                this._IS_HENKATEN_COMPLETED = value;
            }
        }

        private decimal _PK_ID_HENKATEN_REF;
        public virtual decimal PK_ID_HENKATEN_REF
        {
            get
            {
                return this._PK_ID_HENKATEN_REF;
            }
            set
            {
                this._PK_ID_HENKATEN_REF = value;
            }
        }

        private bool _CRITICAL_STATUS_ALL;
        public virtual bool CRITICAL_STATUS_ALL
        {
            get
            {
                return this._CRITICAL_STATUS_ALL;
            }
            set
            {
                this._CRITICAL_STATUS_ALL = value;
            }
        }
        private decimal _PK_ID_VEHICLE_LAST_UPDATED;
        public virtual decimal PK_ID_VEHICLE_LAST_UPDATED
        {
            get
            {
                return this._PK_ID_VEHICLE_LAST_UPDATED;
            }
            set
            {
                this._PK_ID_VEHICLE_LAST_UPDATED = value;
            }
        }
    }
}
