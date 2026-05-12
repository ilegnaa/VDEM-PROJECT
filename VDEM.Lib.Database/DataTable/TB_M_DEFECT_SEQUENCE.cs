using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_DEFECT_SEQUENCE
    {
        public TB_M_DEFECT_SEQUENCE()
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
        private string _DEFECT_NO;
        public virtual string DEFECT_NO
        {
            get
            {
                return this._DEFECT_NO;
            }
            set
            {
                this._DEFECT_NO = value;
            }
        }

        /// Column Comment...
        private DateTime? _DEFECT_DATE;
        public virtual DateTime? DEFECT_DATE
        {
            get
            {
                return this._DEFECT_DATE;
            }
            set
            {
                this._DEFECT_DATE = value;
            }
        }

        /// Column Comment...
        private int _SEQ_NO;
        public virtual int SEQ_NO
        {
            get
            {
                return this._SEQ_NO;
            }
            set
            {
                this._SEQ_NO = value;
            }
        }
    }
}
