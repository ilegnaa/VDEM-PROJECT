using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionMethodMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.InspectionMethodMaster
{
    public class GetInspectionMethodListBL : BusinessLogicBC
    {
        public GetInspectionMethodListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch plant master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing plant master data</returns>
        public int GetInspectionMethodList(ref GetInspectionMethodListIP ip, ref GetInspectionMethodListOP op)
        {
            
            List<TB_M_INSPECTION_METHOD_MASTER> tmpInspMethodMaster = new List<TB_M_INSPECTION_METHOD_MASTER>();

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

            whereCondition += " order by INSPECTION_METHOD_NAME ASC";

            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspMethodMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspMethodMaster = tmpInspMethodMaster;

            return rc;
        }
    }
}
