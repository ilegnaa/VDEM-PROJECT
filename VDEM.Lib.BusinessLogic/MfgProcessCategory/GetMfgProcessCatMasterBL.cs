using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.MfgProcessCategory;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.MfgProcessCategory
{
    public class GetMfgProcessCatMasterBL : BusinessLogicBC
    {
        public GetMfgProcessCatMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch MfgProcessCatation master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing MfgProcessCatation master data</returns>
        public int GetMfgProcessCatMaster(ref GetMfgProcessCatMasterIP ip, ref GetMfgProcessCatMasterOP op)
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

            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;

            List<TB_M_MFG_PROCESS_CAT_MASTER> tmpMfgProcessMaster = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by MFG_PROCESS_CATAGORY_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMfgProcessMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.mfgProcessCatMaster = tmpMfgProcessMaster;

            return rc;
        }
    }
}
