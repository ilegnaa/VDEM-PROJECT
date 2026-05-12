using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DivisionMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DivisionMaster
{
    public class GetDivisionListBL : BusinessLogicBC
    {
        public GetDivisionListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch user division data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing division master data</returns>
        public int GetDivisionList(ref GetDivisionListIP ip, ref GetDivisionListOP op)
        {
            
            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();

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
            if (ip.division != "ALL")
            {
                whereCondition += " and DIVISION_NAME = '" + ip.division + "'";
            }
            if (ip.activeStatus != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.activeStatus;
            }

            whereCondition += " order by DIVISION_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;

            return rc;
        }
    }
}
