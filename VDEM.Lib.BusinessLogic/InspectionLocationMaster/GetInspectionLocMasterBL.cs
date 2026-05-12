using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionLocationMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.InspectionLocationMaster
{
    public class GetInspectionLocMasterBL : BusinessLogicBC
    {
        public GetInspectionLocMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch InspectionLocation master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing InspectionLocation master data</returns>
        public int GetInspectionLocMaster(ref GetInspectionLocMasterIP ip, ref GetInspectionLocMasterOP op)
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

            List<TB_M_RE_INSPECTION_LOC_MASTER> tmpInspectionLocMaster = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by RE_INSPECTION_LOC_NAME ASC";
            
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
