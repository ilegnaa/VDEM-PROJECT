using System;

namespace VDEM.Lib.Database
{
    public class TB_M_SPEC_CONDITION
    {
        public TB_M_SPEC_CONDITION()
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
        private decimal _PK_ID_SPEC_CHECKITEM;
        public virtual decimal PK_ID_SPEC_CHECKITEM
        {
            get
            {
                return this._PK_ID_SPEC_CHECKITEM;
            }
            set
            {
                this._PK_ID_SPEC_CHECKITEM = value;
            }
        }

        /// Column Comment...
        private string _SPEC_CONDITION;
        public virtual string SPEC_CONDITION
        {
            get
            {
                return this._SPEC_CONDITION;
            }
            set
            {
                this._SPEC_CONDITION = value;
            }
        }


        /// Column Comment...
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

        /// Column Comment...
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
        private decimal? _DISPLAY_SEQUENCE;
        public virtual decimal? DISPLAY_SEQUENCE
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
        private string _STANDARD_CONDITION;
        public virtual string STANDARD_CONDITION
        {
            get
            {
                return this._STANDARD_CONDITION;
            }
            set
            {
                this._STANDARD_CONDITION = value;
            }
        }

        /// Column Comment...
        private string _STD_CONDITION_RANGE;
        public virtual string STD_CONDITION_RANGE
        {
            get
            {
                return this._STD_CONDITION_RANGE;
            }
            set
            {
                this._STD_CONDITION_RANGE = value;
            }
        }
        /// Column Comment...
        private string _AB_CONDITION;
        public virtual string AB_CONDITION
        {
            get
            {
                return this._AB_CONDITION;
            }
            set
            {
                this._AB_CONDITION = value;
            }
        }
        /// Column Comment...
        private string _STD_COND_RANGE_1;
        public virtual string STD_COND_RANGE_1
        {
            get
            {
                return this._STD_COND_RANGE_1;
            }
            set
            {
                this._STD_COND_RANGE_1 = value;
            }
        }
        /// Column Comment...
        private string _STD_COND_RANGE_2;
        public virtual string STD_COND_RANGE_2
        {
            get
            {
                return this._STD_COND_RANGE_2;
            }
            set
            {
                this._STD_COND_RANGE_2 = value;
            }
        }
        /// Column Comment...
        private string _CONDITION;
        public virtual string CONDITION
        {
            get
            {
                return this._CONDITION;
            }
            set
            {
                this._CONDITION = value;
            }
        }
        /// Column Comment...
        private string _COND_1;
        public virtual string COND_1
        {
            get
            {
                return this._COND_1;
            }
            set
            {
                this._COND_1 = value;
            }
        }

        /// Column Comment...
        private decimal? _PK_ID_ABNORMAL_CONDITION;
        public virtual decimal? PK_ID_ABNORMAL_CONDITION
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
        /*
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
                }*/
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
