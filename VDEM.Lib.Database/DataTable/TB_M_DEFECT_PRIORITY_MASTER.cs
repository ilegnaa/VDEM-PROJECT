using System;

namespace VDEM.Lib.Database
{
    public class TB_M_DEFECT_PRIORITY_MASTER
    {
        public TB_M_DEFECT_PRIORITY_MASTER()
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
        private string _DEFECT_PRIORITY_CODE;
        public virtual string DEFECT_PRIORITY_CODE
        {
            get
            {
                return this._DEFECT_PRIORITY_CODE;
            }
            set
            {
                this._DEFECT_PRIORITY_CODE = value;
            }
        }

        /// Column Comment...
        private string _DEFECT_PRIORITY_NAME;
        public virtual string DEFECT_PRIORITY_NAME
        {
            get
            {
                return this._DEFECT_PRIORITY_NAME;
            }
            set
            {
                this._DEFECT_PRIORITY_NAME = value;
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


    }
}
