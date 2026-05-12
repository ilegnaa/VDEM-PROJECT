using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_UNDERBODY_PROCESS_VEHICLES
    {
        public TB_M_UNDERBODY_PROCESS_VEHICLES()
        {

        }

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
        private string _VEHICLE_INFO_CODE;
        public virtual string VEHICLE_INFO_CODE
        {
            get
            {
                return this._VEHICLE_INFO_CODE;
            }
            set
            {
                this._VEHICLE_INFO_CODE = value;
            }
        }
        /// Column Comment...
        private string _NEXT_VEHICLE_INFO_CODE;
        public virtual string NEXT_VEHICLE_INFO_CODE
        {
            get
            {
                return this._NEXT_VEHICLE_INFO_CODE;
            }
            set
            {
                this._NEXT_VEHICLE_INFO_CODE = value;
            }
        }

        /// Column Comment...
        private string _NEXT_1_VEHICLE_INFO_CODE;
        public virtual string NEXT_1_VEHICLE_INFO_CODE
        {
            get
            {
                return this._NEXT_1_VEHICLE_INFO_CODE;
            }
            set
            {
                this._NEXT_1_VEHICLE_INFO_CODE = value;
            }
        }
    }
}
