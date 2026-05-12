using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_R_HENKATEN_COLOR_DETAILS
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

        private decimal _PK_ID_COLOR;
        public decimal PK_ID_COLOR
        {
            get { return _PK_ID_COLOR; }
            set { _PK_ID_COLOR = value; }
        }

        private string _COLOR_NAME;
        public string COLOR_NAME
        {
            get { return _COLOR_NAME; }
            set { _COLOR_NAME = value; }
        }


        private decimal _PK_ID_MANUAL_SFX_MAP;
        public decimal PK_ID_MANUAL_SFX_MAP
        {
            get { return _PK_ID_MANUAL_SFX_MAP; }
            set { _PK_ID_MANUAL_SFX_MAP = value; }
        }
    }
}
