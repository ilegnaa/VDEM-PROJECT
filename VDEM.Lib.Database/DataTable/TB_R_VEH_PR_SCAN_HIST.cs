using System;

namespace VDEM.Lib.Database
{
    public class TB_R_VEH_PR_SCAN_HIST
    {
        public TB_R_VEH_PR_SCAN_HIST()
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
        private DateTime? _SCANNED_DATE;
        public virtual DateTime? SCANNED_DATE
        {
            get
            {
                return this._SCANNED_DATE;
            }
            set
            {
                this._SCANNED_DATE = value;
            }
        }

        /// Column Comment...
        private string _SCANNED_BY;
        public virtual string SCANNED_BY
        {
            get
            {
                return this._SCANNED_BY;
            }
            set
            {
                this._SCANNED_BY = value;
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
        private decimal _ACTION_INITIATED;
        public virtual decimal ACTION_INITIATED
        {
            get
            {
                return this._ACTION_INITIATED;
            }
            set
            {
                this._ACTION_INITIATED = value;
            }
        }

        /// Column Comment...
        private string _LINE_CODE;
        public virtual string LINE_CODE
        {
            get
            {
                return this._LINE_CODE;
            }
            set
            {
                this._LINE_CODE = value;
            }
        }

        /// Column Comment...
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
        /// Column Comment...
        private decimal _PK_ID_GROUP;
        public virtual decimal PK_ID_GROUP
        {
            get
            {
                return this._PK_ID_GROUP;
            }
            set
            {
                this._PK_ID_GROUP = value;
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
        private string _SCAN_TYPE;
        public virtual string SCAN_TYPE
        {
            get
            {
                return this._SCAN_TYPE;
            }
            set
            {
                this._SCAN_TYPE = value;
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
        private decimal _APPLICABLE_SCHEDULE_ID;
        public virtual decimal APPLICABLE_SCHEDULE_ID
        {
            get
            {
                return this._APPLICABLE_SCHEDULE_ID;
            }
            set
            {
                this._APPLICABLE_SCHEDULE_ID = value;
            }
        }

    }
}
