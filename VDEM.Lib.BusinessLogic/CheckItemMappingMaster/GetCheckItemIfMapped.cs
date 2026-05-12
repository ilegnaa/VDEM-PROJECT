using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class GetCheckItemIfMappedBL : BusinessLogicBC
    {
        public GetCheckItemIfMappedBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch CheckItem Mapping master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItem Mapping master data</returns>
        public int GetCheckItemIfMapped(ref GetCheckItemListBasedOnConIP ip, ref GetCheckItemListBasedOnConOP op)
        {
            TB_M_CHECK_ITEM_SFX_PR_MAP tmpCheckItem = new TB_M_CHECK_ITEM_SFX_PR_MAP();

            string whereCondition = "where PK_ID_INSP_CHECK_ITEM = " + ip.checkitemPKId;

          
            
           rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.checkItem = tmpCheckItem;

            List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> abCond = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            string whereCondition2 = " WHERE PK_ID_INSP_CHEKITEM = " + ip.checkitemPKId  + " AND IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition2, ref abCond);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            bool allHaveProblemSource = true;

            string whereCondition1 = " WHERE PK_ID_CHECK_ITEM = " + ip.checkitemPKId +
                                        " AND IS_PROBLEM_SOURCE = 1 AND IS_ACTIVE=1";
            List<TB_M_PROCESS_AB_COND_MAP> allMappedData = new List<TB_M_PROCESS_AB_COND_MAP>();
            rc = dbc.Select(ref errorMessage, whereCondition1, ref allMappedData);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            foreach (var cond in abCond.Where(c => c.IS_VHMS == true))
            {
                var filteredComm = allMappedData
                       .Where(x => x.PK_ID_ABNORMAL_CONDITION == cond.PK_ID_ABNORMAL_CONDITION && x.PK_ID_ABNORMAL_GROUP == cond.PK_ID_ABNORMAL_GROUP)
                       .ToList();

                if (filteredComm.Count == 0)
                {
                    allHaveProblemSource = false;
                    break;
                }
            }
            
            op.isProblemMapped = allHaveProblemSource;
            op.allMappedData =  allMappedData
                       .Where(x => x.IS_PROBLEM_SOURCE)
                       .ToList(); ;
            return rc;
        }
    }
}
