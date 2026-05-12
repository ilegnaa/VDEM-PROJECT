using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HandleTypeMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.HandleTypeMaster
{
    public class GetHandleTypeMasterBL : BusinessLogicBC
    {
        public GetHandleTypeMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Handle Type master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Handle Type master data</returns>
        public int GetHandleTypeMaster(ref GetHandleTypeMasterIP ip, ref GetHandleTypeMasterOP op)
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

            List<TB_M_HANDLE_TYPE> tmpHandleType = new List<TB_M_HANDLE_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by HANDLE_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHandleType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.HandleTypeMaster = tmpHandleType;

            return rc;
        }
    }
}
