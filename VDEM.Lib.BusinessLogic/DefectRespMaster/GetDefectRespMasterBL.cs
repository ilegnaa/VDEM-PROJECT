using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectRespMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DefectRespMaster
{
    public class GetDefectRespMasterBL : BusinessLogicBC
    {
        public GetDefectRespMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch defectResp master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing defectResp master data</returns>
        public int GetDefectRespMaster(ref GetDefectRespMasterIP ip, ref GetDefectRespMasterOP op)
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

          

            List<TB_M_DEFECT_RESP_MASTER> tmpDefectResp = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectRespMaster = tmpDefectResp;

            return rc;
        }
    }
}
