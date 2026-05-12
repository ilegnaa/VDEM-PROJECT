using System;

namespace VDEM.Lib.Database
{
    public class TB_M_CALENDER_MASTER
    {
    public TB_M_CALENDER_MASTER()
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
        private decimal _YEAR;
        public virtual decimal YEAR
        {
            get
            {
                return this._YEAR;
            }
            set
            {
                this._YEAR = value;
            }
        }

        /// Column Comment...
        private string _WEEK_NO;
        public virtual string WEEK_NO
        {
            get
            {
                return this._WEEK_NO;
            }
            set
            {
                this._WEEK_NO = value;
            }
        }

        /// Column Comment...
        private DateTime? _FROM_DATE;
        public virtual DateTime? FROM_DATE
        {
            get
            {
                return this._FROM_DATE;
            }
            set
            {
                this._FROM_DATE = value;
            }
        }

        /// Column Comment...
        private DateTime? _TO_DATE;
        public virtual DateTime? TO_DATE
        {
            get
            {
                return this._TO_DATE;
            }
            set
            {
                this._TO_DATE = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_SHIFT_TIMING;
        public virtual decimal PK_ID_SHIFT_TIMING
        {
            get
            {
                return this._PK_ID_SHIFT_TIMING;
            }
            set
            {
                this._PK_ID_SHIFT_TIMING = value;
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
    }
}
