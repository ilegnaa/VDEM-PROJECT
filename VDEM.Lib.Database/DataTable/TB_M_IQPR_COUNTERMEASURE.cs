using System;

namespace VDEM.Lib.Database
{
    public class TB_M_IQPR_COUNTERMEASURE
    {
        public TB_M_IQPR_COUNTERMEASURE()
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
        private DateTime _COUNTER_DATE;
        public virtual DateTime COUNTER_DATE
        {
            get
            {
                return this._COUNTER_DATE;
            }
            set
            {
                this._COUNTER_DATE = value;
            }
        }

        /// Column Comment...
        private string _SHIFT_NAME;
        public virtual string SHIFT_NAME
        {
            get
            {
                return this._SHIFT_NAME;
            }
            set
            {
                this._SHIFT_NAME = value;
            }
        }

        /// Column Comment...
        private string _QTR;
        public virtual string QTR
        {
            get
            {
                return this._QTR;
            }
            set
            {
                this._QTR = value;
            }
        }

        /// Column Comment...
        private string _TM_NO;
        public virtual string TM_NO
        {
            get
            {
                return this._TM_NO;
            }
            set
            {
                this._TM_NO = value;
            }
        }

        /// Column Comment...
        private string _AUDIT_RESULT;
        public virtual string AUDIT_RESULT
        {
            get
            {
                return this._AUDIT_RESULT;
            }
            set
            {
                this._AUDIT_RESULT = value;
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
        private bool? _IS_WINDOWCLOSED;
        public virtual bool? IS_WINDOWCLOSED
        {
            get
            {
                return this._IS_WINDOWCLOSED;
            }
            set
            {
                this._IS_WINDOWCLOSED = value;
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
