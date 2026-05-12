using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_SHOP_DEFECT_COUNT
    {
        public TB_M_SHOP_DEFECT_COUNT()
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
        private int _PK_ID_DIVISION;

        public virtual int PK_ID_DIVISION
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
        private int _PK_ID_DEFECT_RESP;

        public virtual int PK_ID_DEFECT_RESP
        {
            get
            {
                return this._PK_ID_DEFECT_RESP;
            }
            set
            {
                this._PK_ID_DEFECT_RESP = value;
            }
        }

        private string _SHOP_NAME;
        public virtual string SHOP_NAME
        {
            get
            {
                return this._SHOP_NAME;
            }
            set
            {
                this._SHOP_NAME = value;
            }
        }
        private int _DEFECT_COUNT;
        public virtual int DEFECT_COUNT
        {
            get
            {
                return this._DEFECT_COUNT;
            }
            set
            {
                this._DEFECT_COUNT = value;
            }
        }

    }
}
