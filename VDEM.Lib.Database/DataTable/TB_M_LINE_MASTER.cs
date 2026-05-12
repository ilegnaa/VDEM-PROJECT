using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Lib.Database
{
    public class TB_M_LINE_MASTER
    {
        public TB_M_LINE_MASTER()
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
        private decimal _PK_ID_COMPANY;
        public virtual decimal PK_ID_COMPANY
        {
            get
            {
                return this._PK_ID_COMPANY;
            }
            set
            {
                this._PK_ID_COMPANY = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_PLANT;
        public virtual decimal PK_ID_PLANT
        {
            get
            {
                return this._PK_ID_PLANT;
            }
            set
            {
                this._PK_ID_PLANT = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_DIVISION;
        public virtual decimal PK_ID_DIVISION
        {
            get
            {
                return this._PK_ID_DIVISION;
            }
            set
            {
                this._PK_ID_DIVISION = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_DEPT;
        public virtual decimal PK_ID_DEPT
        {
            get
            {
                return this._PK_ID_DEPT;
            }
            set
            {
                this._PK_ID_DEPT = value;
            }
        }

        /// Column Comment...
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

        /// Column Comment...
        private bool? _IS_ACTIVE;
        public virtual bool? IS_ACTIVE
        {
            get
            {
                return this._IS_ACTIVE;
            }
            set
            {
                this._IS_ACTIVE = value;
            }
        }

        /// Column Comment...
        private string _CREATED_BY;
        public virtual string CREATED_BY
        {
            get
            {
                return this._CREATED_BY;
            }
            set
            {
                this._CREATED_BY = value;
            }
        }

        /// Column Comment...
        private DateTime? _CREATED_DATE;
        public virtual DateTime? CREATED_DATE
        {
            get
            {
                return this._CREATED_DATE;
            }
            set
            {
                this._CREATED_DATE = value;
            }
        }

        /// Column Comment...
        private string _UPDATE_BY;
        public virtual string UPDATE_BY
        {
            get
            {
                return this._UPDATE_BY;
            }
            set
            {
                this._UPDATE_BY = value;
            }
        }

        /// Column Comment...
        private DateTime? _UPDATE_DATE;
        public virtual DateTime? UPDATE_DATE
        {
            get
            {
                return this._UPDATE_DATE;
            }
            set
            {
                this._UPDATE_DATE = value;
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

        /// Column Comment...
        private bool? _IS_MULTILINE;
        public virtual bool? IS_MULTILINE
        {
            get
            {
                return this._IS_MULTILINE;
            }
            set
            {
                this._IS_MULTILINE = value;
            }
        }

        /// Column Comment...
        private bool? _IS_MANDATORY;
        public virtual bool? IS_MANDATORY
        {
            get
            {
                return this._IS_MANDATORY;
            }
            set
            {
                this._IS_MANDATORY = value;
            }
        }

        /// Column Comment...
        private bool? _IS_DEFECT_STATUS_CHANGED;
        public virtual bool? IS_DEFECT_STATUS_CHANGED
        {
            get
            {
                return this._IS_DEFECT_STATUS_CHANGED;
            }
            set
            {
                this._IS_DEFECT_STATUS_CHANGED = value;
            }
        }

        /// Column Comment...
        private string _CHANGE_DEFECT_STATUS_TO;
        public virtual string CHANGE_DEFECT_STATUS_TO
        {
            get
            {
                return this._CHANGE_DEFECT_STATUS_TO;
            }
            set
            {
                this._CHANGE_DEFECT_STATUS_TO = value;
            }
        }

        /// Column Comment...
        private decimal _DISPLAY_SEQUENCE;
        public virtual decimal DISPLAY_SEQUENCE
        {
            get
            {
                return this._DISPLAY_SEQUENCE;
            }
            set
            {
                this._DISPLAY_SEQUENCE = value;
            }
        }

        /// Column Comment...
        private decimal _DEFECT_VALIDATION;
        public virtual decimal DEFECT_VALIDATION
        {
            get
            {
                return this._DEFECT_VALIDATION;
            }
            set
            {
                this._DEFECT_VALIDATION = value;
            }
        }

        /// Column Comment...
        private bool _IS_POSTPLANTISNP;
        public virtual bool IS_POSTPLANTISNP
        {
            get
            {
                return this._IS_POSTPLANTISNP;
            }
            set
            {
                this._IS_POSTPLANTISNP = value;
            }
        }

        /// Column Comment...
        private bool _IS_SUBLINE;
        public virtual bool IS_SUBLINE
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


        /// Column Comment...
        private bool _IS_COLOR_REQUIRED;
        public virtual bool IS_COLOR_REQUIRED
        {
            get
            {
                return this._IS_COLOR_REQUIRED;
            }
            set
            {
                this._IS_COLOR_REQUIRED = value;
            }
        }

        /// Column Comment...
        private bool _IS_HENKATEN_MANDATORY;
        public virtual bool IS_HENKATEN_MANDATORY
        {
            get
            {
                return this._IS_HENKATEN_MANDATORY;
            }
            set
            {
                this._IS_HENKATEN_MANDATORY = value;
            }
        }

    }
}

