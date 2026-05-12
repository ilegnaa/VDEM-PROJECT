using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectPriorityMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DefectPriorityMaster
{
    public class GetDefectPriorityListBL : BusinessLogicBC
    {
        public GetDefectPriorityListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch DefectPriority master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectPriority master data</returns>
        public int GetDefectPriorityList(ref GetDefectPriorityListIP ip, ref GetDefectPriorityListOP op)
        {
            
            List<TB_M_DEFECT_PRIORITY_MASTER> tmpDefectPriority = new List<TB_M_DEFECT_PRIORITY_MASTER>();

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

            whereCondition += " order by DISPLAY_SEQUENCE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectPriority);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectPriorityMaster = tmpDefectPriority;

            return rc;
        }
    }
}
