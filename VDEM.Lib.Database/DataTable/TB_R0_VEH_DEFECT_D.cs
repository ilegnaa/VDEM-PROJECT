using System;

namespace VDEM.Lib.Database
{
    public class TB_R0_VEH_DEFECT_D
    {
        public TB_R0_VEH_DEFECT_D()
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
        private decimal _PK_ID_VEH_DEFECT;
        public virtual decimal PK_ID_VEH_DEFECT
        {
            get
            {
                return this._PK_ID_VEH_DEFECT;
            }
            set
            {
                this._PK_ID_VEH_DEFECT = value;
            }
        }


        /// Column Comment...
        private decimal? _PK_ID_RESP_SHOP;
        public virtual decimal? PK_ID_RESP_SHOP
        {
            get
            {
                return this._PK_ID_RESP_SHOP;
            }
            set
            {
                this._PK_ID_RESP_SHOP = value;
            }
        }

        /// Column Comment...
        private decimal? _PK_ID_LINE;
        public virtual decimal? PK_ID_LINE
        {
            get
            {
                return this._PK_ID_LINE;
            }
            set
            {
                this._PK_ID_LINE = value;
            }
        }

        /// Column Comment...
        private string _REPAIRED_BY;
        public virtual string REPAIRED_BY
        {
            get
            {
                return this._REPAIRED_BY;
            }
            set
            {
                this._REPAIRED_BY = value;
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
        private decimal? _REINSPECTION_COUNT;
        public virtual decimal? REINSPECTION_COUNT
        {
            get
            {
                return this._REINSPECTION_COUNT;
            }
            set
            {
                this._REINSPECTION_COUNT = value;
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
        private string _REINSPECTION_DECISION;
        public virtual string REINSPECTION_DECISION
        {
            get
            {
                return this._REINSPECTION_DECISION;
            }
            set
            {
                this._REINSPECTION_DECISION = value;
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
        private decimal? _PK_ID_RANK;
        public virtual decimal? PK_ID_RANK
        {
            get
            {
                return this._PK_ID_RANK;
            }
            set
            {
                this._PK_ID_RANK = value;
            }
        }
        private string _INLINE_REPAIR_DECISION;
        public virtual string INLINE_REPAIR_DECISION
        {
            get
            {
                return this._INLINE_REPAIR_DECISION;
            }
            set
            {
                this._INLINE_REPAIR_DECISION = value;
            }
        }
        private string _INLINE_REPAIR_COMMENT;
        public virtual string INLINE_REPAIR_COMMENT
        {
            get
            {
                return this._INLINE_REPAIR_COMMENT;
            }
            set
            {
                this._INLINE_REPAIR_COMMENT = value;
            }
        }
        private string _REPAIRED_AUTH_BY;
        public virtual string REPAIRED_AUTH_BY
        {
            get
            {
                return this._REPAIRED_AUTH_BY;
            }
            set
            {
                this._REPAIRED_AUTH_BY = value;
            }
        }

    }
}
