using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_R_INSP_MISS_VEHICLES
    {
        public TB_R_INSP_MISS_VEHICLES() { }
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
        private double _PK_ID_VEHICLE;
        public virtual double PK_ID_VEHICLE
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
        private double _PK_ID_SUB_ASSY;
        public virtual double PK_ID_SUB_ASSY
        {
            get
            {
                return this._PK_ID_SUB_ASSY;
            }
            set
            {
                this._PK_ID_SUB_ASSY = value;
            }
        }

        private string _VIN_NO;
        public virtual string VIN_NO
        {
            get
            {
                return this._VIN_NO;
            }
            set
            {
                this._VIN_NO = value;
            }
        }
        private string _SUB_ASSY_PART_NO;
        public virtual string SUB_ASSY_PART_NO
        {
            get
            {
                return this._SUB_ASSY_PART_NO;
            }
            set
            {
                this._SUB_ASSY_PART_NO = value;
            }
        }
        
    }
}
