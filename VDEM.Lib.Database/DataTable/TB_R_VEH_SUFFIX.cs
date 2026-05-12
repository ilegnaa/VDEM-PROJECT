using System;

using System.Collections.Generic;

using System.Text;

namespace VDEM.Lib.Database

{

    public class TB_R_VEH_SUFFIX

    {

        public TB_R_VEH_SUFFIX()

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

        private string _SUFFIX_CD;

        public virtual string SUFFIX_CD

        {

            get

            {

                return this._SUFFIX_CD;

            }

            set

            {

                this._SUFFIX_CD = value;

            }

        }



    }

}