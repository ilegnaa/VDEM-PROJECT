

using System;
using static System.Reflection.Metadata.BlobBuilder;

namespace VDEM.Lib.Database
{
    public class TB_M_LOCATION_TYPE
    {
        public TB_M_LOCATION_TYPE()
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
        private string _LOCATION_CODE;
        public virtual string LOCATION_CODE
        {
            get
            {
                return this._LOCATION_CODE;
            }
            set
            {
                this._LOCATION_CODE = value;
            }
        }

        /// Column Comment...
        private string _LOCATION_NAME;
        public virtual string LOCATION_NAME
        {
            get
            {
                return this._LOCATION_NAME;
            }
            set
            {
                this._LOCATION_NAME = value;
            }
        }

        /// Column Comment...
        private string _SLOTS;
        public virtual string SLOTS
        {
            get
            {
                return this._SLOTS;
            }
            set
            {
                this._SLOTS = value;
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

    }
}
