using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.EngineTypeMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.EngineTypeMaster
{
    public class GetEngineTypeMasterBL : BusinessLogicBC
    {
        public GetEngineTypeMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Engine Type master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Engine Type master data</returns>
        public int GetEngineTypeMaster(ref GetEngineTypeMasterIP ip, ref GetEngineTypeMasterOP op)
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


            List<TB_M_ENGINE_TYPE> tmpEngineType = new List<TB_M_ENGINE_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by ENGINE_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEngineType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.engineTypeMaster = tmpEngineType;

            return rc;
        }
    }
}
