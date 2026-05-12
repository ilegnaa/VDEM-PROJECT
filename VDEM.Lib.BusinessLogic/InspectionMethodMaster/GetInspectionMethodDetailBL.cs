using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionMethodMaster;

namespace VDEM.Lib.BusinessLogic.InspectionMethodMaster
{
    public class GetInspectionMethodDetailBL : BusinessLogicBC
    {
        public GetInspectionMethodDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Inspection.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Inspection location data</returns>
        public int GetInspectionMethodDetail(ref GetInspectionMethodDetailIP ip, ref GetInspectionMethodDetailOP op)
        {
            
            TB_M_INSPECTION_METHOD_MASTER tmpInspMethodMaster = new TB_M_INSPECTION_METHOD_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspMethodMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspMethodMaster = tmpInspMethodMaster;
            return rc;
        }
    }
}
