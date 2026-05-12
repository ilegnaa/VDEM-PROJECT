using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectRespMaster;

namespace VDEM.Lib.BusinessLogic.DefectRespMaster
{
    public class GetDefectRespDetailBL : BusinessLogicBC
    {
        public GetDefectRespDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific defectResp.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing defectResp data</returns>
        public int GetDefectRespDetail(ref GetDefectRespDetailIP ip, ref GetDefectRespDetailOP op)
        {
            
            TB_M_DEFECT_RESP_MASTER tmpDefectResp = new TB_M_DEFECT_RESP_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectRespMaster = tmpDefectResp;
            return rc;
        }
    }
}
