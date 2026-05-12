using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_M_INSP_CHECKITEM_PHOTOGRID
    {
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

        private decimal _PK_ID_CHECKITEM;
        public virtual decimal PK_ID_CHECKITEM
        {
            get
            {
                return this._PK_ID_CHECKITEM;
            }
            set
            {
                this._PK_ID_CHECKITEM = value;
            }
        }
        private decimal _PK_ID_ZONE;
        public virtual decimal PK_ID_ZONE
        {
            get
            {
                return this._PK_ID_ZONE;
            }
            set
            {
                this._PK_ID_ZONE = value;
            }
        }
        private decimal _ROW_SEQUENCE;
        public virtual decimal ROW_SEQUENCE
        {
            get
            {
                return this._ROW_SEQUENCE;
            }
            set
            {
                this._ROW_SEQUENCE = value;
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
        private int _ROW_RATIO;
        public virtual int ROW_RATIO
        {
            get
            {
                return this._ROW_RATIO;
            }
            set
            {
                this._ROW_RATIO = value;
            }
        }
    }
}
