using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.GradeTypeMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.GradeTypeMaster
{
    public class GetGradeTypeMasterBL : BusinessLogicBC
    {
        public GetGradeTypeMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Grade Type master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Grade Type master data</returns>
        public int GetGradeTypeMaster(ref GetGradeTypeMasterIP ip, ref GetGradeTypeMasterOP op)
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

            List<TB_M_GRADE_TYPE> tmpGradeType = new List<TB_M_GRADE_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by GRADE_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGradeType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.GradeTypeMaster = tmpGradeType;

            return rc;
        }
    }
}
