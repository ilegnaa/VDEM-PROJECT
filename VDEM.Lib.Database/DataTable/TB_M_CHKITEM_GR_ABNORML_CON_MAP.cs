using System;

namespace VDEM.Lib.Database
{
    public class TB_M_CHKITEM_GR_ABNORML_CON_MAP
    {
        public TB_M_CHKITEM_GR_ABNORML_CON_MAP()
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
        private decimal _PK_ID_INSP_CHEKITEM;
        public virtual decimal PK_ID_INSP_CHEKITEM
        {
            get
            {
                return this._PK_ID_INSP_CHEKITEM;
            }
            set
            {
                this._PK_ID_INSP_CHEKITEM = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_ABNORMAL_GROUP;
        public virtual decimal PK_ID_ABNORMAL_GROUP
        {
            get
            {
                return this._PK_ID_ABNORMAL_GROUP;
            }
            set
            {
                this._PK_ID_ABNORMAL_GROUP = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_ABNORMAL_CONDITION;
        public virtual decimal PK_ID_ABNORMAL_CONDITION
        {
            get
            {
                return this._PK_ID_ABNORMAL_CONDITION;
            }
            set
            {
                this._PK_ID_ABNORMAL_CONDITION = value;
            }
        }

        /// Column Comment...
        private decimal _MIN_TOLERANCE_VALUE;
        public virtual decimal MIN_TOLERANCE_VALUE
        {
            get
            {
                return this._MIN_TOLERANCE_VALUE;
            }
            set
            {
                this._MIN_TOLERANCE_VALUE = value;
            }
        }

        /// Column Comment...
        private decimal _MAX_TOLERANCE_VALUE;
        public virtual decimal MAX_TOLERANCE_VALUE
        {
            get
            {
                return this._MAX_TOLERANCE_VALUE;
            }
            set
            {
                this._MAX_TOLERANCE_VALUE = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_UOM;
        public virtual decimal PK_ID_UOM
        {
            get
            {
                return this._PK_ID_UOM;
            }
            set
            {
                this._PK_ID_UOM = value;
            }
        }

        /// Column Comment...
        private bool? _IS_QUANTIFY_STANDARD;
        public virtual bool? IS_QUANTIFY_STANDARD
        {
            get
            {
                return this._IS_QUANTIFY_STANDARD;
            }
            set
            {
                this._IS_QUANTIFY_STANDARD = value;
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
        private decimal _DISPLAY_SEQUENCE;
        public virtual decimal DISPLAY_SEQUENCE
        {
            get
            {
                return this._DISPLAY_SEQUENCE;
            }
            set
            {
                this._DISPLAY_SEQUENCE = value;
            }
        }

        /// Column Comment...
        private decimal? _PK_ID_INSPECTION_METHOD;
        public virtual decimal? PK_ID_INSPECTION_METHOD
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
        private decimal? _PK_ID_DEFECT_RANK;
        public virtual decimal? PK_ID_DEFECT_RANK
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
        private decimal? _PK_ID_DEFECT_RESPONSIBILITY;
        public virtual decimal? PK_ID_DEFECT_RESPONSIBILITY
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
        private decimal? _PK_ID_DEFECT_CATEGORY;
        public virtual decimal? PK_ID_DEFECT_CATEGORY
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
        private bool _IS_VHMS;
        public virtual bool IS_VHMS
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

        /// Column Comment...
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
    }
}
