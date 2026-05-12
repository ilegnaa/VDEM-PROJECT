using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_M_MASTER_DATA_SYNC_COUNT
    {
        private int _MASTER_DATA_COUNT;
        public int MASTER_DATA_COUNT
        {
            get
            { return this._MASTER_DATA_COUNT; }
            set
            { _MASTER_DATA_COUNT = value; }
        }
       

        private int _IMAGE_COUNT;
        public int IMAGE_COUNT 
        {
            get
            { return this._IMAGE_COUNT; }
            set
            { _IMAGE_COUNT = value; }
        }

        private string _DEVICE_ID;
        public string DEVICE_ID
        {
            get
            { return this._DEVICE_ID; }
            set
            { _DEVICE_ID = value; }
        }
        private string _PLANT_CODE;
        public string PLANT_CODE
        {
            get
            { return this._PLANT_CODE; }
            set
            { _PLANT_CODE = value; }
        }

        private string _VERSION;
        public string VERSION
        {
            get { return this._VERSION; }
            set { _VERSION = value; }
        }
        private int _PK_ID_DIVISION;
        public int PK_ID_DIVISION
        {
            get
            { return this._PK_ID_DIVISION; }
            set
            { _PK_ID_DIVISION = value; }
        }
       
    }
}
