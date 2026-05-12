using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionFrequencyMaster;

namespace VDEM.Lib.BusinessLogic.InspectionFrequencyMaster
{
    public class GetInspectionFreqDetailBL : BusinessLogicBC
    {
        public GetInspectionFreqDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Inspection.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Inspection location data</returns>
        public int GetInspectionFreqDetail(ref GetInspectionFreqDetailIP ip, ref GetInspectionFreqDetailOP op)
        {
            
            TB_M_INSPECTION_FREQ_MASTER tmpInspectionFreqMaster = new TB_M_INSPECTION_FREQ_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspectionFreqMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspectionFreqMaster = tmpInspectionFreqMaster;
            return rc;
        }
    }
}
