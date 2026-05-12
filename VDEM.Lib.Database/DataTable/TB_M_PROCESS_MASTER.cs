using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Lib.Database
{
    public class TB_M_PROCESS_MASTER
    {
        public TB_M_PROCESS_MASTER()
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
        private decimal _PK_ID_PITCH;
        public virtual decimal PK_ID_PITCH
        {
            get
            {
                return this._PK_ID_PITCH;
            }
            set
            {
                this._PK_ID_PITCH = value;
            }
        }

        /// Column Comment...
        private string _PROCESS_NAME;
        public virtual string PROCESS_NAME
        {
            get
            {
                return this._PROCESS_NAME;
            }
            set
            {
                this._PROCESS_NAME = value;
            }
        }

        /// Column Comment...
        private string _PROCESS_CODE;
        public virtual string PROCESS_CODE
        {
            get
            {
                return this._PROCESS_CODE;
            }
            set
            {
                this._PROCESS_CODE = value;
            }
        }

        /// Column Comment...
        private string _PROCESS_QR_CODE;
        public virtual string PROCESS_QR_CODE
        {
            get
            {
                return this._PROCESS_QR_CODE;
            }
            set
            {
                this._PROCESS_QR_CODE = value;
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
        private bool? _IS_MANDATORY;
        public virtual bool? IS_MANDATORY
        {
            get
            {
                return this._IS_MANDATORY;
            }
            set
            {
                this._IS_MANDATORY = value;
            }
        }


        /// Column Comment...

        //private string _RANK_CATEGORY;
        //public virtual string RANK_CATEGORY
        //{
        //    get
        //    {
        //        return this._RANK_CATEGORY;
        //    }
        //    set
        //    {
        //        this._RANK_CATEGORY = value;
        //    }
        //}

        /// Column Comment...

        private string _PROCESS_CATEGORY;
        public virtual string PROCESS_CATEGORY
        {
            get
            {
                return this._PROCESS_CATEGORY;
            }
            set
            {
                this._PROCESS_CATEGORY = value;
            }
        }

        /// Column Comment...
        private DateTime? _IS_MANDATORY_DATE;
        public virtual DateTime? IS_MANDATORY_DATE
        {
            get
            {
                return this._IS_MANDATORY_DATE;
            }
            set
            {
                this._IS_MANDATORY_DATE = value;
            }
        }

        /// Column Comment...
        private decimal? _PK_ID_MFG_PROCESS_CAT;
        public virtual decimal? PK_ID_MFG_PROCESS_CAT
        {
            get
            {
                return this._PK_ID_MFG_PROCESS_CAT;
            }
            set
            {
                this._PK_ID_MFG_PROCESS_CAT = value;
            }
        }
    }
}
