using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ShiftMaster;

namespace VDEM.Lib.BusinessLogic.ShiftMaster
{
    public class GetShiftDetailBL : BusinessLogicBC
    {
        public GetShiftDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Plant.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Plant data</returns>
        public int GetShiftDetail(ref GetShiftDetailIP ip, ref GetShiftDetailOP op)
        {
            
            TB_M_SHIFT_MASTER tmpShift = new TB_M_SHIFT_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShift);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shiftMaster = tmpShift;
            return rc;
        }
    }
}
