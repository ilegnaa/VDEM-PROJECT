using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ShiftMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ShiftMaster
{
    public class GetShiftListBL : BusinessLogicBC
    {
        public GetShiftListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch shift master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing shift master data</returns>
        public int GetShiftList(ref GetShiftListIP ip, ref GetShiftListOP op)
        {
            
            List<TB_M_SHIFT_MASTER> tmpShift = new List<TB_M_SHIFT_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.plantPkId != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantPkId;
            }
            if (ip.companyPkId != "ALL")
            {
                whereCondition += " and PK_ID_COMPANY = " + ip.companyPkId;
            }
            if (ip.shiftName != "ALL")
            {
                whereCondition += " and PK_ID = " + ip.shiftName;
            }
            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by SHIFT_NAME ASC";
            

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
