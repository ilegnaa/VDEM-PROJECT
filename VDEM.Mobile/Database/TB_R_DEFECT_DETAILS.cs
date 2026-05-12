using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_R_DEFECT_DETAILS
    {
            private int _PK_ID;
            public int PK_ID
            {
                get { return _PK_ID; }
                set { _PK_ID = value; }
            }

            private double _PK_ID_VEH_DEFECT_H;
            public double PK_ID_VEH_DEFECT_H
            {
                get { return _PK_ID_VEH_DEFECT_H; }
                set { _PK_ID_VEH_DEFECT_H = value; }
            }

            private double _PK_ID_VEHICLE;
            public double PK_ID_VEHICLE
            {
                get { return _PK_ID_VEHICLE; }
                set { _PK_ID_VEHICLE = value; }
            }

            private int _IS_VEHICLE_IN_QI;
            public int IS_VEHICLE_IN_QI
            {
                get { return _IS_VEHICLE_IN_QI; }
                set { _IS_VEHICLE_IN_QI = value; }
            }

            private string _VIN_NO;
            public string VIN_NO
            {
                get { return _VIN_NO; }
                set { _VIN_NO = value; }
            }

            private string _DEFECT_NO;
            public string DEFECT_NO
            {
                get { return _DEFECT_NO; }
                set { _DEFECT_NO = value; }
            }

            private string _BODY_ASSY_NO;
            public string BODY_ASSY_NO
            {
                get { return _BODY_ASSY_NO; }
                set { _BODY_ASSY_NO = value; }
            }

            private string _BODY_NO;
            public string BODY_NO
            {
                get { return _BODY_NO; }
                set { _BODY_NO = value; }
            }

            private string _SUFFIX_COLOR;
            public string SUFFIX_COLOR
            {
                get { return _SUFFIX_COLOR; }
                set { _SUFFIX_COLOR = value; }
            }

            private string _DECLARED_PROCESS;
            public string DECLARED_PROCESS
            {
                get { return _DECLARED_PROCESS; }
                set { _DECLARED_PROCESS = value; }
            }

            private string _REGISTERED_BY;
            public string REGISTERED_BY
            {
                get { return _REGISTERED_BY; }
                set { _REGISTERED_BY = value; }
            }

            private string _DATE_TIME;
            public string DATE_TIME
            {
                get { return _DATE_TIME; }
                set { _DATE_TIME = value; }
            }

            private string _DEFECT_DESCRIPTION;
            public string DEFECT_DESCRIPTION
            {
                get { return _DEFECT_DESCRIPTION; }
                set { _DEFECT_DESCRIPTION = value; }
            }

            private string _VEH_AREA;
            public string VEH_AREA
            {
                get { return _VEH_AREA; }
                set { _VEH_AREA = value; }
            }

            private string _RANK_RESP;
            public string RANK_RESP
            {
                get { return _RANK_RESP; }
                set { _RANK_RESP = value; }
            }

            private string _DEFECT_CATEGORY;
            public string DEFECT_CATEGORY
            {
                get { return _DEFECT_CATEGORY; }
                set { _DEFECT_CATEGORY = value; }
            }

            private string _DEFECT_PHOTO_PATH;
            public string DEFECT_PHOTO_PATH
            {
                get { return _DEFECT_PHOTO_PATH; }
                set { _DEFECT_PHOTO_PATH = value; }
            }
            private double _PK_ID_SUBASSEMBLY;
            public double PK_ID_SUBASSEMBLY
            {
                get { return _PK_ID_SUBASSEMBLY; }
                set { _PK_ID_SUBASSEMBLY = value; }
            }
            private string _SUB_ASSEMBLY_PART_NUMBER;
            public string SUB_ASSEMBLY_PART_NUMBER
            {
                get { return _SUB_ASSEMBLY_PART_NUMBER; }
                set { _SUB_ASSEMBLY_PART_NUMBER = value; }
            }
            private int _DECLARATION_TYPE;
            public int DECLARATION_TYPE
            {
                get { return _DECLARATION_TYPE; }
                set { _DECLARATION_TYPE = value; }
            } 
            private int _PK_ID_CHECKITEM;
            public int PK_ID_CHECKITEM
            {
                get { return _PK_ID_CHECKITEM; }
                set { _PK_ID_CHECKITEM = value; }
            }
        private string _SPEC_CONDITION;
        public string SPEC_CONDITION
        {
            get { return _SPEC_CONDITION; }
            set { _SPEC_CONDITION = value; }
        }
        private string _PHOTO_PATH;
        public string PHOTO_PATH
        {
            get { return _PHOTO_PATH; }
            set { _PHOTO_PATH = value; }
        }
        private string _SPEC_CHECK_ITEM_NAME;
        public string SPEC_CHECK_ITEM_NAME
        {
            get { return _SPEC_CHECK_ITEM_NAME; }
            set { _SPEC_CHECK_ITEM_NAME = value; }
        }
        private string _SPEC_CONDITION_LABEL; 
        public string SPEC_CONDITION_LABEL
        {
            get { return _SPEC_CONDITION_LABEL; }
            set { _SPEC_CONDITION_LABEL = value; }
        }
        private string _ACTUAL_CONDITION;
        public string ACTUAL_CONDITION
        {
            get { return _ACTUAL_CONDITION; }
            set { _ACTUAL_CONDITION = value; }
        }
        private decimal _PK_ID_SUB_ASSY_PART;
        public decimal PK_ID_SUB_ASSY_PART
        {
            get { return _PK_ID_SUB_ASSY_PART; }
            set { _PK_ID_SUB_ASSY_PART = value; }
        }
        private decimal _PK_ID_PROCESS;
        public decimal PK_ID_PROCESS
        {
            get { return _PK_ID_PROCESS; }
            set { _PK_ID_PROCESS = value; }
        }

    }
}

