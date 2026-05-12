using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Lib.Database
{
    public class TB_M_USER_MASTER
    {
        public TB_M_USER_MASTER()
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
        private string _USER_ID;
        public virtual string USER_ID
        {
            get
            {
                return this._USER_ID;
            }
            set
            {
                this._USER_ID = value;
            }
        }

        /// Column Comment...
        private string _USER_PASSWORD;
        public virtual string USER_PASSWORD
        {
            get
            {
                return this._USER_PASSWORD;
            }
            set
            {
                this._USER_PASSWORD = value;
            }
        }

        /// Column Comment...
        private string _USER_FIRST_NAME;
        public virtual string USER_FIRST_NAME
        {
            get
            {
                return this._USER_FIRST_NAME;
            }
            set
            {
                this._USER_FIRST_NAME = value;
            }
        }

        /// Column Comment...
        private string _USER_LAST_NAME;
        public virtual string USER_LAST_NAME
        {
            get
            {
                return this._USER_LAST_NAME;
            }
            set
            {
                this._USER_LAST_NAME = value;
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
        private decimal _PK_ID_SHIFT;
        public virtual decimal PK_ID_SHIFT
        {
            get
            {
                return this._PK_ID_SHIFT;
            }
            set
            {
                this._PK_ID_SHIFT = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_USER_ROLE;
        public virtual decimal PK_ID_USER_ROLE
        {
            get
            {
                return this._PK_ID_USER_ROLE;
            }
            set
            {
                this._PK_ID_USER_ROLE = value;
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


        private decimal _PK_ID_USER_DEPARTMENT;
        public virtual decimal PK_ID_USER_DEPARTMENT
        {
            get
            {
                return this._PK_ID_USER_DEPARTMENT;
            }
            set
            {
                this._PK_ID_USER_DEPARTMENT = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_USER_DIVISON;
        public virtual decimal PK_ID_USER_DIVISON
        {
            get
            {
                return this._PK_ID_USER_DIVISON;
            }
            set
            {
                this._PK_ID_USER_DIVISON = value;
            }
        }



        /// Column Comment...
        private decimal _PK_ID_USER_LINE;
        public virtual decimal PK_ID_USER_LINE
        {
            get
            {
                return this._PK_ID_USER_LINE;
            }
            set
            {
                this._PK_ID_USER_LINE = value;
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
        private string _ACCESS_ROLE;
        public virtual string ACCESS_ROLE
        {
            get
            {
                return this._ACCESS_ROLE;
            }
            set
            {
                this._ACCESS_ROLE = value;
            }
        }
        /// Column Comment...
        private string _FUNCTIONALITY_ACCESS;
        public virtual string FUNCTIONALITY_ACCESS
        {
            get
            {
                return this._FUNCTIONALITY_ACCESS;
            }
            set
            {
                this._FUNCTIONALITY_ACCESS = value;
            }
        }
    }
}

