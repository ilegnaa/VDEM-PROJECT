using System;

namespace VDEM.Lib.Database
{
    public class TB_M_IQPR_REPLY
    {
        public TB_M_IQPR_REPLY()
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
        private string _OUTFLOW_ROOT_CAUSE;
        public virtual string OUTFLOW_ROOT_CAUSE
        {
            get
            {
                return this._OUTFLOW_ROOT_CAUSE;
            }
            set
            {
                this._OUTFLOW_ROOT_CAUSE = value;
            }
        }

        /// Column Comment...
        private string _OUTFLOW_COUNTER_MEASURE;
        public virtual string OUTFLOW_COUNTER_MEASURE
        {
            get
            {
                return this._OUTFLOW_COUNTER_MEASURE;
            }
            set
            {
                this._OUTFLOW_COUNTER_MEASURE = value;
            }
        }

        /// Column Comment...
        private string _OUTFLOW_PMR_LINKAGE;
        public virtual string OUTFLOW_PMR_LINKAGE
        {
            get
            {
                return this._OUTFLOW_PMR_LINKAGE;
            }
            set
            {
                this._OUTFLOW_PMR_LINKAGE = value;
            }
        }

        /// Column Comment...
        private DateTime? _OUTFLOW_DATE;
        public virtual DateTime? OUTFLOW_DATE
        {
            get
            {
                return this._OUTFLOW_DATE;
            }
            set
            {
                this._OUTFLOW_DATE = value;
            }
        }

        /// Column Comment...
        private string _OUTFLOW_VIN_NO;
        public virtual string OUTFLOW_VIN_NO
        {
            get
            {
                return this._OUTFLOW_VIN_NO;
            }
            set
            {
                this._OUTFLOW_VIN_NO = value;
            }
        }

        /// Column Comment...
        private DateTime? _OUTFLOW_UPDATE_DATE;
        public virtual DateTime? OUTFLOW_UPDATE_DATE
        {
            get
            {
                return this._OUTFLOW_UPDATE_DATE;
            }
            set
            {
                this._OUTFLOW_UPDATE_DATE = value;
            }
        }

        /// Column Comment...
        private string _BUILTIN_ROOT_CAUSE;
        public virtual string BUILTIN_ROOT_CAUSE
        {
            get
            {
                return this._BUILTIN_ROOT_CAUSE;
            }
            set
            {
                this._BUILTIN_ROOT_CAUSE = value;
            }
        }

        /// Column Comment...
        private string _BUILTIN_COUNTER_MEASURE;
        public virtual string BUILTIN_COUNTER_MEASURE
        {
            get
            {
                return this._BUILTIN_COUNTER_MEASURE;
            }
            set
            {
                this._BUILTIN_COUNTER_MEASURE = value;
            }
        }

        /// Column Comment...
        private string _BUILTIN_PMR_LINKAGE;
        public virtual string BUILTIN_PMR_LINKAGE
        {
            get
            {
                return this._BUILTIN_PMR_LINKAGE;
            }
            set
            {
                this._BUILTIN_PMR_LINKAGE = value;
            }
        }

        /// Column Comment...
        private DateTime? _BUILTIN_DATE;
        public virtual DateTime? BUILTIN_DATE
        {
            get
            {
                return this._BUILTIN_DATE;
            }
            set
            {
                this._BUILTIN_DATE = value;
            }
        }

        /// Column Comment...
        private string _BUILTIN_VIN_NO;
        public virtual string BUILTIN_VIN_NO
        {
            get
            {
                return this._BUILTIN_VIN_NO;
            }
            set
            {
                this._BUILTIN_VIN_NO = value;
            }
        }

        /// Column Comment...
        private DateTime? _BUILTIN_UPDATE_DATE;
        public virtual DateTime? BUILTIN_UPDATE_DATE
        {
            get
            {
                return this._BUILTIN_UPDATE_DATE;
            }
            set
            {
                this._BUILTIN_UPDATE_DATE = value;
            }
        }

        /// Column Comment...
        private bool? _TKM_LINE_STOP;
        public virtual bool? TKM_LINE_STOP
        {
            get
            {
                return this._TKM_LINE_STOP;
            }
            set
            {
                this._TKM_LINE_STOP = value;
            }
        }

