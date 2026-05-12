using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SubAssemblyMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SubAssemblyMaster
{
    public class GetDisplayOrderMapDetailBL : BusinessLogicBC
    {
        public GetDisplayOrderMapDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of GetDisplayOrderMapDetail.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing GetDisplayOrderMapDetail data</returns>
        public int GetDisplayOrderMapDetail(ref GetDisplayOrderMapDetailIP ip, ref GetDisplayOrderMapDetailOP op)
        {

            List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmpSub = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            whereCondition = " Where PK_ID_PROCESS_MASTER = '" + ip.pkId + "'and  PK_ID_MODEL = '" + ip.pkIdModel + "' and IS_ACTIVE = 1 order by MARRIAGE_DISPLAY_ORDER ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSub);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.grpsubasemblydata = tmpSub;
            return rc;

        }
    }
}