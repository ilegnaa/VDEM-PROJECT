using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_M_SPEC_CONDITION
    {
        public TB_M_SPEC_CONDITION() { }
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
        private decimal _PK_ID_SPEC_CHECKITEM;
        public virtual decimal PK_ID_SPEC_CHECKITEM
        {
            get
            {
                return this._PK_ID_SPEC_CHECKITEM;
            }
            set
            {
                this._PK_ID_SPEC_CHECKITEM = value;
            }
        }
        private string _SPEC_CONDITION;
        public virtual string SPEC_CONDITION
        {
            get
            {
                return this._SPEC_CONDITION;
            }
            set
            {
                this._SPEC_CONDITION = value;
            }
        }
        private string _PHOTO_PATH;
        public virtual string PHOTO_PATH
        {
            get
            {
                return this._PHOTO_PATH;
            }
            set
            {
                this._PHOTO_PATH = value;
            }
        }
        private string _ADDED_SOURCE_TYPE;
        public virtual string ADDED_SOURCE_TYPE
        {
            get
            {
                return this._ADDED_SOURCE_TYPE;
            }
            set
            {
                this._ADDED_SOURCE_TYPE = value;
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
        private DateTime _CREATED_DATETIME;
        public virtual DateTime CREATED_DATETIME
        {
            get
            {
                return this._CREATED_DATETIME;
            }
            set
            {
                this._CREATED_DATETIME = value;
            }
        }
        private string _LAST_UPDATE_BY;
        public virtual string LAST_UPDATE_BY
        {
            get
            {
                return this._LAST_UPDATE_BY;
            }
            set
            {
                this._LAST_UPDATE_BY = value;
            }
        }
        private DateTime _LAST_UPDATE_DATETIME;
        public virtual DateTime LAST_UPDATE_DATETIME
        {
            get
            {
                return this._LAST_UPDATE_DATETIME;
            }
            set
            {
                this._LAST_UPDATE_DATETIME = value;
            }
        }
    }
}
