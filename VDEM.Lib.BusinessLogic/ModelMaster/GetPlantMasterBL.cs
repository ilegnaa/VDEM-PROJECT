using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelMaster;
using VDEM.Lib.Interface.PlantMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ModelMaster
{
    public class GetPlantMasterBL : BusinessLogicBC
    {
        public GetPlantMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch company and plant master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company and plant master data</returns>
        public int GetPlantMaster(ref GetPlantMasterIP ip, ref GetPlantMasterOP op)
        {
            
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 order by COMPANY_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_COMPANY_MASTER> tmpCompany = new List<TB_M_COMPANY_MASTER>();
            whereCondition = " Where PK_ID > 0 order by PLANT_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCompany);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.companyMaster = tmpCompany;

            return rc;
        }
    }
}
