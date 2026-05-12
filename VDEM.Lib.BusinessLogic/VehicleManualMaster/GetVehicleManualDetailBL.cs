using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleManualMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.VehicleManualMaster
{
    public class GetVehicleManualDetailBL : BusinessLogicBC
    {
        public GetVehicleManualDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Vehicle Manual.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle Manual data</returns>
        public int GetVehicleManualDetail(ref GetVehicleManualDetailIP ip, ref GetVehicleManualDetailOP op)
        {
            TB_M_MANUAL_SFX_MAP tmpVehicleManual = new TB_M_MANUAL_SFX_MAP();
            whereCondition = " Where PK_ID = " + ip.pkId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleManual);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.vehManualMaster = tmpVehicleManual;

            List<TB_M_MANUAL_SFX_MAP> tmpmap = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID_PLANT = '" + tmpVehicleManual.PK_ID_PLANT + "'" +
                                " and PK_ID_MODEL = '" + tmpVehicleManual.PK_ID_MODEL + "'" +
                                " and PK_ID_KATASHIKI = '" + tmpVehicleManual.PK_ID_KATASHIKI + "'" +
                                " and PK_ID_SUFFIX = '" + tmpVehicleManual.PK_ID_SUFFIX + "'" +
                                " and IS_ACTIVE = 1 " +
                                " order by VEHICLE_MANUAL_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.ManualCodes = tmpmap;

            return rc;
        }
    }
}
