using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_M_CONFIGURATION
    {
        private int _PK_ID;
        public int PK_ID
        {
            get
            { return this._PK_ID; }
            set
            { _PK_ID = value; }
        }

        private string _PLANT_NAME;
        public string PLANT_NAME
        {
            get
            { return this._PLANT_NAME; }
            set
            { _PLANT_NAME = value; }
        }

        private int _PROCESS_CD_LENGTH;
        public int PROCESS_CD_LENGTH
        {
            get
            { return this._PROCESS_CD_LENGTH; }
            set
            { _PROCESS_CD_LENGTH = value; }
        }
        private int _VEHICLE_CD_LENGTH;
        public int VEHICLE_CD_LENGTH
        {
            get
            { return this._VEHICLE_CD_LENGTH; }
            set
            { _VEHICLE_CD_LENGTH = value; }
        }
        private int _PK_ID_CNG;
        public int PK_ID_CNG
        {
            get
            { return this._PK_ID_CNG; }
            set
            { _PK_ID_CNG = value; }
        }


        private int _PK_ID_EXPORT;
        public int PK_ID_EXPORT
        {
            get
            { return this._PK_ID_EXPORT; }
            set
            { _PK_ID_EXPORT = value; }
        }
        private int _VEHID_START_POSITION;
        public int VEHID_START_POSITION
        {
            get
            { return this._VEHID_START_POSITION; }
            set
            { _VEHID_START_POSITION = value; }
        }
        private int _VEHID_LENGTH;
        public int VEHID_LENGTH
        {
            get
            { return this._VEHID_LENGTH; }
            set
            { _VEHID_LENGTH = value; }
        }
        private int _BODYNO_START_POSITION;
        public int BODYNO_START_POSITION
        {
            get
            { return this._BODYNO_START_POSITION; }
            set
            { _BODYNO_START_POSITION = value; }
        }
        private int _BODYNO_LENGTH;
        public int BODYNO_LENGTH
        {
            get
            { return this._BODYNO_LENGTH; }
            set
            { _BODYNO_LENGTH = value; }
        }
        private int _SUFFIXCD_START_POSITION;
        public int SUFFIXCD_START_POSITION
        {
            get
            { return this._SUFFIXCD_START_POSITION; }
            set
            { _SUFFIXCD_START_POSITION = value; }
        }
        private int _SUFFIXCD_LENGTH;
        public int SUFFIXCD_LENGTH
        {
            get
            { return this._SUFFIXCD_LENGTH; }
            set
            { _SUFFIXCD_LENGTH = value; }
        }
        private int _VIN_START_POSITION;
        public int VIN_START_POSITION
        {
            get
            { return this._VIN_START_POSITION; }
            set
            { _VIN_START_POSITION = value; }
        }
        private int _VIN_LENGTH;
        public int VIN_LENGTH
        {
            get
            { return this._VIN_LENGTH; }
            set
            { _VIN_LENGTH = value; }
        }
        private int _COLORCD_START_POSITION;
        public int COLORCD_START_POSITION
        {
            get
            { return this._COLORCD_START_POSITION; }
            set
            { _COLORCD_START_POSITION = value; }
        }
        private int _COLORCD_LENGTH;
        public int COLORCD_LENGTH
        {
            get
            { return this._COLORCD_LENGTH; }
            set
            { _COLORCD_LENGTH = value; }
        }
        private int _MANUALCD_START_POSITION;
        public int MANUALCD_START_POSITION
        {
            get
            { return this._MANUALCD_START_POSITION; }
            set
            { _MANUALCD_START_POSITION = value; }
        }
        private int _MANUALCD_LENGTH;
        public int MANUALCD_LENGTH
        {
            get
            { return this._MANUALCD_LENGTH; }
            set
            { _MANUALCD_LENGTH = value; }
        }
        private int _PROCESS_CD_START_POSITION;
        public int PROCESS_CD_START_POSITION
        {
            get
            { return this._PROCESS_CD_START_POSITION; }
            set
            { _PROCESS_CD_START_POSITION = value; }
        }
        private int _PROCESS_CD_END_POSITION;
        public int PROCESS_CD_END_POSITION
        {
            get
            { return this._PROCESS_CD_END_POSITION; }
            set
            { _PROCESS_CD_END_POSITION = value; }
        }
        private int _LINE_CD_START_POSITION;
        public int LINE_CD_START_POSITION
        {
            get
            { return this._LINE_CD_START_POSITION; }
            set
            { _LINE_CD_START_POSITION = value; }
        }
        private int _LINE_CD_END_POSITION;
        public int LINE_CD_END_POSITION
        {
            get
            { return this._LINE_CD_END_POSITION; }
            set
            { _LINE_CD_END_POSITION = value; }
        }
        private int _IS_CNG_ACTIVE;
        public int IS_CNG_ACTIVE
        {
            get
            { return this._IS_CNG_ACTIVE; }
            set
            { _IS_CNG_ACTIVE = value; }
        }
        private int _IS_MANUAL_CD_PRESENT;
        public int IS_MANUAL_CD_PRESENT
        {
            get
            { return this._IS_MANUAL_CD_PRESENT; }
            set
            { _IS_MANUAL_CD_PRESENT = value; }
        }
        private string _Alt_Manual_Code;
        public string Alt_Manual_Code
        {
            get
            { return this._Alt_Manual_Code; }
            set
            { _Alt_Manual_Code = value; }
        }
        private string _GALC_VIN_LABEL;
        public string GALC_VIN_LABEL
        {
            get
            { return this._GALC_VIN_LABEL; }
            set
            { _GALC_VIN_LABEL = value; }
        }
        private int _LINE_CD_LENGTH;
        public int LINE_CD_LENGTH
        {
            get
            { return this._LINE_CD_LENGTH; }
            set
            { _LINE_CD_LENGTH = value; }
        }
        private int _GRP_CD_LENGTH;
        public int GRP_CD_LENGTH
        {
            get
            { return this._GRP_CD_LENGTH; }
            set
            { _GRP_CD_LENGTH = value; }
        }
        private int _LINE_CD_START_POS_LINEQR;
        public int LINE_CD_START_POS_LINEQR
        {
            get
            { return this._LINE_CD_START_POS_LINEQR; }
            set
            { _LINE_CD_START_POS_LINEQR = value; }
        }
        private int _LINE_CD_END_POS_LINEQR;
        public int LINE_CD_END_POS_LINEQR
        {
            get
            { return this._LINE_CD_END_POS_LINEQR; }
            set
            { _LINE_CD_END_POS_LINEQR = value; }
        }
        private int _LINE_CD_START_POS_GRPQR;
        public int LINE_CD_START_POS_GROUPQR
        {
            get
            { return this._LINE_CD_START_POS_GRPQR; }
            set
            { _LINE_CD_START_POS_GRPQR = value; }
        }
        private int _LINE_CD_END_POS_GRPQR;
        public int LINE_CD_END_POS_GRPQR
        {
            get
            { return this._LINE_CD_END_POS_GRPQR; }
            set
            { _LINE_CD_END_POS_GRPQR = value; }
        }
        private int _GRP_CD_START_POS_GRPQR;
        public int GRP_CD_START_POS_GROUPQR
        {
            get
            { return this._GRP_CD_START_POS_GRPQR; }
            set
            { _GRP_CD_START_POS_GRPQR = value; }
        }
        private int _GRP_CD_END_POS_GRPQR;
        public int GRP_CD_END_POS_GRPQR
        {
            get
            { return this._GRP_CD_END_POS_GRPQR; }
            set
            { _GRP_CD_END_POS_GRPQR = value; }
        }
        private int _PL_CD_START_POS_LINE_QR;
        public int PL_CD_START_POS_LINE_QR
        {
            get { return _PL_CD_START_POS_LINE_QR; }
            set { _PL_CD_START_POS_LINE_QR = value; }
        }

        private int _PL_CD_END_POS_LINE_QR;
        public int PL_CD_END_POS_LINE_QR
        {
            get { return _PL_CD_END_POS_LINE_QR; }
            set { _PL_CD_END_POS_LINE_QR = value; }
        }

        private int _PL_CD_START_POS_PROD_QR;
        public int PL_CD_START_POS_PROD_QR
        {
            get { return _PL_CD_START_POS_PROD_QR; }
            set { _PL_CD_START_POS_PROD_QR = value; }
        }

        private int _PL_CD_END_POS_PROD_QR;
        public int PL_CD_END_POS_PROD_QR
        {
            get { return _PL_CD_END_POS_PROD_QR; }
            set { _PL_CD_END_POS_PROD_QR = value; }
        }

        private int _PL_CD_START_POS_GRP_QR;
        public int PL_CD_START_POS_GRP_QR
        {
            get { return _PL_CD_START_POS_GRP_QR; }
            set { _PL_CD_START_POS_GRP_QR = value; }
        }

        private int _PL_CD_END_POS_GRP_QR;
        public int PL_CD_END_POS_GRP_QR
        {
            get { return _PL_CD_END_POS_GRP_QR; }
            set { _PL_CD_END_POS_GRP_QR = value; }
        }

        private string _PLANT_CODE;
        public string PLANT_CODE
        {
            get { return _PLANT_CODE; }
            set { _PLANT_CODE = value; }
        }

        private string _Alt_Color_Code;
        public string Alt_Color_Code
        {
            get
            { return this._Alt_Color_Code; }
            set
            { _Alt_Color_Code = value; }
        }

        private int _KATASHIKICD_START_POSITION;

        public int KATASHIKICD_START_POSITION

        {

            get

            { return this._KATASHIKICD_START_POSITION; }

            set

            { _KATASHIKICD_START_POSITION = value; }

        }

        private int _KATASHIKICD_LENGTH;

        public int KATASHIKICD_LENGTH

        {

            get

            { return this._KATASHIKICD_LENGTH; }

            set

            { _KATASHIKICD_LENGTH = value; }

        }

        private int _VEH_KATASHIKI_LENGTH;

        public int VEH_KATASHIKI_LENGTH

        {

            get

            { return this._VEH_KATASHIKI_LENGTH; }

            set

            { _VEH_KATASHIKI_LENGTH = value; }

        }
        private int _PK_ID_PROCESS_PENDING;

        public int PK_ID_PROCESS_PENDING

        {

            get

            { return this._PK_ID_PROCESS_PENDING; }

            set

            { _PK_ID_PROCESS_PENDING = value; }

        }
        private int _GRP_CD_POSITION;

        public int GRP_CD_POSITION

        {

            get

            { return this._GRP_CD_POSITION; }

            set

            { _GRP_CD_POSITION = value; }

        }
        private int _PROCESS_CD_POSITION;

        public int PROCESS_CD_POSITION

        {

            get

            { return this._PROCESS_CD_POSITION; }

            set

            { _PROCESS_CD_POSITION = value; }

        }
        private int _KATASHIKI_LENGTH;

        public int KATASHIKI_LENGTH
        {

            get

            { return this._KATASHIKI_LENGTH; }

            set

            { _KATASHIKI_LENGTH = value; }

        }
    }
}

