using System;

namespace VDEM.Lib.Database
{
    public class TB_R_TARGET_VEH
    {
        public TB_R_TARGET_VEH()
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
        private string _DEFECT_1;
        public virtual string DEFECT_1
        {
            get
            {
                return this._DEFECT_1;
            }
            set
            {
                this._DEFECT_1 = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_2;
        public virtual string DEFECT_2
        {
            get
            {
                return this._DEFECT_2;
            }
            set
            {
                this._DEFECT_2 = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_3;
        public virtual string DEFECT_3
        {
            get
            {
                return this._DEFECT_3;
            }
            set
            {
                this._DEFECT_3 = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_4;
        public virtual string DEFECT_4
        {
            get
            {
                return this._DEFECT_4;
            }
            set
            {
                this._DEFECT_4 = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_5;
        public virtual string DEFECT_5
        {
            get
            {
                return this._DEFECT_5;
            }
            set
            {
                this._DEFECT_5 = value;
            }
        }

        /// Column Comment...
        private string _CURRENT_LOCATION;
        public virtual string CURRENT_LOCATION
        {
            get
            {
                return this._CURRENT_LOCATION;
            }
            set
            {
                this._CURRENT_LOCATION = value;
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
    }
}
