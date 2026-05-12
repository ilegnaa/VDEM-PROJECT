using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_FIREBASE_TOKEN
    {
        public TB_M_FIREBASE_TOKEN()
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
        private string _USER_ID;
        public virtual string USER_ID
        {
            get
            {
                return this._USER_ID;
            }
            set
            {
                this._USER_ID = value;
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
        private decimal _PK_ID_GROUP;
        public virtual decimal PK_ID_GROUP
        {
            get
            {
                return this._PK_ID_GROUP;
            }
            set
            {
                this._PK_ID_GROUP = value;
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
        private string _DEVICE_ID;
        public virtual string DEVICE_ID
        {
            get
            {
                return this._DEVICE_ID;
            }
            set
            {
                this._DEVICE_ID = value;
            }
        }
        /// Column Comment...
        private string _DEVICE_TOKEN;
        public virtual string DEVICE_TOKEN
        {
            get
            {
                return this._DEVICE_TOKEN;
            }
            set
            {
                this._DEVICE_TOKEN = value;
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
        private bool? _IS_QG_PENDING;
        public virtual bool? IS_QG_PENDING
        {
            get
            {
                return this._IS_QG_PENDING;
            }
            set
            {
                this._IS_QG_PENDING = value;
            }
        }



    }
}
