using System;

namespace VDEM.Lib.Database
{
    public class TB_M_GALC_STD_CONDITIONS
    {
    public TB_M_GALC_STD_CONDITIONS()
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
        private string _GALC_FIELD;
        public virtual string GALC_FIELD
        {
            get
            {
                return this._GALC_FIELD;
            }
            set
            {
                this._GALC_FIELD = value;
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
        private bool? _IS_MULTISTRING;
        public virtual bool? IS_MULTISTRING
        {
            get
            {
                return this._IS_MULTISTRING;
            }
            set
            {
                this._IS_MULTISTRING = value;
            }
        }
    }
}
