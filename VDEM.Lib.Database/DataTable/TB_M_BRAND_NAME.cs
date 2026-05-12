using System;

namespace VDEM.Lib.Database
{
    public class TB_M_BRAND_NAME
    {
    public TB_M_BRAND_NAME()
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
        private string _BRAND_CODE;
        public virtual string BRAND_CODE
        {
            get
            {
                return this._BRAND_CODE;
            }
            set
            {
                this._BRAND_CODE = value;
            }
        }

        /// Column Comment...
        private string _BRAND_NAME;
        public virtual string BRAND_NAME
        {
            get
            {
                return this._BRAND_NAME;
            }
            set
            {
                this._BRAND_NAME = value;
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
        
        private decimal _PK_ID_MODEL_NAME;
        public virtual decimal PK_ID_MODEL_NAME
        {
            get
            {
                return this._PK_ID_MODEL_NAME;
            }
            set
            {
                this._PK_ID_MODEL_NAME = value;
            }
        }
    }
}
