using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AreaMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.AreaMaster
{
    public class GetAreaMasterBL : BusinessLogicBC
    {
        public GetAreaMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch area master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetAreaMaster(ref GetAreaMasterIP ip, ref GetAreaMasterOP op)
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

            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;

            List<TB_M_AREA_MASTER> tmpArea = new List<TB_M_AREA_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by AREA_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpArea);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMaster = tmpArea;

            List<TB_M_AREA_MAIN> tmpAreaMain = new List<TB_M_AREA_MAIN>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by AREA_MAIN_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaMain);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMainMaster = tmpAreaMain;

            return rc;
        }
    }
}
