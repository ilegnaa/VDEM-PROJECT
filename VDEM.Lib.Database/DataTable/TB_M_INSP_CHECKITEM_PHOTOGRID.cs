using System;

namespace VDEM.Lib.Database
{
    public class TB_M_INSP_CHECKITEM_PHOTOGRID
    {
        public TB_M_INSP_CHECKITEM_PHOTOGRID()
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
        private decimal _PK_ID_CHECKITEM;
        public virtual decimal PK_ID_CHECKITEM
        {
            get
            {
                return this._PK_ID_CHECKITEM;
            }
            set
            {
                this._PK_ID_CHECKITEM = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_ZONE;
        public virtual decimal PK_ID_ZONE
        {
            get
            {
                return this._PK_ID_ZONE;
            }
            set
            {
                this._PK_ID_ZONE = value;
            }
        }

        /// Column Comment...
        private decimal _ROW_SEQUENCE;
        public virtual decimal ROW_SEQUENCE
        {
            get
            {
                return this._ROW_SEQUENCE;
            }
            set
            {
                this._ROW_SEQUENCE = value;
            }
        }
        
        /// Column Comment...
        private decimal _ROW_RATIO;
        public virtual decimal ROW_RATIO
        {
            get
            {
                return this._ROW_RATIO;
            }
            set
            {
                this._ROW_RATIO = value;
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
    }
}
