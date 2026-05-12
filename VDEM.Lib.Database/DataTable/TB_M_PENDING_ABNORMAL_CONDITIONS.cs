using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_PENDING_ABNORMAL_CONDITIONS
    {
        public TB_M_PENDING_ABNORMAL_CONDITIONS()
        {
        }
        private decimal _PK_ID;
        public virtual decimal PK_ID
        {
            get { return this._PK_ID; }
            set { this._PK_ID = value; }
        }

        private decimal _PK_ID_ABNORMAL_CONDITION;
        public virtual decimal PK_ID_ABNORMAL_CONDITION
        {
            get { return this._PK_ID_ABNORMAL_CONDITION; }
            set { this._PK_ID_ABNORMAL_CONDITION = value; }
        }

        private decimal _PK_ID_CHECK_ITEM;
        public virtual decimal PK_ID_CHECK_ITEM
        {
            get { return this._PK_ID_CHECK_ITEM; }
            set { this._PK_ID_CHECK_ITEM = value; }
        } 
        private decimal _PK_ID_PROBLEM_SRC;
        public virtual decimal PK_ID_PROBLEM_SRC
        {
            get { return this._PK_ID_PROBLEM_SRC; }
            set { this._PK_ID_PROBLEM_SRC = value; }
        }


    }
}

