using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMaster;

namespace VDEM.Lib.BusinessLogic.ProcessMaster
{
    public class GetProcessDetailBL : BusinessLogicBC
    {
        public GetProcessDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Process.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Process data</returns>
        public int GetProcessDetail(ref GetProcessDetailIP ip, ref GetProcessDetailOP op)
        {
            
            TB_M_PROCESS_MASTER tmpProcess = new TB_M_PROCESS_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMaster = tmpProcess;
            return rc;
        }
    }
}
