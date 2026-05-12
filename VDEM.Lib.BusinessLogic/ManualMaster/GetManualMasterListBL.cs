using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ManualMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ManualMaster
{
    public class GetManualMasterListBL : BusinessLogicBC
    {
        public GetManualMasterListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Manual Name master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Manual Name master data</returns>
        public int GetManualMasterList(ref GetManualMasterListIP ip, ref GetManualMasterListOP op)
        {
            List<TB_M_MANUAL_MASTER> tmpManualMaster= new List<TB_M_MANUAL_MASTER>();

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

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by MANUAL_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpManualMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.ManualMaster = tmpManualMaster;

            return rc;
        }
    }
}
