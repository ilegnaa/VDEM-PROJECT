using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMappingMaster
{
    public class GetSpecItemIfMappedBL : BusinessLogicBC
    {
        public GetSpecItemIfMappedBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetchSpecItem Mapping master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecItem Mapping master data</returns>
        public int GetSpecItemIfMapped(ref GetSpecCheckItemListOnModelIP ip, ref GetSpecCheckItemListOnModelOP op)
        {
            TB_M_SPEC_CHECKLIST_MAPPING tmpSpecItem = new TB_M_SPEC_CHECKLIST_MAPPING();

            string whereCondition = "where PK_ID_SPEC_CHECK_ITEM = " + ip.specItemPkId;

            
           rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specCheckItem = tmpSpecItem;

            List<TB_M_SPEC_CONDITION> specCond = new List<TB_M_SPEC_CONDITION>();

            string whereCondition2 = $" WHERE PK_ID_SPEC_CHECKITEM = {ip.specItemPkId} AND SPEC_CONDITION != 'Out Of Spec' AND IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition2, ref specCond);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

          
            List<TB_M_PROCESS_SPEC_CONDITION_MAP> allMappedData = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            string whereCondition1 = " WHERE PK_ID_SPEC_CHECK_ITEM = " + ip.specItemPkId +
                                            " AND IS_PROBLEM_SOURCE = 1 AND IS_ACTIVE=1" ;

            rc = dbc.Select(ref errorMessage, whereCondition1, ref allMappedData);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            bool allHaveProblemSource = true;  
            foreach (var cond in specCond.Where(c => c.IS_VHMS==true))
            {
                var filteredComm = allMappedData
                     .Where(x => x.PK_ID_SPEC_CONDITION == cond.PK_ID)
                     .ToList();

                if (filteredComm.Count == 0)
                {
                    allHaveProblemSource = false;
                    break; 
                }
            } 
            op.isProblemMapped = allHaveProblemSource;
            op.allMappedData = allMappedData
                       .Where(x => x.IS_PROBLEM_SOURCE)
                       .ToList(); 
            return rc;
        }
    }
}
