using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleManualMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.VehicleManualMaster
{
    public class PutVehicleManualListBL : BusinessLogicBC
    {
        public PutVehicleManualListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a list of Vehicle Manual
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleManualList(ref PutVehicleManualListIP ip, ref PutVehicleManualListOP op)
        {
            List<TB_M_MANUAL_SFX_MAP> tmpModelClrList = new List<TB_M_MANUAL_SFX_MAP>();
            for (int i = 0; i < ip.vehManualMaster.Count; i++)
            {
                ip.vehManualMaster[i].UPDATE_DATE = DateTime.Now;
                ip.vehManualMaster[i].CREATED_DATE = DateTime.Now;
                ip.vehManualMaster[i].IS_ACTIVE = true;
            }
            tmpModelClrList = ip.vehManualMaster;

            rc = dbc.Save(ref errorMessage, ref tmpModelClrList);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.vehManualMaster = tmpModelClrList;

            return rc;
        }
    }
}
