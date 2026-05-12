using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Diagnostics;

namespace VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster
{
    public class GetCheckItemCommunicationMappingInfoBL : BusinessLogicBC
    {
        public GetCheckItemCommunicationMappingInfoBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Info of ific CheckItemCommunicationMapping.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemCommunicationMapping data</returns>
        public int GetCheckItemCommunicationMappingInfo(ref GetCheckItemCommunicationMappingInfoIP ip, ref GetCheckItemCommunicationMappingInfoOP op)
        {
            List<TB_M_PROCESS_AB_COND_MAP> tmpProcessMap = new List<TB_M_PROCESS_AB_COND_MAP>();
            List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmpCondition = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            List<TB_M_ABNORMAL_GROUP> tmpAbnormalGroup = new List<TB_M_ABNORMAL_GROUP>();
            List<TB_M_ABNORMAL_CONDITION> tmpAbnormalCondition = new List<TB_M_ABNORMAL_CONDITION>();


            if ( ip.CheckItemPkId != "")
            {
                whereCondition = "WHERE IS_ACTIVE = 1 AND PK_ID_INSP_CHEKITEM =" + ip.CheckItemPkId  ;
            }
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCondition);
            if (rc < 0)
            {
                log.Error("Error fetching  conditions: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var Condition in tmpCondition)
            {
                whereCondition = "WHERE IS_ACTIVE = 1 AND PK_ID_ABNORMAL_GROUP = " + Condition.PK_ID_ABNORMAL_GROUP +
                  " AND PK_ID_ABNORMAL_CONDITION = " + Condition.PK_ID_ABNORMAL_CONDITION +
                  " AND PK_ID_CHECK_ITEM = " + ip.CheckItemPkId;


                tmpProcessMap.Clear();

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcessMap);
                if (rc < 0)
                {
                    log.Error("Error fetching process  condition map: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                bool isMapped = tmpProcessMap.Count > 0;


                var mapObject = new MapObject
                {
                    CheckItem = Condition.PK_ID_INSP_CHEKITEM.ToString(),
                    AbnormalGroup = Condition.PK_ID_ABNORMAL_GROUP.ToString(),
                    AbnormalCond = Condition.PK_ID_ABNORMAL_CONDITION.ToString(),
                    isMapped = isMapped
                };

                op.ProcessMapData.Add(mapObject);
            }

            return rc;
        }
    }
}