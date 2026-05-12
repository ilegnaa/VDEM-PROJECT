using System;

namespace VDEM.Lib.Database
{ 
    public class TB_R_HENKATEN_ACTION
    {
        public TB_R_HENKATEN_ACTION()
        {
        }

        /// <summary>
        /// Primary Key.
        /// </summary>
        private decimal _PK_ID;
        public virtual decimal PK_ID
        {
            get { return this._PK_ID; }
            set { this._PK_ID = value; }
        }

        /// <summary>
        /// Foreign Key to TB_R_HENKATEN_DETAILS.
        /// </summary>
        private decimal? _PK_ID_HENKATEN;
        public virtual decimal? PK_ID_HENKATEN
        {
            get { return this._PK_ID_HENKATEN; }
            set { this._PK_ID_HENKATEN = value; }
        }

        /// <summary>
        /// Foreign Key to TB_M_PROCESS_MASTER.
        /// </summary>
        private decimal? _PK_ID_PROCESS;
        public virtual decimal? PK_ID_PROCESS
        {
            get { return this._PK_ID_PROCESS; }
            set { this._PK_ID_PROCESS = value; }
        }

        /// <summary>
        /// Description of the action.
        /// </summary>
        private string _ACTION_DESCRIPTION;
        public virtual string ACTION_DESCRIPTION
        {
            get { return this._ACTION_DESCRIPTION; }
            set { this._ACTION_DESCRIPTION = value; }
        }

        /// <summary>
        /// Created by user.
        /// </summary>
        private string _CREATED_BY;
        public virtual string CREATED_BY
        {
            get { return this._CREATED_BY; }
            set { this._CREATED_BY = value; }
        }

        /// <summary>
        /// Creation date.
        /// </summary>
        private DateTime? _CREATED_DATE;
        public virtual DateTime? CREATED_DATE
        {
            get { return this._CREATED_DATE; }
            set { this._CREATED_DATE = value; }
        }

        /// <summary>
        /// Updated by user.
        /// </summary>
        private string _UPDATE_BY;
        public virtual string UPDATE_BY
        {
            get { return this._UPDATE_BY; }
            set { this._UPDATE_BY = value; }
        }

        /// <summary>
        /// Update date.
        /// </summary>
        private DateTime? _UPDATE_DATE;
        public virtual DateTime? UPDATE_DATE
        {
            get { return this._UPDATE_DATE; }
            set { this._UPDATE_DATE = value; }
        }

        /// <summary>
        /// Indicates whether the action is closed.
        /// </summary>
        private bool _IS_CLOSED;
        public virtual bool IS_CLOSED
        {
            get { return this._IS_CLOSED; }
            set { this._IS_CLOSED = value; }
        }

        private decimal _PK_ID_SHIFT;
        public virtual decimal PK_ID_SHIFT
        {
            get
            { return this._PK_ID_SHIFT; }
            set
            { this._PK_ID_SHIFT = value; }
        }
    }
}
