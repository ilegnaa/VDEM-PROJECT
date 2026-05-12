using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelColorMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ModelColorMaster
{
    public class GetModalColorBasedonConBL : BusinessLogicBC
    {
        public GetModalColorBasedonConBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch ModalColor based on condition.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetModalColorBasedonCon(ref GetModalColorBasedonConIP ip, ref GetModalColorBasedonConOP op)
        {
            
            List<TB_M_MODEL_COLOR> tmpmap = new List<TB_M_MODEL_COLOR>();
            whereCondition = " Where PK_ID_PLANT = '" + ip.plantPkid + "'" +
                                " and PK_ID_MODEL = '" + ip.modelPkid + "'" +
                                " and PK_ID_KATASHIKI = '" + ip.katashikiPkid + "'" +
                                " and PK_ID_SUFFIX = '" + ip.suffixPkid + "'" +
                                " order by VEHICLE_COLOR_CODE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + op.returnMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.colorMaster = tmpmap;
            return rc;
        }
    }
}
