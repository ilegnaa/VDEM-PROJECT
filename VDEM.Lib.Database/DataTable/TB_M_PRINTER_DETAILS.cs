using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_PRINTER_DETAILS
    {
        public TB_M_PRINTER_DETAILS()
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
        private string _IP_ADDRESS;
        public virtual string IP_ADDRESS
        {
            get
            {
                return this._IP_ADDRESS;
            }
            set
            {
                this._IP_ADDRESS = value;
            }
        }
        /// Column Comment...
        private decimal _PORT;
        public virtual decimal PORT
        {
            get
            {
                return this._PORT;
            }
            set
            {
                this._PORT = value;
            }
        }
        /// Column Comment...
        private string _LINE_CODE;
        public virtual string LINE_CODE
        {
            get
            {
                return this._LINE_CODE;
            }
            set
            {
                this._LINE_CODE = value;
            }
        }

    }
}
