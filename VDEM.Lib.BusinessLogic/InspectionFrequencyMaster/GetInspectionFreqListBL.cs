using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionFrequencyMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.InspectionFrequencyMaster
{
    public class GetInspectionFreqListBL : BusinessLogicBC
    {
        public GetInspectionFreqListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch plant master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing plant master data</returns>
        public int GetInspectionFreqList(ref GetInspectionFreqListIP ip, ref GetInspectionFreqListOP op)
        {
            
            List<TB_M_INSPECTION_FREQ_MASTER> tmpInspectionFreqMaster = new List<TB_M_INSPECTION_FREQ_MASTER>();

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

            whereCondition += " order by INSPECTION_FREQUENCY_NAME ASC";

            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspectionFreqMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspectionFreqMaster = tmpInspectionFreqMaster;

            return rc;
        }
    }
}
