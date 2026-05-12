using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.BrandNameMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.BrandNameMaster
{
    public class GetBrandNameMasterBL : BusinessLogicBC
    {
        public GetBrandNameMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Brand Namwe master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Brand Name master data</returns>
        public int GetBrandNameMaster(ref GetBrandNameMasterIP ip, ref GetBrandNameMasterOP op)
        {
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by MODEL_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpModel;

            List<TB_M_BRAND_NAME> tmpBrandName = new List<TB_M_BRAND_NAME>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by BRAND_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpBrandName);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.brandNameMaster = tmpBrandName;

            return rc;
        }
    }
}
