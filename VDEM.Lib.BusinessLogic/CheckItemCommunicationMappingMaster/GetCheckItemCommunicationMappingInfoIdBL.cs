using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Diagnostics;

namespace VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster
{
    public class GetCheckItemCommunicationMappingInfoIdBL : BusinessLogicBC
    {
        public GetCheckItemCommunicationMappingInfoIdBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Info of ific CheckItemCommunicationMapping.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemCommunicationMapping data</returns>
        public int GetCheckItemCommunicationMappingInfoId(ref GetCheckItemCommunicationMappingInfoIP ip, ref GetCheckItemCommunicationMappingInfoOP op)
        {
            List<TB_M_PROCESS_AB_COND_MAP> tmpDefectComm = new List<TB_M_PROCESS_AB_COND_MAP>();
            string whereCondition = "WHERE IS_ACTIVE = 1";

            if (!string.IsNullOrEmpty(ip.CheckItemPkId))
            {
                whereCondition += " AND PK_ID_CHECK_ITEM = " + ip.CheckItemPkId;
            }

            if (!string.IsNullOrEmpty(ip.abnormalGrpPkId))
            {
                whereCondition += " AND PK_ID_ABNORMAL_GROUP = " + ip.abnormalGrpPkId;
            }

            if (!string.IsNullOrEmpty(ip.abnormalCondPkId))
            {
                whereCondition += " AND PK_ID_ABNORMAL_CONDITION = " + ip.abnormalCondPkId;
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