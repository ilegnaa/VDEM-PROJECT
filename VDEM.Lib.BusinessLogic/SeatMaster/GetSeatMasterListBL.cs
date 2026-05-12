using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SeatMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SeatMaster
{
    public class GetSeatMasterListBL : BusinessLogicBC
    {
        public GetSeatMasterListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Brand Name master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Brand Name master data</returns>
        public int GetSeatMasterList(ref GetSeatMasterListIP ip, ref GetSeatMasterListOP op)
        {
            

            List<TB_M_SEAT_MASTER> tmpSeatMaster= new List<TB_M_SEAT_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by SEAT_NAME ASC";
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSeatMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.seatMaster = tmpSeatMaster;

            return rc;
        }
    }
}
