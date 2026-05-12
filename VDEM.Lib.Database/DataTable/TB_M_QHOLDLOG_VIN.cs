using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Lib.Database
{
    public class TB_M_QHOLDLOG_VIN
    {
        public TB_M_QHOLDLOG_VIN()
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
        private string _VIN;
        public virtual string VIN
        {
            get
            {
                return this._VIN;
            }
            set
            {
                this._VIN = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_REASON;
        public virtual decimal PK_ID_REASON
        {
            get
            {
                return this._PK_ID_REASON;
            }
            set
            {
                this._PK_ID_REASON = value;
            }
        }

        /// Column Comment...
        private string _QHOLD_APPLY_STATUS;
        public virtual string QHOLD_APPLY_STATUS
        {
            get
            {
                return this._QHOLD_APPLY_STATUS;
            }
            set
            {
                this._QHOLD_APPLY_STATUS = value;
            }
        }

        /// Column Comment...
        private DateTime? _QHOLD_APPLY_DATETIME;
        public virtual DateTime? QHOLD_APPLY_DATETIME
        {
            get
            {
                return this._QHOLD_APPLY_DATETIME;
            }
            set
            {
                this._QHOLD_APPLY_DATETIME = value;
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

        // Column Comment...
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
        private string _DELETE_REASON;
        public virtual string DELETE_REASON
        {
            get
            {
                return this._DELETE_REASON;
            }
            set
            {
                this._DELETE_REASON = value;
            }
        }
    }
}
