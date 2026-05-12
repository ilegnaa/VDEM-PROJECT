using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ManualMaster;

namespace VDEM.Lib.BusinessLogic.ManualMaster
{
    public class GetManualMasterDetailBL : BusinessLogicBC
    {
        public GetManualMasterDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Manual Name Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Manual Name data</returns>
        public int GetManualMasterDetail(ref GetManualMasterDetailIP ip, ref GetManualMasterDetailOP op)
        {
            TB_M_MANUAL_MASTER tmpManualMaster = new TB_M_MANUAL_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpManualMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.ManualMaster = tmpManualMaster;
            return rc;
        }
    }
}
