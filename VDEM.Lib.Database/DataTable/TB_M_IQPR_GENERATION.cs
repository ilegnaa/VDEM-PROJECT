using System;

namespace VDEM.Lib.Database
{
    public class TB_M_IQPR_GENERATION
    {
        public TB_M_IQPR_GENERATION()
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
        private decimal _PK_ID_DEFECT_H;
        public virtual decimal PK_ID_DEFECT_H
        {
            get
            {
                return this._PK_ID_DEFECT_H;
            }
            set
            {
                this._PK_ID_DEFECT_H = value;
            }
        }

        /// Column Comment...
        private string _PLANT_NAME;
        public virtual string PLANT_NAME
        {
            get
            {
                return this._PLANT_NAME;
            }
            set
            {
                this._PLANT_NAME = value;
            }
        }

        /// Column Comment...
        private string _MODEL;
        public virtual string MODEL
        {
            get
            {
                return this._MODEL;
            }
            set
            {
                this._MODEL = value;
            }
        }

        /// Column Comment...
        private DateTime? _DEFECT_CREATED_DATE;
        public virtual DateTime? DEFECT_CREATED_DATE
        {
            get
            {
                return this._DEFECT_CREATED_DATE;
            }
            set
            {
                this._DEFECT_CREATED_DATE = value;
            }
        }

        /// Column Comment...
        private string _SHIFT;
        public virtual string SHIFT
        {
            get
            {
                return this._SHIFT;
            }
            set
            {
                this._SHIFT = value;
            }
        }

        /// Column Comment...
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

        /// Column Comment...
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

        /// Column Comment...
        private string _COLOUR;
        public virtual string COLOUR
        {
            get
            {
                return this._COLOUR;
            }
            set
            {
                this._COLOUR = value;
            }
        }

        /// Column Comment...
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

        /// Column Comment...
        private string _VIN;
        public virtual string VIN
        {
            get
            {
                return this._VIN;
            }
            set
            {
                this._VIN = value;
            }
        }

        /// Column Comment...
        private string _IQPR_NO;
        public virtual string IQPR_NO
        {
            get
            {
                return this._IQPR_NO;
            }
            set
            {
                this._IQPR_NO = value;
            }
        }

        /// Column Comment...
        private DateTime? _PROBLEM_DATE;
        public virtual DateTime? PROBLEM_DATE
        {
            get
            {
                return this._PROBLEM_DATE;
            }
            set
            {
                this._PROBLEM_DATE = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_RESP;
        public virtual string DEFECT_RESP
        {
            get
            {
                return this._DEFECT_RESP;
            }
            set
            {
                this._DEFECT_RESP = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_RANK;
        public virtual string DEFECT_RANK
        {
            get
            {
                return this._DEFECT_RANK;
            }
            set
            {
                this._DEFECT_RANK = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_IDENTIFIED_BY;
        public virtual string DEFECT_IDENTIFIED_BY
        {
            get
            {
                return this._DEFECT_IDENTIFIED_BY;
            }
            set
            {
                this._DEFECT_IDENTIFIED_BY = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_IDENTIFIED_LINE;
        public virtual string DEFECT_IDENTIFIED_LINE
        {
            get
            {
                return this._DEFECT_IDENTIFIED_LINE;
            }
            set
            {
                this._DEFECT_IDENTIFIED_LINE = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_VERIFIED_BY;
        public virtual string DEFECT_VERIFIED_BY
        {
            get
            {
                return this._DEFECT_VERIFIED_BY;
            }
            set
            {
                this._DEFECT_VERIFIED_BY = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_CATEGORY;
        public virtual string DEFECT_CATEGORY
        {
            get
            {
                return this._DEFECT_CATEGORY;
            }
            set
            {
                this._DEFECT_CATEGORY = value;
            }
        }

        /// Column Comment...
        private DateTime? _REPLY_DUE_DATE;
        public virtual DateTime? REPLY_DUE_DATE
        {
            get
            {
                return this._REPLY_DUE_DATE;
            }
            set
            {
                this._REPLY_DUE_DATE = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_TITLE;
        public virtual string DEFECT_TITLE
        {
            get
            {
                return this._DEFECT_TITLE;
            }
            set
            {
                this._DEFECT_TITLE = value;
            }
        }

        /// Column Comment...
        private string _ABNORMAL_CONDITION;
        public virtual string ABNORMAL_CONDITION
        {
            get
            {
                return this._ABNORMAL_CONDITION;
            }
            set
            {
                this._ABNORMAL_CONDITION = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_DESCRIPTION;
        public virtual string DEFECT_DESCRIPTION
        {
            get
            {
                return this._DEFECT_DESCRIPTION;
            }
            set
            {
                this._DEFECT_DESCRIPTION = value;
            }
        }

        /// Column Comment...
        private string _STANDARD;
        public virtual string STANDARD
        {
            get
            {
                return this._STANDARD;
            }
            set
            {
                this._STANDARD = value;
            }
        }

        /// Column Comment...
        private string _ACTUAL;
        public virtual string ACTUAL
        {
            get
            {
                return this._ACTUAL;
            }
            set
            {
                this._ACTUAL = value;
            }
        }

        /// Column Comment...
        private string _INFORMATION_GIVEN_TO;
        public virtual string INFORMATION_GIVEN_TO
        {
            get
            {
                return this._INFORMATION_GIVEN_TO;
            }
            set
            {
                this._INFORMATION_GIVEN_TO = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_IMAGE;
        public virtual string DEFECT_IMAGE
        {
            get
            {
                return this._DEFECT_IMAGE;
            }
            set
            {
                this._DEFECT_IMAGE = value;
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

        private string _SPEC_CONDITION;
        public virtual string SPEC_CONDITION
        {
            get
            {
                return this._SPEC_CONDITION;
            }
            set
            {
                this._SPEC_CONDITION= value;
            }
        }

    }
}
