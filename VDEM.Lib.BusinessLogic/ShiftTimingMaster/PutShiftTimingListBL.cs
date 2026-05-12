using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ShiftTimingMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ShiftTimingMaster
{
    public class PutShiftTimingListBL : BusinessLogicBC
    {
        public PutShiftTimingListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a list of shift timing master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutShiftTimingList(ref PutShiftTimingListIP ip, ref PutShiftTimingListOP op)
        {

            //if (ip.shiftMaster.PK_ID != 0)
            //{
            //    op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.shiftMaster.PK_ID.ToString();
            //    op.returnValue = -1;
            //    log.Error("Error: " + op.returnMessage);
            //    return -1;
            //}

            //List<TB_M_SHIFT_TIMING_MASTER> tmpShiftTiming = new List<TB_M_SHIFT_TIMING_MASTER>();
            //for (int i = 0; i < ip.shiftTimingMaster.Count; i++)
            //{
            //    ip.shiftTimingMaster[i].CREATED_DATE = DateTime.Now;
            //    ip.shiftTimingMaster[i].UPDATE_DATE = DateTime.Now;
            //    ip.shiftTimingMaster[i].IS_ACTIVE = true;
            //}


            //tmpShiftTiming.AddRange(ip.shiftTimingMaster);

            //rc = dbc.Save(ref errorMessage, ref tmpShiftTiming);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            List<string> tmpQueryList = new List<string>();


            for (int i = 0; i < ip.shiftTimingMaster.Count; i++)
            {
                string Query = @"insert into TB_M_SHIFT_TIMING_MASTER values(" + ip.shiftTimingMaster[i].PK_ID + ",'" + ip.shiftTimingMaster[i].SHIFT_NAME +
                                "','" + ip.shiftTimingMaster[i].FROM_TIME + "','" + ip.shiftTimingMaster[i].TO_TIME + "'," + 1
                                + ",'" + ip.shiftTimingMaster[i].CREATED_BY + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + ip.shiftTimingMaster[i].UPDATE_BY
                                + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + ip.shiftTimingMaster[i].SHIFT_YEAR + ")";


                tmpQueryList.Add(Query);
            }

            rc = dbc.ExecuteSql(ref errorMessage, tmpQueryList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            //op.shiftTimingMaster = tmpShiftTiming;
            return rc;
        }
    }
}
