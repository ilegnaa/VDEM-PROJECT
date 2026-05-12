using System;

namespace VDEM.Lib.Database
{
    public class TB_M_SPECITEM_FAMILY
    {
        public TB_M_SPECITEM_FAMILY()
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
        private decimal _PK_ID_SPECITEM;
        public virtual decimal PK_ID_SPECITEM
        {
            get
            {
                return this._PK_ID_SPECITEM;
            }
            set
            {
                this._PK_ID_SPECITEM = value;
            }
        }

        /// Column Comment...
        private string _FAMILY_NAME;
        public virtual string FAMILY_NAME
        {
            get
            {
                return this._FAMILY_NAME;
            }
            set
            {
                this._FAMILY_NAME = value;
            }
        }

        /// Column Comment...
        private string _SUFFIX_NAME;
        public virtual string SUFFIX_NAME
        {
            get
            {
                return this._SUFFIX_NAME;
            }
            set
            {
                this._SUFFIX_NAME = value;
            }
        }

        // Column Comment...
        private bool _BASE_VALUE;
        public virtual bool BASE_VALUE
        {
            get
            {
                return this._BASE_VALUE;
            }
            set
            {
                this._BASE_VALUE = value;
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

