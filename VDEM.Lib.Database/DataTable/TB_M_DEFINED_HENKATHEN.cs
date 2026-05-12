using System;

namespace VDEM.Lib.Database
{
    public class TB_M_DEFINED_HENKATHEN
    {
        public TB_M_DEFINED_HENKATHEN()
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
        private decimal _PK_ID_HENKATHEN_CATEGORY;
        public virtual decimal PK_ID_HENKATHEN_CATEGORY
        {
            get
            {
                return this._PK_ID_HENKATHEN_CATEGORY;
            }
            set
            {
                this._PK_ID_HENKATHEN_CATEGORY = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_HENKATHEN_CONDITION;
        public virtual decimal PK_ID_HENKATHEN_CONDITION
        {
            get
            {
                return this._PK_ID_HENKATHEN_CONDITION;
            }
            set
            {
                this._PK_ID_HENKATHEN_CONDITION = value;
            }
        }

        /// Column Comment...
        private string _DEFINED_HENKATHEN_NAME;
        public virtual string DEFINED_HENKATHEN_NAME
        {
            get
            {
                return this._DEFINED_HENKATHEN_NAME;
            }
            set
            {
                this._DEFINED_HENKATHEN_NAME = value;
            }
        }

        /// Column Comment...
        private string _HENKATHEN_DESCRIPTION;
        public virtual string HENKATHEN_DESCRIPTION
        {
            get
            {
                return this._HENKATHEN_DESCRIPTION;
            }
            set
            {
                this._HENKATHEN_DESCRIPTION = value;
            }
        }

        /// Column Comment...
        private string _PHOTO_PATH;
        public virtual string PHOTO_PATH
        {
            get
            {
                return this._PHOTO_PATH;
            }
            set
            {
                this._PHOTO_PATH = value;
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
        private bool _IS_MOBILE_STATUS;
        public virtual bool IS_MOBILE_STATUS
        {
            get
            {
                return this._IS_MOBILE_STATUS;
            }
            set
            {
                this._IS_MOBILE_STATUS = value;
            }
        }


    }
}
