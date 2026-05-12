using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.ProcessMappingMaster
{
    public class GetProcessMappingInfoBL : BusinessLogicBC
    {
        public GetProcessMappingInfoBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch a Processs Mapping Info.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Processs Mapping Info.</returns>
        public int GetProcessMappingInfo(ref GetProcessMappingInfoIP ip, ref GetProcessMappingInfoOP op)
        {

            List<TB_M_PROCESS_GROUP_MAP> tmpProcessMap = new List<TB_M_PROCESS_GROUP_MAP>();

            whereCondition = "WHERE IS_ACTIVE = 1";
            if (ip.lineID != "ALL")
            {
                List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
                string Cond = " Where PK_ID_LINE = " + ip.lineID;
                rc = dbc.Select(ref errorMessage, Cond, ref tmpProcess);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string tmpProcessValues = string.Join(",", tmpProcess.Select(x => x.PK_ID).ToArray());

                if (tmpProcessValues != "")
                {
                    whereCondition = "where PK_ID > 0 and PK_ID_PROCESS in ( " + tmpProcessValues + " )";
                }
                else
                {
                    return rc;
                }
            }
            if (ip.GroupPkId != "ALL" && ip.GroupPkId != "")
            {
                whereCondition = "WHERE IS_ACTIVE = 1 AND PK_ID_GROUP =" + ip.GroupPkId;
            }

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcessMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMapMaster = tmpProcessMap;

            if (op.processMapMaster.Count > 0)
            {
                op.processMapMaster = op.processMapMaster.GroupBy(x => new
                {
                    x.PK_ID_PLANT,
                    x.PK_ID_DIVISION,
                    x.PK_ID_DEPT,
                    x.PK_ID_LINE,
                    x.PK_ID_PROCESS,
                    x.PK_ID_GROUP

                }).ToList().Select(c => new TB_M_PROCESS_GROUP_MAP()
                {
                    PK_ID = c.FirstOrDefault().PK_ID,
                    PK_ID_PLANT = c.Key.PK_ID_PLANT,
                    PK_ID_DIVISION = c.Key.PK_ID_DIVISION,
                    PK_ID_DEPT = c.Key.PK_ID_DEPT,
                    PK_ID_LINE = c.Key.PK_ID_LINE,
                    PK_ID_PROCESS = c.Key.PK_ID_PROCESS,
                    PK_ID_GROUP = c.Key.PK_ID_GROUP,
                    IS_ACTIVE = c.FirstOrDefault().IS_ACTIVE,
                    CREATED_BY = c.FirstOrDefault().CREATED_BY,
                    CREATED_DATE = c.FirstOrDefault().CREATED_DATE,
                    UPDATE_BY = c.FirstOrDefault().UPDATE_BY,
                    UPDATE_DATE = c.FirstOrDefault().UPDATE_DATE
                }).ToList();
            }
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcessMap);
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
