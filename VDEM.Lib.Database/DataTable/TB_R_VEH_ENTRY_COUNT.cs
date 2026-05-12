using System;

namespace VDEM.Lib.Database
{
    public class TB_R_VEH_ENTRY_COUNT
    {
        public TB_R_VEH_ENTRY_COUNT()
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
        private decimal? _PK_ID_LINE;
        public virtual decimal? PK_ID_LINE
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
        private decimal? _ENTRY_COUNT;
        public virtual decimal? ENTRY_COUNT
        {
            get
            {
                return this._ENTRY_COUNT;
            }
            set
            {
                this._ENTRY_COUNT = value;
            }
        }

        /// Column Comment...
        private decimal? _IS_RE_ENTRY_CONFIRMED;
        public virtual decimal? IS_RE_ENTRY_CONFIRMED
        {
            get
            {
                return this._IS_RE_ENTRY_CONFIRMED;
            }
            set
            {
                this._IS_RE_ENTRY_CONFIRMED = value;
            }
        }
        private decimal? _PK_ID_SUBASSEMBLY;
        public virtual decimal? PK_ID_SUBASSEMBLY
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
    }
}
