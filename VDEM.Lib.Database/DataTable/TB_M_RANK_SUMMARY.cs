using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_RANK_SUMMARY
    {
        public TB_M_RANK_SUMMARY()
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
        private int _PK_ID_DEFECT_RANK;
        public virtual int PK_ID_DEFECT_RANK
        {
            get
            {
                return this._PK_ID_DEFECT_RANK;
            }
            set
            {
                this._PK_ID_DEFECT_RANK = value;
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
        private string _RANK_NAME;
        public virtual string RANK_NAME
        {
            get
            {
                return this._RANK_NAME;
            }
            set
            {
                this._RANK_NAME = value;
            }
        }
     
    }
}
