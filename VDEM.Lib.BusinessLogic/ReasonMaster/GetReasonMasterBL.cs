using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ReasonMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ReasonMaster
{
    public class GetReasonMasterBL : BusinessLogicBC
    {
        public GetReasonMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch def responsibilty shop master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing def responsibilty shop master data</returns>
        public int GetReasonMaster(ref GetReasonMasterIP ip, ref GetReasonMasterOP op)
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

            List<TB_M_DEFECT_RESP_MASTER> tmpResp = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DEFECT_RESP_SHOP_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.respMaster = tmpResp;

            return rc;
        }
    }
}
