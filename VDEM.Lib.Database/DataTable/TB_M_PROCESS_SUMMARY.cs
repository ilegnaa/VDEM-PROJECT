using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_PROCESS_SUMMARY
    {
        public TB_M_PROCESS_SUMMARY()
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
        private int _PK_ID_PENDING_PROCESS;
        public virtual int PK_ID_PENDING_PROCESS
        {
            get
            {
                return this._PK_ID_PENDING_PROCESS;
            }
            set
            {
                this._PK_ID_PENDING_PROCESS = value;
            }
        }



        private int _PENDING_COUNT;
        public virtual int PENDING_COUNT
        {
            get
            {
                return this._PENDING_COUNT;
            }
            set
            {
                this._PENDING_COUNT = value;
            }
        }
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
    }
}
