using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_R_DEFECT_SUMMARY
    {
        public TB_R_DEFECT_SUMMARY()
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
        private double _PK_VEH_DEFECT_H;
        public virtual double PK_ID_VEH_DEFECT_H
        {
            get
            {
                return this._PK_VEH_DEFECT_H;
            }
            set
            {
                this._PK_VEH_DEFECT_H = value;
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
        private double _PK_ID_CHK_ITEM_PRIORITY;
        public virtual double PK_ID_CHK_ITEM_PRIORITY
        {
            get
            {
                return this._PK_ID_CHK_ITEM_PRIORITY;
            }
            set
            {
                this._PK_ID_CHK_ITEM_PRIORITY = value;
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
        private double _PK_ID_SUB_ASSEMBLY;
        public virtual double PK_ID_SUBASSEMBLY
        {
            get
            {
                return this._PK_ID_SUB_ASSEMBLY;
            }
            set
            {
                this._PK_ID_SUB_ASSEMBLY = value;
            }
        }
        private string _SUB_ASSEMBLY_PART_NUMBER;
        public virtual string SUB_ASSEMBLY_PART_NUMBER
        {
            get
            {
                return this._SUB_ASSEMBLY_PART_NUMBER;
            }
            set
            {
                this._SUB_ASSEMBLY_PART_NUMBER = value;
            }
        }
        private string _DEFECT_RANK_NAME;
        public virtual string DEFECT_RANK_NAME
        {
            get
            {
                return this._DEFECT_RANK_NAME;
            }
            set
            {
                this._DEFECT_RANK_NAME = value;
            }
        }
    }
}