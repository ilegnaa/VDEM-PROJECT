using System;

namespace VDEM.Lib.Database
{
    public class TB_M_PROCESS_AB_COND_MAP
    {
    public TB_M_PROCESS_AB_COND_MAP()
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

        /// Column Comment...
        private decimal _PK_ID_DEPT;
        public virtual decimal PK_ID_DEPT
        {
            get
            {
                return this._PK_ID_DEPT;
            }
            set
            {
                this._PK_ID_DEPT = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_LINE;
        public virtual decimal PK_ID_LINE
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
        private decimal _PK_ID_PROCESS;
        public virtual decimal PK_ID_PROCESS
        {
            get
            {
                return this._PK_ID_PROCESS;
            }
            set
            {
                this._PK_ID_PROCESS = value;
            }
        }

     
        /// Column Comment...
        private decimal _PK_ID_CHECK_ITEM;
        public virtual decimal PK_ID_CHECK_ITEM
        {
            get
            {
                return this._PK_ID_CHECK_ITEM;
            }
            set
            {
                this._PK_ID_CHECK_ITEM = value;
            }

        }

        /// Column Comment...
        private decimal _PK_ID_ABNORMAL_GROUP;
        public virtual decimal PK_ID_ABNORMAL_GROUP
        {
            get
            {
                return this._PK_ID_ABNORMAL_GROUP;
            }
            set
            {
                this._PK_ID_ABNORMAL_GROUP = value;
            }

        }

        /// Column Comment...
        private decimal _PK_ID_ABNORMAL_CONDITION;
        public virtual decimal PK_ID_ABNORMAL_CONDITION
        {
            get
            {
                return this._PK_ID_ABNORMAL_CONDITION;
            }
            set
            {
                this._PK_ID_ABNORMAL_CONDITION = value;
            }

        }

        /// Column Comment...
        private decimal _CHECK_ITEM_SEQUENCE;
        public virtual decimal CHECK_ITEM_SEQUENCE
        {
            get
            {
                return this._CHECK_ITEM_SEQUENCE;
            }
            set
            {
                this._CHECK_ITEM_SEQUENCE = value;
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
        private bool _IS_MAPPED;
        public virtual bool IS_MAPPED
        {
            get
            {
                return this._IS_MAPPED;
            }
            set
            {
                this._IS_MAPPED = value;
            }
        }

        /// Column Comment...
        private bool _IS_PROBLEM_SOURCE;
        public virtual bool IS_PROBLEM_SOURCE
        {
            get
            {
                return this._IS_PROBLEM_SOURCE;
            }
            set
            {
                this._IS_PROBLEM_SOURCE = value;
            }
        }


        /// Column Comment...
        private bool _IS_SHOP_QG;
        public virtual bool IS_SHOP_QG
        {
            get
            {
                return this._IS_SHOP_QG;
            }
            set
            {
                this._IS_SHOP_QG = value;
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
