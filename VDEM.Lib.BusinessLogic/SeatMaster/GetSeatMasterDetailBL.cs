using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SeatMaster;

namespace VDEM.Lib.BusinessLogic.SeatMaster
{
    public class GetSeatMasterDetailBL : BusinessLogicBC
    {
        public GetSeatMasterDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Brand Name Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Brand Name data</returns>
        public int GetSeatMasterDetail(ref GetSeatMasterDetailIP ip, ref GetSeatMasterDetailOP op)
        {
            

            TB_M_SEAT_MASTER tmpSeatMaster = new TB_M_SEAT_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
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
