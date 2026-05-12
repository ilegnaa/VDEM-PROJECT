using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Lib.Database
{
    public class TB_M_KATASHIKI_MASTER
    {
        public TB_M_KATASHIKI_MASTER()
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
        private decimal _PK_ID_MODEL;
        public virtual decimal PK_ID_MODEL
        {
            get
            {
                return this._PK_ID_MODEL;
            }
            set
            {
                this._PK_ID_MODEL = value;
            }
        }

        /// Column Comment...
        private string _KATASHIKI_CD;
        public virtual string KATASHIKI_CD
        {
            get
            {
                return this._KATASHIKI_CD;
            }
            set
            {
                this._KATASHIKI_CD = value;
            }
        }

        //// Column Comment...
        //private decimal _PK_ID_ENGINE_TYPE;
        //public virtual decimal PK_ID_ENGINE_TYPE
        //{
        //    get
        //    {
        //        return this._PK_ID_ENGINE_TYPE;
        //    }
        //    set
        //    {
        //        this._PK_ID_ENGINE_TYPE = value;
        //    }
        //}

        //// Column Comment...
        //private decimal _PK_ID_BRAND_NAME;
        //public virtual decimal PK_ID_BRAND_NAME
        //{
        //    get
        //    {
        //        return this._PK_ID_BRAND_NAME;
        //    }
        //    set
        //    {
        //        this._PK_ID_BRAND_NAME = value;
        //    }
        //}

        //// Column Comment...
        //private decimal _PK_ID_TRANSMISSION_TYPE;
        //public virtual decimal PK_ID_TRANSMISSION_TYPE
        //{
        //    get
        //    {
        //        return this._PK_ID_TRANSMISSION_TYPE;
        //    }
        //    set
        //    {
        //        this._PK_ID_TRANSMISSION_TYPE = value;
        //    }
        //}

        //// Column Comment...
        //private decimal _PK_ID_DRIVE_TYPE;
        //public virtual decimal PK_ID_DRIVE_TYPE
        //{
        //    get
        //    {
        //        return this._PK_ID_DRIVE_TYPE;
        //    }
        //    set
        //    {
        //        this._PK_ID_DRIVE_TYPE = value;
        //    }
        //}

        //// Column Comment...
        //private decimal _PK_ID_HANDLE_TYPE;
        //public virtual decimal PK_ID_HANDLE_TYPE
        //{
        //    get
        //    {
        //        return this._PK_ID_HANDLE_TYPE;
        //    }
        //    set
        //    {
        //        this._PK_ID_HANDLE_TYPE = value;
        //    }
        //}

        //// Column Comment...
        //private decimal _PK_ID_FUEL_TYPE;
        //public virtual decimal PK_ID_FUEL_TYPE
        //{
        //    get
        //    {
        //        return this._PK_ID_FUEL_TYPE;
        //    }
        //    set
        //    {
        //        this._PK_ID_FUEL_TYPE = value;
        //    }
        //}

        //// Column Comment...
        //private decimal _PK_ID_GRADE_TYPE;
        //public virtual decimal PK_ID_GRADE_TYPE
        //{
        //    get
        //    {
        //        return this._PK_ID_GRADE_TYPE;
        //    }
        //    set
        //    {
        //        this._PK_ID_GRADE_TYPE = value;
        //    }
        //}

        //// Column Comment...
        //private decimal _PK_ID_DESTINATION;
        //public virtual decimal PK_ID_DESTINATION
        //{
        //    get
        //    {
        //        return this._PK_ID_DESTINATION;
        //    }
        //    set
        //    {
        //        this._PK_ID_DESTINATION = value;
        //    }
        //}

        //// Column Comment...
        //private decimal _PK_ID_EMISSION_TYPE;
        //public virtual decimal PK_ID_EMISSION_TYPE
        //{
        //    get
        //    {
        //        return this._PK_ID_EMISSION_TYPE;
        //    }
        //    set
        //    {
        //        this._PK_ID_EMISSION_TYPE = value;
        //    }
        //}

        // Column Comment...
        private string _DATA_SOURCE;
        public virtual string DATA_SOURCE
        {
            get
            {
                return this._DATA_SOURCE;
            }
            set
            {
                this._DATA_SOURCE = value;
            }
        }

        /// Column Comment...
        private string _UPLOAD_FILE_PATH;
        public virtual string UPLOAD_FILE_PATH
        {
            get
            {
                return this._UPLOAD_FILE_PATH;
            }
            set
            {
                this._UPLOAD_FILE_PATH = value;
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

    }
}

