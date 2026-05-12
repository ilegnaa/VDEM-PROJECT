using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.CheckItemGroupAndAbnormalCondition
{
    public class GetCheckItemGroupAndAbnormalConDetailBL : BusinessLogicBC
    {
        public GetCheckItemGroupAndAbnormalConDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of CheckItemGroupAndAbnormalCon.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemGroupAndAbnormalCon data</returns>
        public int GetCheckItemGroupAndAbnormalConDetail(ref GetCheckItemGroupAndAbnormalConDetailIP ip, ref GetCheckItemGroupAndAbnormalConDetailOP op)
        {
            
            List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmCheckItemGrOpAbnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            whereCondition = " Where PK_ID_INSP_CHEKITEM = '" + ip.pkId + "' and IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmCheckItemGrOpAbnormal);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.checkItemGrpAbnormal = tmCheckItemGrOpAbnormal;

            List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmAllCheckItemGrOpAbnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmAllCheckItemGrOpAbnormal);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.checkItemGrpAllAbnormal = tmAllCheckItemGrOpAbnormal;



            List<TB_M_ABNORMAL_CONDITION> tmpAbormalCondition = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1";
            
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
            whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1";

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
            whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1";
            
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
