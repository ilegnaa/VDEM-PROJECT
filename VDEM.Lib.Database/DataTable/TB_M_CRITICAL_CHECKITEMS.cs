using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_CRITICAL_CHECKITEMS
    {
        public TB_M_CRITICAL_CHECKITEMS()
        {
        }

        private decimal _PK_ID;
        public virtual decimal PK_ID
        {
            get { return this._PK_ID; }
            set { this._PK_ID = value; }
        }

        private decimal _PK_ID_HENKATEN;
        public virtual decimal PK_ID_HENKATEN
        {
            get { return this._PK_ID_HENKATEN; }
            set { this._PK_ID_HENKATEN = value; }
        }

        private string _HENKATEN_NAME;
        public virtual string HENKATEN_NAME
        {
            get { return this._HENKATEN_NAME; }
            set { this._HENKATEN_NAME = value; }
        }

        private decimal _PK_ID_CHECKITEM;
        public virtual decimal PK_ID_CHECKITEM
        {
            get { return this._PK_ID_CHECKITEM; }
            set { this._PK_ID_CHECKITEM = value; }
        }

        private string _CHECKITEM_NAME;
        public virtual string CHECKITEM_NAME
        {
            get { return this._CHECKITEM_NAME; }
            set { this._CHECKITEM_NAME = value; }
        }

        private decimal _PK_ID_ABNORMAL_CONDITION;
        public virtual decimal PK_ID_ABNORMAL_CONDITION
        {
            get { return this._PK_ID_ABNORMAL_CONDITION; }
            set { this._PK_ID_ABNORMAL_CONDITION = value; }
        }

        private string _ABNORMAL_CONDITION;
        public virtual string ABNORMAL_CONDITION
        {
            get { return this._ABNORMAL_CONDITION; }
            set { this._ABNORMAL_CONDITION = value; }
        }

        private decimal _PK_ID_PROBLEM_SOURCE;
        public virtual decimal PK_ID_PROBLEM_SOURCE
        {
            get { return this._PK_ID_PROBLEM_SOURCE; }
            set { this._PK_ID_PROBLEM_SOURCE = value; }
        }

        private decimal _PK_ID_PROCESS;
        public virtual decimal PK_ID_PROCESS
        {
            get { return this._PK_ID_PROCESS; }
            set { this._PK_ID_PROCESS = value; }
        }

        private string _PROCESS_NAME;
        public virtual string PROCESS_NAME
        {
            get { return this._PROCESS_NAME; }
            set { this._PROCESS_NAME = value; }
        }

        private decimal _PK_ID_CHEKITEM_GR_ABR_CON;
        public virtual decimal PK_ID_CHEKITEM_GR_ABR_CON
        {
            get { return this._PK_ID_CHEKITEM_GR_ABR_CON; }
            set { this._PK_ID_CHEKITEM_GR_ABR_CON = value; }
        } 
        private decimal _PK_ID_AREA;
        public virtual decimal PK_ID_AREA
        {
            get { return this._PK_ID_AREA; }
            set { this._PK_ID_AREA = value; }
        } 
        private decimal _PK_ID_DEFECT_PRIORITY;
        public virtual decimal PK_ID_DEFECT_PRIORITY
        {
            get { return this._PK_ID_DEFECT_PRIORITY; }
            set { this._PK_ID_DEFECT_PRIORITY = value; }
        }


    }
}
