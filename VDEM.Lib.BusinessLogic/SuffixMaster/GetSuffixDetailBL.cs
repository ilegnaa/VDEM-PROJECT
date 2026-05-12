using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SuffixMaster;

namespace VDEM.Lib.BusinessLogic.SuffixMaster
{
    public class GetSuffixDetailBL : BusinessLogicBC
    {
        public GetSuffixDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific suffix.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing suffix data</returns>
        public int GetSuffixDetail(ref GetSuffixDetailIP ip, ref GetSuffixDetailOP op)
        {
            
            TB_M_SUFFIX_MASTER tmpSuffix = new TB_M_SUFFIX_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.suffixMaster = tmpSuffix;
            return rc;
        }
    }
}
