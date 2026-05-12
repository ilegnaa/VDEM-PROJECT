using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefinedHenkathenMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DefinedHenkathenMaster
{
    public class GetDefinedHenkathenMasterBL : BusinessLogicBC
    {
        public GetDefinedHenkathenMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Defined Henkathen master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Defined Henkathen master data</returns>
        public int GetDefinedHenkathenMaster(ref GetDefinedHenkathenMasterIP ip, ref GetDefinedHenkathenMasterOP op)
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

            List<TB_M_HENKATHEN_CATEGORY> tmpCategory = new List<TB_M_HENKATHEN_CATEGORY>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PK_ID ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCategory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.henkathenCategoryMaster = tmpCategory;

            List<TB_M_HENKATHEN_CONDITION> tmphenkathenCondition = new List<TB_M_HENKATHEN_CONDITION>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by HENKATHEN_CONDITION_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmphenkathenCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.henkathenConditionMaster = tmphenkathenCondition;

            List<TB_M_DEFINED_HENKATHEN> tmpDefinedHenkathen = new List<TB_M_DEFINED_HENKATHEN>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DEFINED_HENKATHEN_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefinedHenkathen);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.definedHenkathenMaster = tmpDefinedHenkathen;

            return rc;
        }
    }
}
