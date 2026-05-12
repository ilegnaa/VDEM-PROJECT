using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Diagnostics;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemCommunicationMappingMaster
{
    public class GetSpecCheckItemCommunicationMappingInfoIdBL : BusinessLogicBC
    {
        public GetSpecCheckItemCommunicationMappingInfoIdBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Info of specific SpecCheckItemCommunicationMapping.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemCommunicationMapping data</returns>
        public int GetSpecCheckItemCommunicationMappingInfoId(ref GetSpecCheckItemCommunicationMappingInfoIP ip, ref GetSpecCheckItemCommunicationMappingInfoOP op)
        {
            List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpDefectComm = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            string whereCondition = "WHERE IS_ACTIVE = 1";  

            if (!string.IsNullOrEmpty(ip.specItemPkId))
            {
                whereCondition += " AND PK_ID_SPEC_CHECK_ITEM = " + ip.specItemPkId;
            }

            if (!string.IsNullOrEmpty(ip.specCondPkId))
            {
                whereCondition += " AND PK_ID_SPEC_CONDITION = " + ip.specCondPkId;
            }

            if (!string.IsNullOrEmpty(ip.processPkId))
            {
                whereCondition += " AND PK_ID_PROCESS = " + ip.processPkId;
            }

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectComm);
            if (rc < 0)
            {
                log.Error("Error fetching spec conditions: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefectComm.Count > 0)  
            {
                op.defectComm = tmpDefectComm[0];
            }
            else
            {
                log.Error("No matching records found.");
                op.returnMessage = "No matching records found.";
                return -1; 
            }

            return rc;

        }
    }
}