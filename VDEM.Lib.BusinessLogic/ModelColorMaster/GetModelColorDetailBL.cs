using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelColorMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ModelColorMaster
{
    public class GetModelColorDetailBL : BusinessLogicBC
    {
        public GetModelColorDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific model color.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing model color data</returns>
        public int GetModelColorDetail(ref GetModelColorDetailIP ip, ref GetModelColorDetailOP op)
        {
            
            TB_M_MODEL_COLOR tmpModelColor = new TB_M_MODEL_COLOR();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModelColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.modelColorMaster = tmpModelColor;

            List<TB_M_MODEL_COLOR> tmpmap = new List<TB_M_MODEL_COLOR>();
            whereCondition = " Where PK_ID_PLANT = '" + tmpModelColor.PK_ID_PLANT + "'" +
                                " and PK_ID_MODEL = '" + tmpModelColor.PK_ID_MODEL + "'" +
                                " and PK_ID_KATASHIKI = '" + tmpModelColor.PK_ID_KATASHIKI + "'" +
                                " and PK_ID_SUFFIX = '" + tmpModelColor.PK_ID_SUFFIX + "'" +
                                " and IS_ACTIVE = 1 " +
                                " order by VEHICLE_COLOR_CODE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.ColorCodes = tmpmap;

            return rc;
        }
    }
}
