using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleManualMaster;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.VehicleManualMaster
{
    public class GetVehicleManualListBL : BusinessLogicBC
    {
        public GetVehicleManualListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Vehicle Manual data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle Manual master data</returns>
        public int GetVehicleManualList(ref GetVehicleManualListIP ip, ref GetVehicleManualListOP op)
        {
            List<TB_M_MANUAL_SFX_MAP> tmpVehicleManual = new List<TB_M_MANUAL_SFX_MAP>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.manualCode != "")
            {
                whereCondition += " and VEHICLE_MANUAL_CODE = '" + ip.manualCode + "'";
            }

            if (ip.plantPKId != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantPKId;
            }

            if (ip.modelPkId != "ALL")
            {
                whereCondition += " and PK_ID_MODEL = " + ip.modelPkId;
            }

            if (ip.katashikiPkId != "ALL")
            {
                whereCondition += " and PK_ID_KATASHIKI = " + ip.katashikiPkId;
            }

            if (ip.suffixPkId != "ALL")
            {
                string whereCondition1 = " WHERE VEHICLE_SUFFIX_CODE = '" + ip.suffixPkId + "'";
                List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
                rc = dbc.Select(ref errorMessage, whereCondition1, ref tmpSuffix);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                string SfxPkIds = string.Join(",", tmpSuffix.Select(x => x.PK_ID).ToArray());
                whereCondition += " and PK_ID_SUFFIX IN ( " + SfxPkIds + " )";
            }

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by VEHICLE_MANUAL_CODE ASC";
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleManual);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.vehManualMaster = tmpVehicleManual;

            return rc;
        }
    }
}
