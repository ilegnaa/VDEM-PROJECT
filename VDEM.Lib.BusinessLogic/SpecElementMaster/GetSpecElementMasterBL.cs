using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecElementMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SpecElementMaster
{
    public class GetSpecElementMasterBL : BusinessLogicBC
    {
        public GetSpecElementMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch spec element master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing spec element master data</returns>
        public int GetSpecElementMaster(ref GetSpecElementMasterIP ip, ref GetSpecElementMasterOP op)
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

            List<TB_M_SPEC_ELEMENT_MASTER> tmpSpecElement = new List<TB_M_SPEC_ELEMENT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by SPEC_ELEMENT_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecElement);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specElementMaster = tmpSpecElement;

            return rc;
        }
    }
}
