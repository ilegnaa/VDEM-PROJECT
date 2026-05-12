using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_M_REPAIR_STATUS
    {
        private int _PK_ID;

        public int PK_ID
        {
            get { return _PK_ID; }
            set { _PK_ID = value; }
        }
        private string _REPAIR_LIST;

        public string REPAIR_LIST
        {
            get
            { return this._REPAIR_LIST; }
            set
            { _REPAIR_LIST = value; }
        }
        private int _DISPLAY_ORDER;

        public int DISPLAY_ORDER
        {
            get { return this._DISPLAY_ORDER; }
            set { this._DISPLAY_ORDER = value; }
        }
    }
}
