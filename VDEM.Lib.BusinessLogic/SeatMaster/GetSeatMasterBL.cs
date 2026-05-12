using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SeatMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SeatMaster
{
    public class GetSeatMasterBL : BusinessLogicBC
    {
        public GetSeatMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Seat master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Seat master data</returns>
        public int GetSeatMaster(ref GetSeatMasterIP ip, ref GetSeatMasterOP op)
        {
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;



            List<TB_M_SEAT_MASTER> tmpSeatMaster = new List<TB_M_SEAT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by SEAT_NAME ASC";
            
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
