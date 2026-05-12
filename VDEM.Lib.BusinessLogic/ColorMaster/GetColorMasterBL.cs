using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ColorMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ColorMaster
{
    public class GetColorMasterBL : BusinessLogicBC
    {
        public GetColorMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Color master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Color master data</returns>
        public int GetColorMaster(ref GetColorMasterIP ip, ref GetColorMasterOP op)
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

            List<TB_M_COLOR_MASTER> tmpColorMaster = new List<TB_M_COLOR_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by COLOR_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpColorMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.colorMaster = tmpColorMaster;

            return rc;
        }
    }
}
