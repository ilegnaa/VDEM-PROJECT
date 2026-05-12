using System;


namespace VDEM.Lib.Database
{
    public class TB_M_SCHEDULE
    {
        public TB_M_SCHEDULE()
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
        private decimal _SCHEDULE_YEAR;
        public virtual decimal SCHEDULE_YEAR
        {
            get
            {
                return this._SCHEDULE_YEAR;
            }
            set
            {
                this._SCHEDULE_YEAR = value;
            }
        }


        /// Column Comment...
        private string _SCHEDULE_SEQUENCE;
        public virtual string SCHEDULE_SEQUENCE
        {
            get
            {
                return this._SCHEDULE_SEQUENCE;
            }
            set
            {
                this._SCHEDULE_SEQUENCE = value;
            }
        }

        /// Column Comment...
        private string _SCHEDULE_DESCRIPTION;
        public virtual string SCHEDULE_DESCRIPTION
        {
            get
            {
                return this._SCHEDULE_DESCRIPTION;
            }
            set
            {
                this._SCHEDULE_DESCRIPTION = value;
            }
        }

        /// Column Comment...
        private DateTime? _SCHEDULE_IMPLIMENT_DATE;
        public virtual DateTime? SCHEDULE_IMPLIMENT_DATE
        {
            get
            {
                return this._SCHEDULE_IMPLIMENT_DATE;
            }
            set
            {
                this._SCHEDULE_IMPLIMENT_DATE = value;
            }
        }

        /// Column Comment...
        private TimeSpan? _SCHEDULE_IMPLIMENT_TIME;
        public virtual TimeSpan? SCHEDULE_IMPLIMENT_TIME
        {
            get
            {
                return this._SCHEDULE_IMPLIMENT_TIME;
            }
            set
            {
                this._SCHEDULE_IMPLIMENT_TIME = value;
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
        private decimal? _PK_ID_SUBASSY;
        public virtual decimal? PK_ID_SUBASSY
        {
            get
            {
                return this._PK_ID_SUBASSY;
            }
            set
            {
                this._PK_ID_SUBASSY = value;
            }
        }

        /// Column Comment...
        private DateTime? _MOBILE_SYNCH_DATETIME;
        public virtual DateTime? MOBILE_SYNCH_DATETIME
        {
            get
            {
                return this._MOBILE_SYNCH_DATETIME;
            }
            set
            {
                this._MOBILE_SYNCH_DATETIME = value;
            }
        }

        /// Column Comment...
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
       
    }
}
