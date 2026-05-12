using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionFrequencyMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.InspectionFrequencyMaster
{
    public class GetInspectionFreqMasterBL : BusinessLogicBC
    {
        public GetInspectionFreqMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch InspectionLocation master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing InspectionLocation master data</returns>
        public int GetInspectionFreqMaster(ref GetInspectionFreqMasterIP ip, ref GetInspectionFreqMasterOP op)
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

         


            List<TB_M_INSPECTION_FREQ_MASTER> tmpInspectionFreqMaster = new List<TB_M_INSPECTION_FREQ_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by INSPECTION_FREQUENCY_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspectionFreqMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspectionFreqMaster = tmpInspectionFreqMaster;

            return rc;
        }
    }
}
