using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SubAssemblyMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SubAssemblyMaster
{
    public class GetSubAssemblyListBL : BusinessLogicBC
    {
        public GetSubAssemblyListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch user line data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing line master data</returns>
        public int GetSubAssemblyList(ref GetSubAssemblyListIP ip, ref GetSubAssemblyListOP op)
        {

            List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmpSubLine = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();

            whereCondition = "where PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }
            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }

            if (ip.division != "ALL")
            {
                whereCondition += " and PK_ID_DIVISION = '" + ip.division + "'";
            }
            if (ip.line != "ALL")
            {
                whereCondition += " and PK_ID_LINE = " + ip.line;
            }
            if (ip.model != "ALL")
            {
                whereCondition += " and PK_ID_MODEL = " + ip.model;
            }
            if (ip.MarriageLineName != "ALL")
            {
                whereCondition += " and PK_ID_LINE_MASTER = " + ip.MarriageLineName;
            }
            if (ip.MarriageProcessName != "ALL")
            {
                whereCondition += " and PK_ID_PROCESS_MASTER = " + ip.MarriageProcessName;
            }

            //whereCondition += " order by DISPLAY_SEQUENCE ASC";
            whereCondition += " order by SUB_ASSEMBLY_PART_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.subAssemblyMaster = tmpSubLine;
            return rc;
        }
    }
}