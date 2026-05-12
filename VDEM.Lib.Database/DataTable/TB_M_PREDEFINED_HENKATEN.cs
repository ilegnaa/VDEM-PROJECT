using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{

    public class TB_M_PREDEFINED_HENKATEN
    {
        public TB_M_PREDEFINED_HENKATEN()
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
        private string _HENKATEN_NAME;
        public virtual string HENKATEN_NAME
        {
            get
            {
                return this._HENKATEN_NAME;
            }
            set
            {
                this._HENKATEN_NAME = value;
            }
        }
        private decimal _PK_ID_HENKATEN_CATEGORY;
        public virtual decimal PK_ID_HENKATEN_CATEGORY
        {
            get
            {
                return this._PK_ID_HENKATEN_CATEGORY;
            }
            set
            {
                this._PK_ID_HENKATEN_CATEGORY = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_HENKATEN_CONDITION;
        public virtual decimal PK_ID_HENKATEN_CONDITION
        {
            get
            {
                return this._PK_ID_HENKATEN_CONDITION;
            }
            set
            {
                this._PK_ID_HENKATEN_CONDITION = value;
            }
        }
        private string _HENKATEN_ACTION;
        public virtual string HENKATEN_ACTION
        {
            get
            {
                return this._HENKATEN_ACTION;
            }
            set
            {
                this._HENKATEN_ACTION = value;
            }
        }
        private string _HENKATEN_DESCRIPTION;
        public virtual string HENKATEN_DESCRIPTION
        {
            get
            {
                return this._HENKATEN_DESCRIPTION;
            }
            set
            {
                this._HENKATEN_DESCRIPTION = value;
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

    }
}
