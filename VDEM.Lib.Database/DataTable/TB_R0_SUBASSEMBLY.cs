using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_R0_SUBASSEMBLY
    {
        public TB_R0_SUBASSEMBLY()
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
        private string _SUFFIX_CD;
        public virtual string SUFFIX_CD
        {
            get
            {
                return this._SUFFIX_CD;
            }
            set
            {
                this._SUFFIX_CD = value;
            }
        }

        /// Column Comment...
        private string _COLOR_CD;
        public virtual string COLOR_CD
        {
            get
            {
                return this._COLOR_CD;
            }
            set
            {
                this._COLOR_CD = value;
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
        private decimal _ASSEMBLY_SEQ_NO;
        public virtual decimal ASSEMBLY_SEQ_NO
        {
            get
            {
                return this._ASSEMBLY_SEQ_NO;
            }
            set
            {
                this._ASSEMBLY_SEQ_NO = value;
            }
        }
        private string _SUB_ASSEMBLY_PART_NUMBER;
        public virtual string SUB_ASSEMBLY_PART_NUMBER
        {
            get
            {
                return this.SUB_ASSEMBLY_PART_NUMBER;
            }
            set
            {
                this.SUB_ASSEMBLY_PART_NUMBER = value;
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
        private DateTime? _UPDATE_ON;
        public virtual DateTime? UPDATE_ON
        {
            get
            {
                return this._UPDATE_ON;
            }
            set
            {
                this._UPDATE_ON = value;
            }
        }
        /// Column Comment...
        private string _SUB_ASSY_QR_CODE;
        public virtual string SUB_ASSY_QR_CODE
        {
            get
            {
                return this._SUB_ASSY_QR_CODE;
            }
            set
            {
                this._SUB_ASSY_QR_CODE = value;
            }
        }
        /// Column Comment...
        private string _MANUAL_CD;
        public virtual string MANUAL_CD
        {
            get
            {
                return this._MANUAL_CD;
            }
            set
            {
                this._MANUAL_CD = value;
            }
        }
        private bool _IS_VEHICLE_IN_QI;
        public virtual bool IS_VEHICLE_IN_QI
        {
            get
            {
                return this._IS_VEHICLE_IN_QI;
            }
            set
            {
                this._IS_VEHICLE_IN_QI = value;
            }
        }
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
        private decimal _PK_ID_SUB_ASSY_PART_MASTER;
        public virtual decimal PK_ID_SUB_ASSY_PART_MASTER
        {
            get
            {
                return this._PK_ID_SUB_ASSY_PART_MASTER;
            }
            set
            {
                this._PK_ID_SUB_ASSY_PART_MASTER = value;
            }
        }
    }
}
