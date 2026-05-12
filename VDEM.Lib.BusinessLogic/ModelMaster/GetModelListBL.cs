using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ModelMaster
{
    public class GetModelListBL : BusinessLogicBC
    {
        public GetModelListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch model master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model master data</returns>
        public int GetModelsList(ref GetModelListIP ip, ref GetModelListOP op)
        {
            
            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.plantCode != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantCode;
            }
            if (ip.modelCode != "ALL")
            {
                whereCondition += " and PK_ID = " + ip.modelCode;
            }
            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by MODEL_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpModel;

            return rc;
        }
    }
}
