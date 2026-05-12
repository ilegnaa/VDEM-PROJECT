using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ManualMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ManualMaster
{
    public class GetManualMasterBL : BusinessLogicBC
    {
        public GetManualMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Manual master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Manual master data</returns>
        public int GetManualMaster(ref GetManualMasterIP ip, ref GetManualMasterOP op)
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
            List<TB_M_MANUAL_MASTER> tmpManualMaster = new List<TB_M_MANUAL_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by Manual_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpManualMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.ManualMaster = tmpManualMaster;

            return rc;
        }
    }
}
