using System;

namespace VDEM.Lib.Database
{
    public class TB_R_CRITICAL_CHECKITEMS
    {
        public TB_R_CRITICAL_CHECKITEMS()
        {
        }

        private decimal _PK_ID;
        public virtual decimal PK_ID
        {
            get { return _PK_ID; }
            set { _PK_ID = value; }
        }

        private decimal _PK_ID_PLANT;
        public virtual decimal PK_ID_PLANT
        {
            get { return _PK_ID_PLANT; }
            set { _PK_ID_PLANT = value; }
        }

        private decimal _PK_ID_DIVISION;
        public virtual decimal PK_ID_DIVISION
        {
            get { return _PK_ID_DIVISION; }
            set { _PK_ID_DIVISION = value; }
        }

        private decimal _PK_ID_PROCESS;
        public virtual decimal PK_ID_PROCESS
        {
            get { return _PK_ID_PROCESS; }
            set { _PK_ID_PROCESS = value; }
        }

        private decimal _PK_ID_VEHICLE;
        public virtual decimal PK_ID_VEHICLE
        {
            get { return _PK_ID_VEHICLE; }
            set { _PK_ID_VEHICLE = value; }
        }

        private decimal _PK_ID_SUB_ASSY;
        public virtual decimal PK_ID_SUB_ASSY
        {
            get { return _PK_ID_SUB_ASSY; }
            set { _PK_ID_SUB_ASSY = value; }
        }

        private decimal _PK_ID_HENKATEN;
        public virtual decimal PK_ID_HENKATEN
        {
            get { return _PK_ID_HENKATEN; }
            set { _PK_ID_HENKATEN = value; }
        }

        private decimal _PK_ID_CHECKITEM;
        public virtual decimal PK_ID_CHECKITEM
        {
            get { return _PK_ID_CHECKITEM; }
            set { _PK_ID_CHECKITEM = value; }
        }

        private decimal _PK_ID_ABNORMAL_CONDITION;
        public virtual decimal PK_ID_ABNORMAL_CONDITION
        {
            get { return _PK_ID_ABNORMAL_CONDITION; }
            set { _PK_ID_ABNORMAL_CONDITION = value; }
        }

        private decimal _PK_ID_PROBLEM_SOURCE;
        public virtual decimal PK_ID_PROBLEM_SOURCE
        {
            get { return _PK_ID_PROBLEM_SOURCE; }
            set { _PK_ID_PROBLEM_SOURCE = value; }
        }

        private string _CREATED_BY;
        public virtual string CREATED_BY
        {
            get { return _CREATED_BY; }
            set { _CREATED_BY = value; }
        }

        private DateTime? _CREATED_DATE;
        public virtual DateTime? CREATED_DATE
        {
            get { return _CREATED_DATE; }
            set { _CREATED_DATE = value; }
        }

        private string _UPDATE_BY;
        public virtual string UPDATE_BY
        {
            get { return _UPDATE_BY; }
            set { _UPDATE_BY = value; }
        }

        private string _INSPECTED_BY;
        public virtual string INSPECTED_BY
        {
            get { return _INSPECTED_BY; }
            set { _INSPECTED_BY = value; }
        }

        private DateTime? _INSPECTED_DATE;
        public virtual DateTime? INSPECTED_DATE
        {
            get { return _INSPECTED_DATE; }
            set { _INSPECTED_DATE = value; }
        }

        //private bool? _IS_DEFECT_DECLARED;
        //public virtual bool? IS_DEFECT_DECLARED
        //{
        //    get { return _IS_DEFECT_DECLARED; }
        //    set { _IS_DEFECT_DECLARED = value; }
        //}

        private bool? _IS_PENDING_DECLARED;
        public virtual bool? IS_PENDING_DECLARED
        {
            get { return _IS_PENDING_DECLARED; }
            set { _IS_PENDING_DECLARED = value; }
        }

        private bool? _IS_SPEC_ITEM;
        public virtual bool? IS_SPEC_ITEM
        {
            get { return _IS_SPEC_ITEM; }
            set { _IS_SPEC_ITEM = value; }
        }
    }
}
