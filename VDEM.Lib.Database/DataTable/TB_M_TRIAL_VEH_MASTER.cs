using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Lib.Database
{
    public class TB_R_TRIAL_VEH_MASTER
    {
        public TB_R_TRIAL_VEH_MASTER()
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
        private decimal _PK_ID_VEHICLE;
        public virtual decimal PK_ID_VEHICLE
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
        private string _UPDATED_BY;
        public virtual string UPDATED_BY
        {
            get
            {
                return this._UPDATED_BY;
            }
            set
            {
                this._UPDATED_BY = value;
            }
        }

        /// Column Comment...
        private DateTime? _UPDATED_DATE;
        public virtual DateTime? UPDATED_DATE
        {
            get
            {
                return this._UPDATED_DATE;
            }
            set
            {
                this._UPDATED_DATE = value;
            }
        }

    }
}

