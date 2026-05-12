using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Lib.Database
{
    public class TB_M_DIVISION_MASTER
    {
        public TB_M_DIVISION_MASTER()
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
        private string _DIVISION_NAME;
        public virtual string DIVISION_NAME
        {
            get
            {
                return this._DIVISION_NAME;
            }
            set
            {
                this._DIVISION_NAME = value;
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
        private string _DIVISION_CODE;
        public virtual string DIVISION_CODE
        {
            get
            {
                return this._DIVISION_CODE;
            }
            set
            {
                this._DIVISION_CODE = value;
            }
        }

        private decimal? _PK_ID_DEFECT_RESP_SHOP;
        public virtual decimal? PK_ID_DEFECT_RESP_SHOP
        {
            get
            {
                return this._PK_ID_DEFECT_RESP_SHOP;
            }
            set
            {
                this._PK_ID_DEFECT_RESP_SHOP = value;
            }
        }

        private string _EMAIL;
        public virtual string EMAIL
        {
            get
            {
                return this._EMAIL;
            }
            set
            {
                this._EMAIL = value;
            }
        }

    }
}

