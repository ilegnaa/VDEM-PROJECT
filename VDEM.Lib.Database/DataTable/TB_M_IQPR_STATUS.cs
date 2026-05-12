using System;

namespace VDEM.Lib.Database
{
    public class TB_M_IQPR_STATUS
    {
        public TB_M_IQPR_STATUS()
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
        private bool? _IS_IQPR_GENERATED;
        public virtual bool? IS_IQPR_GENERATED
        {
            get
            {
                return this._IS_IQPR_GENERATED;
            }
            set
            {
                this._IS_IQPR_GENERATED = value;
            }
        }

        /// Column Comment...
        private bool? _IS_IQPR_REPLY;
        public virtual bool? IS_IQPR_REPLY
        {
            get
            {
                return this._IS_IQPR_REPLY;
            }
            set
            {
                this._IS_IQPR_REPLY = value;
            }
        }

        /// Column Comment...
        private bool? _IS_IQPR_AUDIT;
        public virtual bool? IS_IQPR_AUDIT
        {
            get
            {
                return this._IS_IQPR_AUDIT;
            }
            set
            {
                this._IS_IQPR_AUDIT = value;
            }
        }

        /// Column Comment...
        private bool? _IS_IQPR_CLOSED;
        public virtual bool? IS_IQPR_CLOSED
        {
            get
            {
                return this._IS_IQPR_CLOSED;
            }
            set
            {
                this._IS_IQPR_CLOSED = value;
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
    }
}
