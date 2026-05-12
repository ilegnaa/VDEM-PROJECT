using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LineMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.LineMaster
{
    public class GetLineListBL : BusinessLogicBC
    {
        public GetLineListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch user line data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing line master data</returns>
        public int GetLineList(ref GetLineListIP ip, ref GetLineListOP op)
        {

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();

            if (ip.activeStatus == "Deactivated")
            {
                ip.activeStatus = "0";
            }
            if (ip.activeStatus == "Active")
            {
                ip.activeStatus = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }
            if (ip.lineSection != "ALL")
            {
                whereCondition += " and LINE_NAME = '" + ip.lineSection + "'";
            }
            if (ip.department != "ALL")
            {
                whereCondition += " and PK_ID_DEPT = " + ip.department;
            }
            if (ip.division != "ALL" && ip.division != "")
            {
                whereCondition += " and PK_ID_DIVISION = " + ip.division;
            }
            if (ip.activeStatus != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.activeStatus;
            }

            whereCondition += " order by DISPLAY_SEQUENCE ASC";


            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_LINE_MASTER> tmplinediv = new List<TB_M_LINE_MASTER>();
            whereCondition = " WHERE PK_ID=" + ip.lineId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmplinediv);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionId = (int)tmplinediv[0].PK_ID_DIVISION;

            return rc;
        }
    }
}