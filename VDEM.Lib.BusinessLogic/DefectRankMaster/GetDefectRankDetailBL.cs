using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectRankMaster;

namespace VDEM.Lib.BusinessLogic.DefectRankMaster
{
    public class GetDefectRankDetailBL : BusinessLogicBC
    {
        public GetDefectRankDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific defectRank.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing defectRank data</returns>
        public int GetDefectRankDetail(ref GetDefectRankDetailIP ip, ref GetDefectRankDetailOP op)
        {
            
            TB_M_DEFECT_RANK_MASTER tmpDefectRank = new TB_M_DEFECT_RANK_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectRankMaster = tmpDefectRank;
            return rc;
        }
    }
}
