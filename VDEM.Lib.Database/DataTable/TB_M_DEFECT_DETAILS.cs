using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_DEFECT_DETAILS
    {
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
        private string _PK_ID_USER;
        public virtual string PK_ID_USER
        {
            get
            {
                return this._PK_ID_USER;
            }
            set
            {
                this._PK_ID_USER = value;
            }
        }
        private string _PK_ID_VEHICLE;
        public virtual string PK_ID_VEHICLE
        {
            get
            {
                return this._PK_ID_VEHICLE;
            }
            set
            {
                this._PK_ID_VEHICLE = value;
            }
        }
        private string _PROCESS_CODE;
        public virtual string PROCESS_CODE
        {
            get
            {
                return this._PROCESS_CODE;
            }
            set
            {
                this._PROCESS_CODE = value;
            }
        }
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
        private decimal _DEFECT_TYPE;
        public virtual decimal DEFECT_TYPE
        {
            get
            {
                return this._DEFECT_TYPE;
            }
            set
            {
                this._DEFECT_TYPE = value;
            }
        }
        private decimal _PK_ID_SHOP;
        public virtual decimal PK_ID_SHOP
        {
            get
            {
                return this._PK_ID_SHOP;
            }
            set
            {
                this._PK_ID_SHOP = value;
            }
        }
        private decimal _PK_ID_CATEGORY;
        public virtual decimal PK_ID_CATEGORY
        {
            get
            {
                return this._PK_ID_CATEGORY;
            }
            set
            {
                this._PK_ID_CATEGORY = value;
            }
        }
        private decimal _PK_ID_AREA;
        public virtual decimal PK_ID_AREA
        {
            get
            {
                return this._PK_ID_AREA;
            }
            set
            {
                this._PK_ID_AREA = value;
            }
        }
        private decimal _PK_ID_RANK;
        public virtual decimal PK_ID_RANK
        {
            get
            {
                return this._PK_ID_RANK;
            }
            set
            {
                this._PK_ID_RANK = value;
            }
        }
        private string _FILE_PATH;
        public virtual string FILE_PATH
        {
            get
            {
                return this._FILE_PATH;
            }
            set
            {
                this._FILE_PATH = value;
            }
        }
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
    }
}
