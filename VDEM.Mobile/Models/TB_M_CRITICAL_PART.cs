using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.Interface.VehicleTransaction;

namespace VDEM.Mobile.Models
{
    public class TB_M_CRITICAL_PART
    {
        public TB_M_CRITICAL_PART()
        {
            ENG_NO = string.Empty;
            VIN = string.Empty;
            KEY_NO = string.Empty;
            ENG_PREFIX = string.Empty;
            CNG_TANKID = string.Empty;
            FUEL_TYPE = string.Empty;
            VINMS = string.Empty;
            ENTRY_COUNT = 0;
            SUB_ASSY_PART_NUMBER = string.Empty ;
            APPLICABLE_ID = 0;


        }
        private string _ENG_NO;
        public virtual string ENG_NO
        {
            get
            {
                return this._ENG_NO;
            }
            set
            {
                this._ENG_NO = value;
            }
        }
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
        private string _KEY_NO;
        public virtual string KEY_NO
        {
            get
            {
                return this._KEY_NO;
            }
            set
            {
                this._KEY_NO = value;
            }
        }
        private string _ENG_PREFIX;
        public virtual string ENG_PREFIX
        {
            get
            {
                return this._ENG_PREFIX;
            }
            set
            {
                this._ENG_PREFIX = value;
            }
        }
        private string _CNG_TANKID;
        public virtual string CNG_TANKID
        {
            get
            {
                return this._CNG_TANKID;
            }
            set
            {
                this._CNG_TANKID = value;
            }
        }
        private string _FUEL_TYPE;
        public virtual string FUEL_TYPE
        {
            get
            {
                return this._FUEL_TYPE;
            }
            set
            {
                this._FUEL_TYPE = value;
            }
        }
        private string _VINMS;
        public virtual string VINMS
        {
            get
            {
                return this._VINMS;
            }
            set
            {
                this._VINMS = value;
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
        private int _ENTRY_COUNT;
        public virtual int ENTRY_COUNT
        {
            get
            {
                return this._ENTRY_COUNT;
            }
            set
            {
                this._ENTRY_COUNT = value;
            }
        }
        private string _SUB_ASSY_PART_NUMBER;
        public virtual string SUB_ASSY_PART_NUMBER
        {
            get
            {
                return this._SUB_ASSY_PART_NUMBER;
            }
            set
            {
                this._SUB_ASSY_PART_NUMBER = value;
            }
        } 
        private int _APPLICABLE_ID;
        public virtual int APPLICABLE_ID
        {
            get
            {
                return this._APPLICABLE_ID;
            }
            set
            {
                this._APPLICABLE_ID = value;
            }
        }
    }
}
