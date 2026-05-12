using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CalenderMaster;
using System.Collections.Generic;
using System;
using System.Globalization;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.CalenderMaster
{
    public class GetCalenderMasterBL : BusinessLogicBC
    {
        public GetCalenderMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Calender master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing calender master data</returns>
        public int GetCalenderMaster(ref GetCalenderMasterIP ip, ref GetCalenderMasterOP op)
        {
            
            //DateTime dt = new DateTime();
            DateTime dt = DateTime.Now;
            op.currentYear = dt.Year;
            op.previousYear = dt.Year - 1;
            op.nextYear = dt.Year + 1;

            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PK_ID ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_SHIFT_TIMING_MASTER> tmpShiftTiming = new List<TB_M_SHIFT_TIMING_MASTER>();
            whereCondition = " Where PK_ID > 0  and IS_ACTIVE = 1 AND SHIFT_YEAR = YEAR(GETDATE())";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShiftTiming);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.shiftTimingMaster = tmpShiftTiming;
           
            for(int i=0; i< tmpShiftTiming.Count; i++)
            {
                if(i != tmpShiftTiming.Count-1)
                {
                    if (tmpShiftTiming[i].PK_ID == tmpShiftTiming[i + 1].PK_ID)
                    {
                        tmpShiftTiming[i].TO_TIME = tmpShiftTiming[i + 1].TO_TIME;
                        op.shiftTimingMaster.RemoveAt(i + 1);
                    }
                }
                
            }

            List<TB_M_SHIFT_MASTER> tmpShift = new List<TB_M_SHIFT_MASTER>();
            whereCondition = " Where PK_ID > 0 ";
            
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
