using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.KatashikiMaster;

namespace VDEM.Lib.BusinessLogic.KatashikiMaster
{
    public class GetKatashikiDetailBL : BusinessLogicBC
    {
        public GetKatashikiDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Katashiki.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Katashiki data</returns>
        public int GetKatashikiDetail(ref GetKatashikiDetailIP ip, ref GetKatashikiDetailOP op)
        {
            
            TB_M_KATASHIKI_MASTER tmpKatashiki = new TB_M_KATASHIKI_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKatashiki);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.katashikiMaster = tmpKatashiki;
            return rc;
        }
    }
}
