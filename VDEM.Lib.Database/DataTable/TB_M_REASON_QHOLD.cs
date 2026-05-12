using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Lib.Database
{
    public class TB_M_REASON_QHOLD
    {
        public TB_M_REASON_QHOLD()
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
        private string _QHOLD_NO;
        public virtual string QHOLD_NO
        {
            get
            {
                return this._QHOLD_NO;
            }
            set
            {
                this._QHOLD_NO = value;
            }
        }

        /// Column Comment...
        private string _TM_ID;
        public virtual string TM_ID
        {
            get
            {
                return this._TM_ID;
            }
            set
            {
                this._TM_ID = value;
            }
        }

        /// Column Comment...
        private string _TM_NAME;
        public virtual string TM_NAME
        {
            get
            {
                return this._TM_NAME;
            }
            set
            {
                this._TM_NAME = value;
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
        private string _VEHICLE_AREA;
        public virtual string VEHICLE_AREA
        {
            get
            {
                return this._VEHICLE_AREA;
            }
            set
            {
                this._VEHICLE_AREA = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_RESP_SHOP;
        public virtual string DEFECT_RESP_SHOP
        {
            get
            {
                return this._DEFECT_RESP_SHOP;
            }
            set
            {
                this._DEFECT_RESP_SHOP = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_RANK;
        public virtual string DEFECT_RANK
        {
            get
            {
                return this._DEFECT_RANK;
            }
            set
            {
                this._DEFECT_RANK = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_PROIRITY;
        public virtual string DEFECT_PROIRITY
        {
            get
            {
                return this._DEFECT_PROIRITY;
            }
            set
            {
                this._DEFECT_PROIRITY = value;
            }
        }

        /// Column Comment...
        private string _VEHICLE_ZONE;
        public virtual string VEHICLE_ZONE
        {
            get
            {
                return this._VEHICLE_ZONE;
            }
            set
            {
                this._VEHICLE_ZONE = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_CATAGORY;
        public virtual string DEFECT_CATAGORY
        {
            get
            {
                return this._DEFECT_CATAGORY;
            }
            set
            {
                this._DEFECT_CATAGORY = value;
            }
        }

        /// Column Comment...
        private string _ABNORMILITY_CONDITION;
        public virtual string ABNORMILITY_CONDITION
        {
            get
            {
                return this._ABNORMILITY_CONDITION;
            }
            set
            {
                this._ABNORMILITY_CONDITION = value;
            }
        }

        /// Column Comment...
        private string _ACTUAL_VALUE;
        public virtual string ACTUAL_VALUE
        {
            get
            {
                return this._ACTUAL_VALUE;
            }
            set
            {
                this._ACTUAL_VALUE = value;
            }
        }

        /// Column Comment...
        private string _STANDARD_CONDITION;
        public virtual string STANDARD_CONDITION
        {
            get
            {
                return this._STANDARD_CONDITION;
            }
            set
            {
                this._STANDARD_CONDITION = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_DESCRIPTION;
        public virtual string DEFECT_DESCRIPTION
        {
            get
            {
                return this._DEFECT_DESCRIPTION;
            }
            set
            {
                this._DEFECT_DESCRIPTION = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_IMAGE;
        public virtual string DEFECT_IMAGE
        {
            get
            {
                return this._DEFECT_IMAGE;
            }
            set
            {
                this._DEFECT_IMAGE = value;
            }
        }

        /// Column Comment...
        private string _QHOLD_STATUS;
        public virtual string QHOLD_STATUS
        {
            get
            {
                return this._QHOLD_STATUS;
            }
            set
            {
                this._QHOLD_STATUS = value;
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


