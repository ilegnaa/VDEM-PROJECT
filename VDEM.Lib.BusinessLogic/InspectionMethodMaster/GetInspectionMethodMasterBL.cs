using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionMethodMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.InspectionMethodMaster
{
    public class GetInspectionMethodMasterBL : BusinessLogicBC
    {
        public GetInspectionMethodMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch InspectionMethodation master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing InspectionMethodation master data</returns>
        public int GetInspectionMethodMaster(ref GetInspectionMethodMasterIP ip, ref GetInspectionMethodMasterOP op)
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

           

            List<TB_M_INSPECTION_METHOD_MASTER> tmpInspMethodMaster = new List<TB_M_INSPECTION_METHOD_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by INSPECTION_METHOD_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspMethodMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspMethodMaster = tmpInspMethodMaster;

            return rc;
        }
    }
}
