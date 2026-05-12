using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Database
{
    public class TB_M_TYPEMASTER
    {
        private int _PK_ID;
        public int PK_ID
        {
            get { return _PK_ID; }
            set { _PK_ID = value; }
        }

        private string _TABLENAME;
        public string TABLENAME
        {
            get { return _TABLENAME; }
            set { _TABLENAME = value; }
        }

        private string _TYPEOFTYPEMASTER;
        public string TYPEOFTYPEMASTER
        {
            get { return _TYPEOFTYPEMASTER; }
            set { _TYPEOFTYPEMASTER = value; }
        }

        private bool _Is_Active;
        public bool Is_Active
        {
            get { return _Is_Active; }
            set { _Is_Active = value; }
        }
        private string _COLUMNNAME;
        public string COLUMNNAME
        {
            get { return _COLUMNNAME; }
            set { _COLUMNNAME = value; }
        }
    }
}
