using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.ProcessMappingMaster
{
    public class GetProcessMappingListBL : BusinessLogicBC
    {
        public GetProcessMappingListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Process Mapping master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Process Mapping master data</returns>
        public int GetProcessMappingList(ref GetProcessMappingListIP ip, ref GetProcessMappingListOP op)
        {
            string tempQuery = string.Empty;
            List<TB_M_PROCESS_GROUP_MAP> tmpProcess = new List<TB_M_PROCESS_GROUP_MAP>();

            if (ip.linePkId != "ALL")
            {
                List<TB_M_GROUP_MASTER> tmpPrs = new List<TB_M_GROUP_MASTER>();
                string Cond = " Where PK_ID_LINE = " + ip.linePkId;
                rc = dbc.Select(ref errorMessage, Cond, ref tmpPrs);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string prsValues = string.Join(",", tmpPrs.Select(x => x.PK_ID).ToArray());

                if (prsValues != "")
                {
                    whereCondition = "where PK_ID > 0 and PK_ID_PROCESS in ( " + prsValues + " )";
                }
                else
                {
                    return rc;
                }
            }
            if (ip.plantPKId != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantPKId;
            }

            if (ip.deptPKId != "ALL")
            {
                whereCondition += " and PK_ID_DEPARTMENT = " + ip.deptPKId;
            }


            if (ip.processPKId != "ALL")
            {
                whereCondition += " and PK_ID_PROCESS = " + ip.processPKId;
            }

            if (ip.divisionPKId != "ALL")
            {
                whereCondition += " and PK_ID_DIVISION = " + ip.divisionPKId;
            }

            

            
            if (ip.processPKId != "")
            {
                List<TB_M_PROCESS_MASTER> tmp = new List<TB_M_PROCESS_MASTER>();
                string Condtn = " Where PROCESS_NAME = '" + ip.processPKId + "'";
                rc = dbc.Select(ref errorMessage, Condtn, ref tmp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                whereCondition += " and PK_ID_PROCESS = " + tmp[0].PK_ID;
            }

            whereCondition += " and IS_ACTIVE = 1";

            tempQuery = whereCondition;

            whereCondition += " ORDER BY PK_ID ASC offset " + ip.pageSize * (ip.pageIndex - 1) + " Rows fetch next " + ip.pageSize + " rows only";

            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMapMaster = tmpProcess;

            if (op.processMapMaster.Count > 0)
            {
                op.processMapMaster = op.processMapMaster.GroupBy(x => new {
                    x.PK_ID_PROCESS,
                    x.PK_ID_PLANT,
                    x.PK_ID_LINE,
                    x.PK_ID_DIVISION,
                    x.PK_ID_DEPT,
                    x.PK_ID_GROUP,
                }).ToList().Select(c => new TB_M_PROCESS_GROUP_MAP()
                {
                    PK_ID = c.FirstOrDefault().PK_ID,
                    PK_ID_PROCESS = c.Key.PK_ID_PROCESS,
                    PK_ID_PLANT = c.Key.PK_ID_PLANT,
                    PK_ID_DIVISION = c.Key.PK_ID_DIVISION,
                    PK_ID_DEPT = c.Key.PK_ID_DEPT,
                    PK_ID_GROUP = c.Key.PK_ID_GROUP,

                    IS_ACTIVE = c.FirstOrDefault().IS_ACTIVE,
                    CREATED_BY = c.FirstOrDefault().CREATED_BY,
                    CREATED_DATE = c.FirstOrDefault().CREATED_DATE,
                    UPDATE_BY = c.FirstOrDefault().UPDATE_BY,
                    UPDATE_DATE = c.FirstOrDefault().UPDATE_DATE
                }).ToList();
            }

            DataTable oData = new DataTable();
            string strQuery = "select Count(*) as tmpRow from TB_M_PROCESS_GROUP_MAP " + tempQuery;
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }

            op.RowCount = Convert.ToInt32(oData.Rows[0]["tmpRow"]);

            return rc;
        }
    }
}
