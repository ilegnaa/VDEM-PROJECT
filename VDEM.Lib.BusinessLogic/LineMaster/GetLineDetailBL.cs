using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LineMaster;
using System.Collections.Generic;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.LineMaster
{
    public class GetLineDetailBL : BusinessLogicBC
    {
        public GetLineDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific line.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing line data</returns>
        public int GetLineDetail(ref GetLineDetailIP ip, ref GetLineDetailOP op)
        {
            TB_M_LINE_MASTER tmpLine = new TB_M_LINE_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_LINE_SFX_MAP> tmpLineSfx = new List<TB_M_LINE_SFX_MAP>();
            whereCondition = " Where PK_ID_LINE = " + tmpLine.PK_ID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineSfx);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineSfxMap = tmpLineSfx;

            TB_M_SUB_ASSEMBLY_PART_MASTER tmpsubLine = new TB_M_SUB_ASSEMBLY_PART_MASTER();
            whereCondition = " Where PK_ID_LINE = " + ip.pkId;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.subAssemblyMaster = tmpsubLine;

            if (!string.IsNullOrEmpty(ip.pkId))
            {
                string query = @"
                    SELECT 
                        (SELECT COUNT(*)
                         FROM TB_M_SCHEDULE A
                         INNER JOIN TB_M_PROCESS_MASTER B
                            ON A.PK_ID_PROCESS = B.PK_ID
                         WHERE B.PK_ID_LINE = " + ip.pkId + @") AS Count1

                       /* (SELECT COUNT(*)
                         FROM TB_M_SPEC_CHECKLIST_MAPPING S
                        INNER JOIN TB_M_PROCESS_MASTER P
                            ON S.PK_ID_PROCESS = P.PK_ID
                         WHERE PK_ID_LINE = " + ip.pkId + @") AS Count2*/;
                    ";

                DataTable resultTable = new DataTable();
                rc = dbc.ExecuteSql(ref errorMessage, query, ref resultTable);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                int count1 = 0;
                //int count2 = 0;

                if (resultTable.Rows.Count > 0)
                {
                    count1 = Convert.ToInt32(resultTable.Rows[0]["Count1"]);
                    //count2 = Convert.ToInt32(resultTable.Rows[0]["Count2"]);
                }

                //op.isMapped = (count1 > 0 || count2 > 0);
                op.isMapped = count1 > 0;
            }

            return rc;
        }

    }

}