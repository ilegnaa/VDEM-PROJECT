using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMappingMaster;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.ProcessMappingMaster
{
    public class GetProcessBasedOnLineBL : BusinessLogicBC
    {
        public GetProcessBasedOnLineBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch a list of Processs based on Line.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Processs based on Line</returns>
        public int GetProcessBasedOnLine(ref GetProcessBasedOnLineIP ip, ref GetProcessBasedOnLineOP op)
        {
            
            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PK_ID_LINE = '" + ip.linePkId  + "' and IS_ACTIVE = 1 ";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processList = tmpProcess;

            return rc;
        }
    }
}