        /// Column Comment...
        private bool? _IS_REPAIR_RECORD;
        public virtual bool? IS_REPAIR_RECORD
        {
            get
            {
                return this._IS_REPAIR_RECORD;
            }
            set
            {
                this._IS_REPAIR_RECORD = value;
            }
        }

        /// Column Comment...
        private string _REPAIR_RECORD;
        public virtual string REPAIR_RECORD
        {
            get
            {
                return this._REPAIR_RECORD;
            }
            set
            {
                this._REPAIR_RECORD = value;
            }
        }

        /// Column Comment...
        private bool? _IS_PART_DEFECT;
        public virtual bool? IS_PART_DEFECT
        {
            get
            {
                return this._IS_PART_DEFECT;
            }
            set
            {
                this._IS_PART_DEFECT = value;
            }
        }

        /// Column Comment...
        private string _PART_DEFECT;
        public virtual string PART_DEFECT
        {
            get
            {
                return this._PART_DEFECT;
            }
            set
            {
                this._PART_DEFECT = value;
            }
        }

        /// Column Comment...
        private bool? _IS_QA_NETWORK_ITEM;
        public virtual bool? IS_QA_NETWORK_ITEM
        {
            get
            {
                return this._IS_QA_NETWORK_ITEM;
            }
            set
            {
                this._IS_QA_NETWORK_ITEM = value;
            }
        }

        /// Column Comment...
        private string _QA_NETWORK_ITEM;
        public virtual string QA_NETWORK_ITEM
        {
            get
            {
                return this._QA_NETWORK_ITEM;
            }
            set
            {
                this._QA_NETWORK_ITEM = value;
            }
        }

        /// Column Comment...
        private bool? _IS_ABNORMAL_CONDITION;
        public virtual bool? IS_ABNORMAL_CONDITION
        {
            get
            {
                return this._IS_ABNORMAL_CONDITION;
            }
            set
            {
                this._IS_ABNORMAL_CONDITION = value;
            }
        }

        /// Column Comment...
        private string _ABNORMAL_CONDITION;
        public virtual string ABNORMAL_CONDITION
        {
            get
            {
                return this._ABNORMAL_CONDITION;
            }
            set
            {
                this._ABNORMAL_CONDITION = value;
            }
        }

        /// Column Comment...
        private bool? _IS_STANDARD_WORK;
        public virtual bool? IS_STANDARD_WORK
        {
            get
            {
                return this._IS_STANDARD_WORK;
            }
            set
            {
                this._IS_STANDARD_WORK = value;
            }
        }

        /// Column Comment...
        private string _STANDARD_WORK;
        public virtual string STANDARD_WORK
        {
            get
            {
                return this._STANDARD_WORK;
            }
            set
            {
                this._STANDARD_WORK = value;
            }
        }

        /// Column Comment...
        private bool? _IS_SKILL;
        public virtual bool? IS_SKILL
        {
            get
            {
                return this._IS_SKILL;
            }
            set
            {
                this._IS_SKILL = value;
            }
        }

        /// Column Comment...
        private string _SKILL;
        public virtual string SKILL
        {
            get
            {
                return this._SKILL;
            }
            set
            {
                this._SKILL = value;
            }
        }

        /// Column Comment...
        private bool? _IS_ENVIRONMENT;
        public virtual bool? IS_ENVIRONMENT
        {
            get
            {
                return this._IS_ENVIRONMENT;
            }
            set
            {
                this._IS_ENVIRONMENT = value;
            }
        }

        /// Column Comment...
        private string _ENVIRONMENT;
        public virtual string ENVIRONMENT
        {
            get
            {
                return this._ENVIRONMENT;
            }
            set
            {
                this._ENVIRONMENT = value;
            }
        }

        /// Column Comment...
        private string _FEEDBACK;
        public virtual string FEEDBACK
        {
            get
            {
                return this._FEEDBACK;
            }
            set
            {
                this._FEEDBACK = value;
            }
        }

        /// Column Comment...
        private DateTime? _NAV_UPDATE_DATE;
        public virtual DateTime? NAV_UPDATE_DATE
        {
            get
            {
                return this._NAV_UPDATE_DATE;
            }
            set
            {
                this._NAV_UPDATE_DATE = value;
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
