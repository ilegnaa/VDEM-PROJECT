using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionLocationMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.InspectionLocationMaster
{
    public class GetInspectionLocListBL : BusinessLogicBC
    {
        public GetInspectionLocListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch plant master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing plant master data</returns>
        public int GetInspectionLocList(ref GetInspectionLocListIP ip, ref GetInspectionLocListOP op)
        {
            
            List<TB_M_RE_INSPECTION_LOC_MASTER> tmpInspectionLocMaster = new List<TB_M_RE_INSPECTION_LOC_MASTER   >();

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

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by RE_INSPECTION_LOC_NAME ASC";

            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspectionLocMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspectionLocMaster = tmpInspectionLocMaster;

            return rc;
        }
    }
}
