using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_M_PROCESS_MASTER_SYNC
    {
        public TB_M_PROCESS_MASTER_SYNC()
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
        private string _QUERY_STRING;
        public virtual string QUERY_STRING
        {
            get
            {
                return this._QUERY_STRING;
            }
            set
            {
                this._QUERY_STRING = value;
            }
        }
        private string _TABLE_NAME;
        public virtual string TABLE_NAME
        {
            get
            {
                return this._TABLE_NAME;
            }
            set
            {
                this._TABLE_NAME = value;
            }
        }
        private decimal _ID;
        public virtual decimal ID
        {
            get
            {
                return this._ID;
            }
            set
            {
                this._ID = value;
            }
        }
        private string _IMAGE_CONTENT;
        public virtual string IMAGE_CONTENT
        {
            get
            {
                return this._IMAGE_CONTENT;
            }
            set
            {
                this._IMAGE_CONTENT = value;
            }
        }
        private string _FILE_PATH;
        public virtual string FILE_PATH
        {
            get
            {
                return this._FILE_PATH;
            }
            set
            {
                this._FILE_PATH = value;
            }
        }
        private string _PLANT_CD;
        public virtual string PLANT_CD
        {
            get
            {
                return this._PLANT_CD;
            }
            set
            {
                this._PLANT_CD = value;
            }
        }
        private string _GROUP_ID;
        public virtual string GROUP_ID
        {
            get
            {
                return this._GROUP_ID;
            }
            set
            {
                this._GROUP_ID = value;
            }
        }
        private decimal? _PK_ID_DIVISION;
        public virtual decimal? PK_ID_DIVISION
        {
            get
            {
                return this._PK_ID_DIVISION;
            }
            set
            {
                this._PK_ID_DIVISION = value;
            }
        }

        private decimal? _SCHEDULE_PK_ID;
        public virtual decimal? SCHEDULE_PK_ID
        {
            get
            {
                return this._SCHEDULE_PK_ID;
            }
            set
            {
                this._SCHEDULE_PK_ID = value;
            }
        }

        private string _MODIFIED_FLAG;
        public virtual string MODIFIED_FLAG
        {
            get
            {
                return this._MODIFIED_FLAG;
            }
            set
            {
                this._MODIFIED_FLAG = value;
            }
        }
    }
}
