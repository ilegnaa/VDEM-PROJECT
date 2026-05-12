using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleManualMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.VehicleManualMaster
{
    public class PutVehicleManualEditBL : BusinessLogicBC
    {
        public PutVehicleManualEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Vehicle Manual master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleManualEdit(ref PutVehicleManualEditIP ip, ref PutVehicleManualEditOP op)
        {
            if (ip.vehManualMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.vehManualMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_MANUAL_SFX_MAP> tmpVehicleManual = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = "WHERE PK_ID = " + ip.vehManualMaster.PK_ID.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleManual);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpVehicleManual.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.vehManualMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (ip.vehManualMaster.VEHICLE_MANUAL_CODE != tmpVehicleManual[0].VEHICLE_MANUAL_CODE)
            {
                List<TB_M_MODEL_COLOR> tmp = new List<TB_M_MODEL_COLOR>();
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
            }

            tmpVehicleManual[0].PK_ID_PLANT = ip.vehManualMaster.PK_ID_PLANT;
            tmpVehicleManual[0].PK_ID_MODEL = ip.vehManualMaster.PK_ID_MODEL;
            tmpVehicleManual[0].PK_ID_KATASHIKI = ip.vehManualMaster.PK_ID_KATASHIKI;
            tmpVehicleManual[0].PK_ID_SUFFIX = ip.vehManualMaster.PK_ID_SUFFIX;
            tmpVehicleManual[0].VEHICLE_MANUAL_CODE = ip.vehManualMaster.VEHICLE_MANUAL_CODE;
            tmpVehicleManual[0].IS_ACTIVE = ip.vehManualMaster.IS_ACTIVE;
            tmpVehicleManual[0].UPDATE_BY = ip.vehManualMaster.UPDATE_BY;
            tmpVehicleManual[0].UPDATE_DATE = DateTime.Now;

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
