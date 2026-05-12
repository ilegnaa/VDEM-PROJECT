using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database
{
    public class TB_R_VEH_LOC_SCAN_HIST
    {
            public TB_R_VEH_LOC_SCAN_HIST()
            {
                
            }

            /// Column Comment...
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

            /// Column Comment...
            private decimal _PK_ID_VEHICLE;
            public virtual decimal PK_ID_VEHICLE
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

            /// Column Comment...
            private DateTime? _SCANNED_DATE;
            public virtual DateTime? SCANNED_DATE
            {
                get
                {
                    return this._SCANNED_DATE;
                }
                set
                {
                    this._SCANNED_DATE = value;
                }
            }

            /// Column Comment...
            private string _SCANNED_BY;
            public virtual string SCANNED_BY
            {
                get
                {
                    return this._SCANNED_BY;
                }
                set
                {
                    this._SCANNED_BY = value;
                }
            }

            /// Column Comment...
            private decimal _PK_ID_LOCATION;
            public virtual decimal PK_ID_LOCATION
        {
                get
                {
                    return this._PK_ID_LOCATION;
                }
                set
                {
                    this._PK_ID_LOCATION = value;
                }
            }

            /// Column Comment...
            private string _BAY_NO;
            public virtual string BAY_NO
            {
                get
                {
                    return this._BAY_NO;
                }
                set
                {
                    this._BAY_NO = value;
                }
            }

        }
    }
