using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{

    public class TB_R_HENKATEN_SUFFIX_DETAILS
    {
        private int _PK_ID;
        public int PK_ID
        {
            get { return _PK_ID; }
            set { _PK_ID = value; }
        }


        private int _PK_ID_HENKATEN;
        public int PK_ID_HENKATEN
        {
            get { return _PK_ID_HENKATEN; }
            set { _PK_ID_HENKATEN = value; }
        }



        private string _HENKATEN_NAME;
        public string HENKATEN_NAME
        {
            get { return _HENKATEN_NAME; }
            set { _HENKATEN_NAME = value; }
        }


        private decimal _PK_ID_SUFFIX;
        public decimal PK_ID_SUFFIX
        {
            get { return _PK_ID_SUFFIX; }
            set { _PK_ID_SUFFIX = value; }
        }
        private string _MANUAL_CODE;
        public string MANUAL_CODE
        {
            get { return _MANUAL_CODE; }
            set { _MANUAL_CODE = value; }
        }
        private decimal _PK_ID_MANUAL_SFX_MAP;
        public decimal PK_ID_MANUAL_SFX_MAP
        {
            get { return _PK_ID_MANUAL_SFX_MAP; }
            set { _PK_ID_MANUAL_SFX_MAP = value; }
        }


    }
}
