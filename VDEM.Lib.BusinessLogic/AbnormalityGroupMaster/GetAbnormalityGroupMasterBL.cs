using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AbnormalityGroupMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.AbnormalityGroupMaster
{
    public class GetAbnormalityGroupMasterBL : BusinessLogicBC
    {
        public GetAbnormalityGroupMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Abnormal group master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Abnormal group master data</returns>
        public int GetAbnormalityGroupMaster(ref GetAbnormalityGroupMasterIP ip, ref GetAbnormalityGroupMasterOP op)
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

            //List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            //whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}
            //op.divisionMaster = tmpDivision;  

            List<TB_M_ABNORMAL_GROUP> tmpAbnormalGroup = new List<TB_M_ABNORMAL_GROUP>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by ABNORMAL_GROUP_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormalGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalityGroupMaster = tmpAbnormalGroup;

            return rc;
        }
    }
}
