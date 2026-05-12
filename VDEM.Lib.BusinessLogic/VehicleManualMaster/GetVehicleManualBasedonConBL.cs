using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleManualMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.VehicleManualMaster
{
    public class GetVehicleManualBasedonConBL : BusinessLogicBC
    {
        public GetVehicleManualBasedonConBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch VehicleManual based on condition.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetVehicleManualBasedonCon(ref GetVehicleManualBasedonConIP ip, ref GetVehicleManualBasedonConOP op)
        {
            List<TB_M_MANUAL_SFX_MAP> tmpmap = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID_PLANT = '" + ip.plantPkid + "'" +
                                " and PK_ID_MODEL = '" + ip.modelPkid + "'" +
                                " and PK_ID_KATASHIKI = '" + ip.katashikiPkid + "'" +
                                " and PK_ID_SUFFIX = '" + ip.suffixPkid + "'" +
                                " order by VEHICLE_MANUAL_CODE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + op.returnMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.manualMaster = tmpmap;
            return rc;
        }
    }
}
