using System;

namespace VDEM.Lib.Database
{
    public class TB_R_VEHICLE_DETAILS
    {
        public TB_R_VEHICLE_DETAILS()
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
        private decimal _PK_ID_DEFECT_H;
        public virtual decimal PK_ID_DEFECT_H
        {
            get
            {
                return this._PK_ID_DEFECT_H;
            }
            set
            {
                this._PK_ID_DEFECT_H = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_LINE;
        public virtual string DEFECT_LINE
        {
            get
            {
                return this._DEFECT_LINE;
            }
            set
            {
                this._DEFECT_LINE = value;
            }
        }

        /// Column Comment...
        private string _DPVSTATUS;
        public virtual string DPVSTATUS
        {
            get
            {
                return this._DPVSTATUS;
            }
            set
            {
                this._DPVSTATUS = value;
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
        private decimal _PK_ID_SHOP;
        public virtual decimal PK_ID_SHOP
        {
            get
            {
                return this._PK_ID_SHOP;
            }
            set
            {
                this._PK_ID_SHOP = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_RANK;
        public virtual decimal PK_ID_RANK
        {
            get
            {
                return this._PK_ID_RANK;
            }
            set
            {
                this._PK_ID_RANK = value;
            }
        }

        /// Column Comment...
        private string _DECLARATION_TYPE;
        public virtual string DECLARATION_TYPE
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

        /// Column Comment...
        private DateTime? _N0_DATE;
        public virtual DateTime? N0_DATE
        {
            get
            {
                return this._N0_DATE;
            }
            set
            {
                this._N0_DATE = value;
            }
        }

        /// Column Comment...
        private DateTime? _R0_DATE;
        public virtual DateTime? R0_DATE
        {
            get
            {
                return this._R0_DATE;
            }
            set
            {
                this._R0_DATE = value;
            }
        }

        /// Column Comment...
        private DateTime? _DEFECT_CREATED_DATE;
        public virtual DateTime? DEFECT_CREATED_DATE
        {
            get
            {
                return this._DEFECT_CREATED_DATE;
            }
            set
            {
                this._DEFECT_CREATED_DATE = value;
            }
        }

        /// Column Comment...
        private DateTime? _FINAL_LINE_SCAN_DATE;
        public virtual DateTime? FINAL_LINE_SCAN_DATE
        {
            get
            {
                return this._FINAL_LINE_SCAN_DATE;
            }
            set
            {
                this._FINAL_LINE_SCAN_DATE = value;
            }
        }

        /// Column Comment...
        private decimal _NEXT_SCAN_AFTER_FINAL_PK_ID_LINE;
        public virtual decimal NEXT_SCAN_AFTER_FINAL_PK_ID_LINE
        {
            get
            {
                return this._NEXT_SCAN_AFTER_FINAL_PK_ID_LINE;
            }
            set
            {
                this._NEXT_SCAN_AFTER_FINAL_PK_ID_LINE = value;
            }
        }

        /// Column Comment...
        private DateTime? _NEXT_SCAN_AFTER_FINAL_SCANNED_DATE;
        public virtual DateTime? NEXT_SCAN_AFTER_FINAL_SCANNED_DATE
        {
            get
            {
                return this._NEXT_SCAN_AFTER_FINAL_SCANNED_DATE;
            }
            set
            {
                this._NEXT_SCAN_AFTER_FINAL_SCANNED_DATE = value;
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

    }
}
