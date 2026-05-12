using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SystemMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SystemMaster
{
    public class GetSystemListBL : BusinessLogicBC
    {
        public GetSystemListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch plant master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing plant master data</returns>
        public int GetSystemList(ref GetSystemListIP ip, ref GetSystemListOP op)
        {
            
            List<TB_M_SYSTEM_MASTER> tmpSystemMaster = new List<TB_M_SYSTEM_MASTER>();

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

            whereCondition += " order by VEHICLE_SYSTEM_NAME ASC";
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSystemMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.systemMaster = tmpSystemMaster;

            return rc;
        }
    }
}
