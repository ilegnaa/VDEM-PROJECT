using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DriveTypeMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DriveTypeMaster
{
    public class GetDriveTypeMasterBL : BusinessLogicBC
    {
        public GetDriveTypeMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Drive Type master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Drive Type master data</returns>
        public int GetDriveTypeMaster(ref GetDriveTypeMasterIP ip, ref GetDriveTypeMasterOP op)
        {
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;


            List<TB_M_DRIVE_TYPE> tmpDriveType = new List<TB_M_DRIVE_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DRIVE_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDriveType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.DriveTypeMaster = tmpDriveType;

            return rc;
        }
    }
}
