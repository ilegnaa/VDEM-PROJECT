using System;

namespace VDEM.Lib.Database
{
    public class TB_M_SPEC_CHECKLIST_MAPPING
    {
    public TB_M_SPEC_CHECKLIST_MAPPING()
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
        private decimal _PK_ID_MODEL;
        public virtual decimal PK_ID_MODEL
        {
            get
            {
                return this._PK_ID_MODEL;
            }
            set
            {
                this._PK_ID_MODEL = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_KATASHIKI;
        public virtual decimal PK_ID_KATASHIKI
        {
            get
            {
                return this._PK_ID_KATASHIKI;
            }
            set
            {
                this._PK_ID_KATASHIKI = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_SUFFIX;
        public virtual decimal PK_ID_SUFFIX
        {
            get
            {
                return this._PK_ID_SUFFIX;
            }
            set
            {
                this._PK_ID_SUFFIX = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_COLOR;
        public virtual decimal PK_ID_COLOR
        {
            get
            {
                return this._PK_ID_COLOR;
            }
            set
            {
                this._PK_ID_COLOR = value;
            }
        }

        /// Column Comment...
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

        /// Column Comment...
        private decimal _SPEC_CHECK_ITEM_SEQUENCE;
        public virtual decimal SPEC_CHECK_ITEM_SEQUENCE
        {
            get
            {
                return this._SPEC_CHECK_ITEM_SEQUENCE;
            }
            set
            {
                this._SPEC_CHECK_ITEM_SEQUENCE = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_STANDARD_SPEC;
        public virtual decimal PK_ID_STANDARD_SPEC
        {
            get
            {
                return this._PK_ID_STANDARD_SPEC;
            }
            set
            {
                this._PK_ID_STANDARD_SPEC = value;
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
        private decimal _PK_ID_MANUAL;
        public virtual decimal PK_ID_MANUAL
        {
            get
            {
                return this._PK_ID_MANUAL;
            }
            set
            {
                this._PK_ID_MANUAL = value;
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
        private decimal? _START_SCHEDULE_PK_ID;
        public virtual decimal? START_SCHEDULE_PK_ID
        {
            get
            {
                return this._START_SCHEDULE_PK_ID;
            }
            set
            {
                this._START_SCHEDULE_PK_ID = value;
            }
        }
        private decimal? _END_SCHEDULE_PK_ID;
        public virtual decimal? END_SCHEDULE_PK_ID
        {
            get
            {
                return this._END_SCHEDULE_PK_ID;
            }
            set
            {
                this._END_SCHEDULE_PK_ID = value;
            }
        }

        private string _MODIFIED_DESCRIPTION;
        public virtual string MODIFIED_DESCRIPTION
        {
            get
            {
                return this._MODIFIED_DESCRIPTION;
            }
            set
            {
                this._MODIFIED_DESCRIPTION = value;
            }
        }

    }
}
