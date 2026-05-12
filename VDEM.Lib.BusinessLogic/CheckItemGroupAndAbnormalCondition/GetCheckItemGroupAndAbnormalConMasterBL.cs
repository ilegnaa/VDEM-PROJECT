using VDEM.Lib.Database;
using System.Collections.Generic;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition;

namespace VDEM.Lib.BusinessLogic.CheckItemGroupAndAbnormalCondition
{
    public class GetCheckItemGroupAndAbnormalConMasterBL : BusinessLogicBC
    {
        public GetCheckItemGroupAndAbnormalConMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific company.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company data</returns>
        public int GetCheckItemGroupAndAbnormalConMaster(ref GetCheckItemGroupAndAbnormalMasterIP ip, ref GetCheckItemGroupAndAbnormalMasterOP op)
        {
            

            List<TB_M_ABNORMAL_CONDITION> tmpAbormalCondition = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = " where PK_ID > 0";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbormalCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.abnormalConMaster = tmpAbormalCondition;


            List<TB_M_ABNORMAL_GROUP> tmpAbormalGroup = new List<TB_M_ABNORMAL_GROUP>();
            whereCondition = " where PK_ID > 0";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbormalGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.abnormalGroupMaster = tmpAbormalGroup;

            List<TB_M_UOM_MASTER> tmpmUOM = new List<TB_M_UOM_MASTER>();
            whereCondition = " where PK_ID > 0";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmUOM);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.uomMaster = tmpmUOM;

            return rc;
        }
    }
}
