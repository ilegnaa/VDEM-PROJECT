using System;

namespace VDEM.Lib.Database
{
    public class TB_M_APP_SETTINGS
    {
    public TB_M_APP_SETTINGS()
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
        private string _TRANS_CODE;
        public virtual string TRANS_CODE
        {
            get
            {
                return this._TRANS_CODE;
            }
            set
            {
                this._TRANS_CODE = value;
            }
        }

        private string _BCP_CODE;
        public virtual string BCP_CODE
        {
            get
            {
                return this._BCP_CODE;
            }
            set
            {
                this._BCP_CODE = value;
            }
        }

        private string _EMAIL;
        public virtual string EMAIL
        {
            get
            {
                return this._EMAIL;
            }
            set
            {
                this._EMAIL = value;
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

        private string? _SCHEDULE_CODE;
        public virtual string? SCHEDULE_CODE
        {
            get
            {
                return this._SCHEDULE_CODE;
            }
            set
            {
                this._SCHEDULE_CODE = value;
            }
        }


        

    }
}
