using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TargetVehicleUpload;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.TargetVehicleUpload
{
    public class PutTaregetVehicleBL : BusinessLogicBC
    {
        public PutTaregetVehicleBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new role master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTaregetVehicle(ref PutTaregetVehicleIP ip, ref PutTaregetVehicleOP op)
        {
            List<TB_R_TARGET_VEH> tmpTargetVehicleUploadList = new List<TB_R_TARGET_VEH>();
            for (int i = 0; i < ip.targetVehList.Count; i++)
            {
                ip.targetVehList[i].UPDATE_DATE = DateTime.Now;
                ip.targetVehList[i].CREATED_DATE = DateTime.Now;
            }
            tmpTargetVehicleUploadList = ip.targetVehList;

            rc = dbc.Save(ref errorMessage, ref tmpTargetVehicleUploadList);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.targetVehList = tmpTargetVehicleUploadList;


            return rc;
        }
    }
}
