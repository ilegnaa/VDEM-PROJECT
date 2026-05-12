using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    class TB_M_RABBITCHASE_FAMILY_PROCESS
    {
        public TB_M_RABBITCHASE_FAMILY_PROCESS()
        {
        }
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
        private decimal _PK_ID_DEPARTMENT;
        public virtual decimal PK_ID_DEPARTMENT
        {
            get
            {
                return this._PK_ID_DEPARTMENT;
            }
            set
            {
                this._PK_ID_DEPARTMENT = value;
            }
        }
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
        private string _FAMILY_NAME;
        public virtual string FAMILY_NAME
        {
            get
            {
                return this._FAMILY_NAME;
            }
            set
            {
                this._FAMILY_NAME = value;
            }
        }
        private decimal _PROCESS_ORDER;
        public virtual decimal PROCESS_ORDER
        {
            get
            {
                return this._PROCESS_ORDER;
            }
            set
            {
                this._PROCESS_ORDER = value;
            }
        }
        private string _SL_NO;
        public virtual string SL_NO
        {
            get
            {
                return this._SL_NO;
            }
            set
            {
                this._SL_NO = value;
            }
        }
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
    }
}
