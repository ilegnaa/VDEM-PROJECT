using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleManualMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.VehicleManualMaster
{
    public class PutVehicleManualNewBL : BusinessLogicBC
    {
        public PutVehicleManualNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a  Vehicle Manual.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleManualNew(ref PutVehicleManualNewIP ip, ref PutVehicleManualNewOP op)
        {
            if (ip.vehManualMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.vehManualMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_MANUAL_SFX_MAP> tmp = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where VEHICLE_MANUAL_CODE = '" + ip.vehManualMaster.VEHICLE_MANUAL_CODE + "'";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -5;
                op.returnMessage = "Duplicate Code Entry";
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_MANUAL_SFX_MAP> tmpVehicleManual = new List<TB_M_MANUAL_SFX_MAP>();
            ip.vehManualMaster.UPDATE_DATE = DateTime.Now;
            ip.vehManualMaster.CREATED_DATE = DateTime.Now;
            ip.vehManualMaster.IS_ACTIVE = true;
            tmpVehicleManual.Add(ip.vehManualMaster);

            rc = dbc.Save(ref errorMessage, ref tmpVehicleManual);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.vehManualMaster = tmpVehicleManual[0];
            return rc;
        }
    }
}
