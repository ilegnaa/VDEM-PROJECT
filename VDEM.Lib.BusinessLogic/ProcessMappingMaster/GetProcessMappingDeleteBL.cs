using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMappingMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ProcessMappingMaster
{
    public class GetProcessMappingDeleteBL : BusinessLogicBC
    {
        public GetProcessMappingDeleteBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch delete of specific ProcessMapping.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetProcessMappingDelete(ref GetProcessMappingDeleteIP ip, ref GetProcessMappingDeleteOP op)
        {
            if (ip.pkIds == null || ip.pkIds.Count == 0)
            {
                op.returnMessage = "No pkIds provided.";
                op.returnValue = -1;
                return -1;
            }
            string whereCondition = "WHERE PK_ID IN (" + string.Join(",", ip.pkIds) + ")";


            List<TB_M_PROCESS_GROUP_MAP> tmpConmap = new List<TB_M_PROCESS_GROUP_MAP>();
            int rc = dbc.Select(ref errorMessage, whereCondition, ref tmpConmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpConmap.Count != ip.pkIds.Count)
            {
                op.returnValue = -2;
                op.returnMessage = "Mismatch in Data Count for provided pkIds.";
                return -2;
            }

            //string deleteCondition = "DELETE FROM TB_M_PROCESS_GROUP_MAP WHERE PK_ID IN (" + string.Join(",", ip.pkIds) + ")";
            //rc = dbc.ExecuteSql(ref errorMessage, deleteCondition);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}
            whereCondition = " Where PK_ID in ( " + string.Join(",", ip.pkIds) + " )";
            rc = dbc.DeleteAllRowsCondition(ref errorMessage, "TB_M_PROCESS_GROUP_MAP", whereCondition, tmpConmap[0].PK_ID_DIVISION);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_PROCESS_GROUP_MAP> tmpProcessMap = new List<TB_M_PROCESS_GROUP_MAP>();
            whereCondition = " Where PK_ID in ( " + string.Join(",", ip.pkIds) + " )";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcessMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpProcessMap.Count != 0)
            {
                op.returnValue = -2;
            }

            return rc;
        }

    }
}
