using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ReasonMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ReasonMaster
{
    public class GetReasonListBL : BusinessLogicBC
    {
        public GetReasonListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Reason master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Reason master data</returns>
        public int GetReasonList(ref GetReasonListIP ip, ref GetReasonListOP op)
        {
            
            List<TB_M_REASON_MASTER> tmpReason = new List<TB_M_REASON_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }

            if (ip.division != "ALL")
            {
                whereCondition += " and PK_ID_DIVISION = " + ip.division;
            }

            if (ip.respPkId != "ALL")
            {
                whereCondition += " and PK_ID_DEFECT_RESPONSIBILITY = " + ip.respPkId;
            }
            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by REASON ASC";
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpReason);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.reasonMaster = tmpReason;

            return rc;
        }
    }
}
