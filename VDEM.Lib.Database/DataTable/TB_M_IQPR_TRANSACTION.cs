using System;

namespace VDEM.Lib.Database
{
    public class TB_M_IQPR_TRANSACTION
    {
        public TB_M_IQPR_TRANSACTION()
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
        private decimal _PK_ID_IQPR_GEN;
        public virtual decimal PK_ID_IQPR_GEN
        {
            get
            {
                return this._PK_ID_IQPR_GEN;
            }
            set
            {
                this._PK_ID_IQPR_GEN = value;
            }
        }

        /// Column Comment...
        private decimal _IQPR_PAGE;
        public virtual decimal IQPR_PAGE
        {
            get
            {
                return this._IQPR_PAGE;
            }
            set
            {
                this._IQPR_PAGE = value;
            }
        }

        /// Column Comment...
        private string _IQPR_SECTION;
        public virtual string IQPR_SECTION
        {
            get
            {
                return this._IQPR_SECTION;
            }
            set
            {
                this._IQPR_SECTION = value;
            }
        }

        /// Column Comment...
        private string _IQPR_ACTION;
        public virtual string IQPR_ACTION
        {
            get
            {
                return this._IQPR_ACTION;
            }
            set
            {
                this._IQPR_ACTION = value;
            }
        }

        /// Column Comment...
        private string _SHIFT;
        public virtual string SHIFT
        {
            get
            {
                return this._SHIFT;
            }
            set
            {
                this._SHIFT = value;
            }
        }

        /// Column Comment...
        private string _REMARKS;
        public virtual string REMARKS
        {
            get
            {
                return this._REMARKS;
            }
            set
            {
                this._REMARKS = value;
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
        private DateTime _UPDATE_DATE;
        public virtual DateTime UPDATE_DATE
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
