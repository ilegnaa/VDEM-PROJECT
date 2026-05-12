using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.PlantMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.PlantMaster
{
    public class GetPlantListBL : BusinessLogicBC
    {
        public GetPlantListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch plant master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing plant master data</returns>
        public int GetPlantList(ref GetPlantListIP ip, ref GetPlantListOP op)
        {
            
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.plantPkId != "ALL")
            {
                whereCondition += " and PK_ID = " + ip.plantPkId;
            }
            if (ip.companyPkId != "ALL")
            {
                whereCondition += " and PK_ID_COMPANY = " + ip.companyPkId;
            }
            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by PLANT_NAME ASC";
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            return rc;
        }
    }
}
