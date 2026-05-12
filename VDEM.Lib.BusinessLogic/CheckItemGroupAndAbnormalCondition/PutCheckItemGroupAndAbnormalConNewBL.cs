using System;
using VDEM.Lib.Database;
using System.Collections.Generic;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.CheckItemGroupAndAbnormalCondition
{
    public class PutCheckItemGroupAndAbnormalConNewBL : BusinessLogicBC
    {
        public PutCheckItemGroupAndAbnormalConNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Save check
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Check Item group abnormal condition data</returns>
        public int PutCheckItemGroupAndAbnormalConNew(ref PutCheckItemGroupAndAbnormalConNewIP ip, ref PutCheckItemGroupAndAbnormalConNewOP op)
        {
            
            List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmpmap = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            whereCondition = "WHERE PK_ID_INSP_CHEKITEM = '" + ip.checkItemAbnormalConMap[0].PK_ID_INSP_CHEKITEM.ToString() + "' and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in tmpmap)
            {
                if(ip.isRemove == true)
                {
                    item.IS_ACTIVE = false;
                }
            }

            rc = dbc.Save(ref errorMessage, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_PROCESS_AB_COND_MAP> tmpmap1 = new List<TB_M_PROCESS_AB_COND_MAP>();
            whereCondition = "WHERE PK_ID_CHECK_ITEM = '" + ip.checkItemAbnormalConMap[0].PK_ID_INSP_CHEKITEM.ToString() + "' AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap1);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            var abnormalConditionIds = ip.checkItemAbnormalConMap.Select(x => x.PK_ID_ABNORMAL_CONDITION).ToList();

            foreach (var item in tmpmap1)
            {
                if (!abnormalConditionIds.Contains(item.PK_ID_ABNORMAL_CONDITION) && ip.isRemove==true)
                {
                    item.IS_ACTIVE = false;
                }
            }

            rc = dbc.Save(ref errorMessage, ref tmpmap1);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmpAddList = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            tmpAddList = ip.checkItemAbnormalConMap;

            for (int j = 0; j < tmpAddList.Count; j++)
            {
                tmpAddList[j].CREATED_DATE = DateTime.Now;
                tmpAddList[j].IS_ACTIVE = true;
                tmpAddList[j].UPDATE_DATE = DateTime.Now;
            }
            rc = dbc.Save(ref errorMessage, ref tmpAddList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            return rc;
        }
    }
}
