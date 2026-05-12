using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_HENKATEN_DETAILS
    {
       
            public TB_M_HENKATEN_DETAILS()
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
           
            private string _HENKATEN_NAME;
            public virtual string HENKATEN_NAME
            {
                get
                {
                    return this._HENKATEN_NAME;
                }
                set
                {
                    this._HENKATEN_NAME = value;
                }
            }
            private string _HENKATEN_REG_NO;
            public virtual string HENKATEN_REG_NO
            {
                get
                {
                    return this._HENKATEN_REG_NO;
                }
                set
                {
                    this._HENKATEN_REG_NO = value;
                }
            }
        private string _LINE_NAME;
            public virtual string LINE_NAME
            {
                get
                {
                    return this._LINE_NAME;
                }
                set
                {
                    this._LINE_NAME = value;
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
        private string _REGISTERED_BY;
            public virtual string REGISTERED_BY
        {
                get
                {
                    return this._REGISTERED_BY;
                }
                set
                {
                    this._REGISTERED_BY = value;
                }
            } 
        private string _DATE_TIME;
            public virtual string DATE_TIME
        {
                get
                {
                    return this._DATE_TIME;
                }
                set
                {
                    this._DATE_TIME = value;
                }
            }
        private string _BODY_NO;
            public virtual string BODY_NO
        {
                get
                {
                    return this._BODY_NO;
                }
                set
                {
                    this._BODY_NO = value;
                }
            } 
        private string _ASSY_NO;
            public virtual string ASSY_NO
        {
                get
                {
                    return this._ASSY_NO;
                }
                set
                {
                    this._ASSY_NO = value;
                }
            }
        private string _START_VIN_NO;
            public virtual string START_VIN_NO
        {
                get
                {
                    return this._START_VIN_NO;
                }
                set
                {
                    this._START_VIN_NO = value;
                }
            } 
        private string _SUFFIX;
            public virtual string SUFFIX
        {
                get
                {
                    return this._SUFFIX;
                }
                set
                {
                    this._SUFFIX = value;
                }
            } 
        private string _COLOR;
            public virtual string COLOR
        {
                get
                {
                    return this._COLOR;
                }
                set
                {
                    this._COLOR = value;
                }
            }
        private string _HENKATEN_DESCRIPTION;
        public virtual string HENKATEN_DESCRIPTION
        {
            get
            {
                return this._HENKATEN_DESCRIPTION;
            }
            set
            {
                this._HENKATEN_DESCRIPTION = value;
            }
        }

        private string _HENKATEN_CATEGORY;
            public virtual string HENKATEN_CATEGORY
            {
                get
                {
                    return this._HENKATEN_CATEGORY;
                }
                set
                {
                    this._HENKATEN_CATEGORY = value;
                }
            }
            private string _HENKATEN_CONDITION;
            public virtual string HENKATEN_CONDITION
            {
                get
                {
                    return this._HENKATEN_CONDITION;
                }
                set
                {
                    this._HENKATEN_CONDITION = value;
                }
            }
           
            private string _HENKATEN_STATUS;
            public virtual string HENKATEN_STATUS
        {
                get
                {
                    return this._HENKATEN_STATUS;
                }
                set
                {
                    this._HENKATEN_STATUS = value;
                }
            } 
        private string _PHOTO_PATH;
            public virtual string PHOTO_PATH
        {
                get
                {
                    return this._PHOTO_PATH;
                }
                set
                {
                    this._PHOTO_PATH = value;
                }
            }

        private decimal _SELECTION_CRITERIA;
        public virtual decimal SELECTION_CRITERIA
        {
            get
            {
                return this._SELECTION_CRITERIA;
            }
            set
            {
                this._SELECTION_CRITERIA = value;
            }
        }
        private decimal _PK_ID_PROCESS;
        public virtual decimal PK_ID_PROCESS
        {
            get
            {
                return this._PK_ID_PROCESS;
            }
            set
            {
                this._PK_ID_PROCESS = value;
            }
        }
        private double _PK_ID_HENKATEN;
        public virtual double PK_ID_HENKATEN
        {
            get
            {
                return this._PK_ID_HENKATEN;
            }
            set
            {
                this._PK_ID_HENKATEN = value;
            }
        }
        private int _IS_CLOSED;
        public virtual int IS_CLOSED
        {
            get
            {
                return this._IS_CLOSED;
            }
            set
            {
                this._IS_CLOSED = value;
            }
        }
        private decimal _IS_SUBLINE;
        public virtual decimal IS_SUBLINE
        {
            get
            {
                return this._IS_SUBLINE;
            }
            set
            {
                this._IS_SUBLINE = value;
            }
        }
        private string _SUB_ASSEMBLY_PART_NUMBER;
        public virtual string SUB_ASSEMBLY_PART_NUMBER
        {
            get
            {
                return this._SUB_ASSEMBLY_PART_NUMBER;
            }
            set
            {
                this._SUB_ASSEMBLY_PART_NUMBER = value;
            }
        }
        private string _Model;
        public virtual string Model
        {
            get
            {
                return this._Model;
            }
            set
            {
                this._Model = value;
            }
        }
        private string _Brand;
        public virtual string Brand
        {
            get
            {
                return this._Brand;
            }
            set
            {
                this._Brand = value;
            }
        }
    }
    }

