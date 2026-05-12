using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_UNDERBODY_PROCESS
    {
        public TB_M_UNDERBODY_PROCESS()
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
        private bool _IS_PREVIOUS_SCAN;
        public virtual bool IS_PREVIOUS_SCAN
        {
            get
            {
                return this._IS_PREVIOUS_SCAN;
            }
            set
            {
                this._IS_PREVIOUS_SCAN = value;
            }
        }
    }
}
