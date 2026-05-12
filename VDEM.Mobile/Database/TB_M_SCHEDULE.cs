using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_M_SCHEDULE
    {
        private int _PK_ID;
        public int PK_ID
        {
            get { return this._PK_ID; }
            set { _PK_ID = value; }
        }

        private int _PK_ID_PLANT;
        public int PK_ID_PLANT
        {
            get { return this._PK_ID_PLANT; }
            set { _PK_ID_PLANT = value; }
        }

        private int _PK_ID_DIVISION;
        public int PK_ID_DIVISION
        {
            get { return this._PK_ID_DIVISION; }
            set { _PK_ID_DIVISION = value; }
        }

      

        private string _SCHEDULE_DESCRIPTION;
        public string SCHEDULE_DESCRIPTION
        {
            get { return this._SCHEDULE_DESCRIPTION; }
            set { _SCHEDULE_DESCRIPTION = value; }
        }

        private string _SCHEDULE_IMPLIMENT_DATE;
        public string SCHEDULE_IMPLIMENT_DATE
        {
            get { return this._SCHEDULE_IMPLIMENT_DATE; }
            set { _SCHEDULE_IMPLIMENT_DATE = value; }
        }

        private string _SCHEDULE_IMPLIMENT_TIME;
        public string SCHEDULE_IMPLIMENT_TIME
        {
            get { return this._SCHEDULE_IMPLIMENT_TIME; }
            set { _SCHEDULE_IMPLIMENT_TIME = value; }
        }

        private int _PK_ID_VEHICLE;
        public int PK_ID_VEHICLE
        {
            get { return this._PK_ID_VEHICLE; }
            set { _PK_ID_VEHICLE = value; }
        }

        private int _PK_ID_SUBASSY;
        public int PK_ID_SUBASSY
        {
            get { return this._PK_ID_SUBASSY; }
            set { _PK_ID_SUBASSY = value; }
        }

        private string _MOBILE_SYNCH_DATETIME;
        public string MOBILE_SYNCH_DATETIME
        {
            get { return this._MOBILE_SYNCH_DATETIME; }
            set { _MOBILE_SYNCH_DATETIME = value; }
        }

        private bool _IS_ACTIVE;
        public bool IS_ACTIVE
        {
            get { return this._IS_ACTIVE; }
            set { _IS_ACTIVE = value; }
        }

        private string _MOBILE_SYNCH_STATUS;
        public string MOBILE_SYNCH_STATUS
        {
            get { return this._MOBILE_SYNCH_STATUS; }
            set { _MOBILE_SYNCH_STATUS = value; }
        }
        private decimal _PK_ID_PROCESS;
        public  decimal PK_ID_PROCESS
        {
            get { return this._PK_ID_PROCESS; }
            set { _PK_ID_PROCESS = value; }
        }
        private decimal _PK_ID_MODEL;
        public decimal PK_ID_MODEL
        {
            get { return this._PK_ID_MODEL; }
            set { _PK_ID_MODEL = value; }
        }
        private decimal _MAPPED_DATA_COUNT;
        public decimal MAPPED_DATA_COUNT
        {
            get { return this._MAPPED_DATA_COUNT; }
            set { _MAPPED_DATA_COUNT = value; }
        }
    }
}
