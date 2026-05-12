using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.EmissionTypeMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.EmissionTypeMaster
{
    public class GetEmissionTypeMasterBL : BusinessLogicBC
    {
        public GetEmissionTypeMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Emission Type master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Emission Type master data</returns>
        public int GetEmissionTypeMaster(ref GetEmissionTypeMasterIP ip, ref GetEmissionTypeMasterOP op)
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

            List<TB_M_EMISSION_TYPE> tmpEmissionType = new List<TB_M_EMISSION_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by EMISSION_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.EmissionTypeMaster = tmpEmissionType;

            return rc;
        }
    }
}
