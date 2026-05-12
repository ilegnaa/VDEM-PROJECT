using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SeatMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.SeatMaster
{
    public class PutSeatMasterNewBL : BusinessLogicBC
    {
        public PutSeatMasterNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Seat master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSeatMasterNew(ref PutSeatMasterNewIP ip, ref PutSeatMasterNewOP op)
        {
            

            if (ip.seatMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.seatMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_SEAT_MASTER> tmp = new List<TB_M_SEAT_MASTER>();
            whereCondition = " Where SEAT_CODE = '" + ip.seatMaster.SEAT_CODE + "' AND PK_ID_PLANT = " + ip.seatMaster.PK_ID_PLANT;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -2;
                op.returnMessage = "Duplicate Code Entry";
                return -1;
            }

            List<TB_M_SEAT_MASTER> tmp_Name = new List<TB_M_SEAT_MASTER>();
            whereCondition = " Where SEAT_NAME = '" + ip.seatMaster.SEAT_NAME + "' AND PK_ID_PLANT = " + ip.seatMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -3;
                op.returnMessage = "Duplicate Seat Name";
                return -1;
            }


            List<TB_M_SEAT_MASTER> tmpSeatMaster = new List<TB_M_SEAT_MASTER>();
            ip.seatMaster.UPDATE_DATE = DateTime.Now;
            ip.seatMaster.CREATED_DATE = DateTime.Now;
            ip.seatMaster.IS_ACTIVE = true;
            tmpSeatMaster.Add(ip.seatMaster);

            rc = dbc.Save(ref errorMessage, ref tmpSeatMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.seatMaster = tmpSeatMaster[0];
            return rc;
        }
    }
}
