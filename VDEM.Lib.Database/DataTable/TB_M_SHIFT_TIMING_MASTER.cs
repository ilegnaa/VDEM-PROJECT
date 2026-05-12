using System;

namespace VDEM.Lib.Database
{
    public class TB_M_SHIFT_TIMING_MASTER
    {
    public TB_M_SHIFT_TIMING_MASTER()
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
        private string _SHIFT_NAME;
        public virtual string SHIFT_NAME
        {
            get
            {
                return this._SHIFT_NAME;
            }
            set
            {
                this._SHIFT_NAME = value;
            }
        }

        /// Column Comment...
        private string _FROM_TIME;
        public virtual string FROM_TIME
        {
            get
            {
                return this._FROM_TIME;
            }
            set
            {
                this._FROM_TIME = value;
            }
        }

        /// Column Comment...
        private string _TO_TIME;
        public virtual string TO_TIME
        {
            get
            {
                return this._TO_TIME;
            }
            set
            {
                this._TO_TIME = value;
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
        private decimal _SHIFT_YEAR;
        public virtual decimal SHIFT_YEAR
        {
            get
            {
                return this._SHIFT_YEAR;
            }
            set
            {
                this._SHIFT_YEAR = value;
            }
        }
    }
}
