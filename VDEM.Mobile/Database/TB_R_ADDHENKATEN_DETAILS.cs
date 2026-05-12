using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    
    public class TB_R_ADDHENKATEN_DETAILS
    {
        private int _PK_ID;
        public int PK_ID
        {
            get { return _PK_ID; }
            set { _PK_ID = value; }
        }
        private int _PK_ID_PROCESS;
        public int PK_ID_PROCESS
        {
            get { return _PK_ID_PROCESS; }
            set { _PK_ID_PROCESS = value; }
        }

        private string _HENKATEN_NAME;
        public string HENKATEN_NAME
        {
            get { return _HENKATEN_NAME; }
            set { _HENKATEN_NAME = value; }
        }

        private int _PK_ID_CATEGORY;
        public int PK_ID_CATEGORY
        {
            get { return _PK_ID_CATEGORY; }
            set { _PK_ID_CATEGORY = value; }
        }

        private int _PK_ID_CONDITION;
        public int PK_ID_CONDITION
        {
            get { return _PK_ID_CONDITION; }
            set { _PK_ID_CONDITION = value; }
        }

        private string _HENKATEN_ACTION;
        public string HENKATEN_ACTION
        {
            get { return _HENKATEN_ACTION; }
            set { _HENKATEN_ACTION = value; }
        }

        private string _HENKATEN_DESCRIPTION;
        public string HENKATEN_DESCRIPTION
        {
            get { return _HENKATEN_DESCRIPTION; }
            set { _HENKATEN_DESCRIPTION = value; }
        }

        private int _SELECTED_CRITERIA;
        public int SELECTED_CRITERIA
        {
            get { return _SELECTED_CRITERIA; }
            set { _SELECTED_CRITERIA = value; }
        }

        private string _SELECTED_TYPES;
        public string SELECTED_TYPES
        {
            get { return _SELECTED_TYPES; }
            set { _SELECTED_TYPES = value; }
        }

        private byte[] _HENKATEN_IMAGE_IN_BYTE;
        public byte[] HENKATEN_IMAGE_IN_BYTE
        {
            get { return _HENKATEN_IMAGE_IN_BYTE; }
            set { _HENKATEN_IMAGE_IN_BYTE = value; }
        }
        private int _isPredefinedHenkaten;
        public int IsPredefinedHenkaten
        {
            get { return _isPredefinedHenkaten; }
            set { _isPredefinedHenkaten = value; }
        }


    }
}

