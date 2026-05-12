using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionLocationMaster;

namespace VDEM.Lib.BusinessLogic.InspectionLocationMaster
{
    public class GetInspectionLocDetailBL : BusinessLogicBC
    {
        public GetInspectionLocDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Inspection.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Inspection location data</returns>
        public int GetInspectionLocDetail(ref GetInspectionLocDetailIP ip, ref GetInspectionLocDetailOP op)
        {
            
            TB_M_RE_INSPECTION_LOC_MASTER tmpInspectionLocMaster = new TB_M_RE_INSPECTION_LOC_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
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
