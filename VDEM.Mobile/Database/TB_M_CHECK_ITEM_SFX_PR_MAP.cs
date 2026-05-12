using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_M_CHECK_ITEM_SFX_PR_MAP
    {
        public TB_M_CHECK_ITEM_SFX_PR_MAP() { }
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
        private decimal _PK_ID_MODEL;
        public virtual decimal PK_ID_MODEL
        {
            get
            {
                return this._PK_ID_MODEL;
            }
            set
            {
                this._PK_ID_MODEL = value;
            }
        }
        private decimal _PK_ID_KATASHIKI;
        public virtual decimal PK_ID_KATASHIKI
        {
            get
            {
                return this._PK_ID_KATASHIKI;
            }
            set
            {
                this._PK_ID_KATASHIKI = value;
            }
        }
        private decimal _PK_ID_SUFFIX;
        public virtual decimal PK_ID_SUFFIX
        {
            get
            {
                return this._PK_ID_SUFFIX;
            }
            set
            {
                this._PK_ID_SUFFIX = value;
            }
        }
        private decimal _PK_ID_COLOR;
        public virtual decimal PK_ID_COLOR
        {
            get
            {
                return this._PK_ID_COLOR;
            }
            set
            {
                this._PK_ID_COLOR = value;
            }
        }
        private decimal _PK_ID_AREA;
        public virtual decimal PK_ID_AREA
        {
            get
            {
                return this._PK_ID_AREA;
            }
            set
            {
                this._PK_ID_AREA = value;
            }
        }
        private decimal _AREA_SEQUENCE;
        public virtual decimal AREA_SEQUENCE
        {
            get
            {
                return this._AREA_SEQUENCE;
            }
            set
            {
                this._AREA_SEQUENCE = value;
            }
        }
        private decimal _PK_ID_INSP_CHECK_ITEM;
        public virtual decimal PK_ID_INSP_CHECK_ITEM
        {
            get
            {
                return this._PK_ID_INSP_CHECK_ITEM;
            }
            set
            {
                this._PK_ID_INSP_CHECK_ITEM = value;
            }
        }
        private decimal _INSP_CHECK_ITEM_SEQUENCE;
        public virtual decimal INSP_CHECK_ITEM_SEQUENCE
        {
            get
            {
                return this._INSP_CHECK_ITEM_SEQUENCE;
            }
            set
            {
                this._INSP_CHECK_ITEM_SEQUENCE = value;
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
        private DateTime _UPDATE_DATE;
        public virtual DateTime UPDATE_DATE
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
