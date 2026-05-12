using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CalenderMaster;
using System.Collections.Generic;
using System.Globalization;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.CalenderMaster
{
    public class GetCalenderListBL : BusinessLogicBC
    {
        public GetCalenderListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Calender master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing calender master data</returns>
        public int GetCalenderList(ref GetCalenderListIP ip, ref GetCalenderListOP op)
        {

            DateTime d = new DateTime(ip.year, 1, 1);
            DateTime strtdt = d;

            GregorianCalendar cal = new GregorianCalendar(GregorianCalendarTypes.Localized);

            string date = strtdt.DayOfWeek.ToString();

            int week;

            if(date == "Monday")
            {
                week = cal.GetWeekOfYear(strtdt, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Tuesday);
            }
            else
            {
                //week = cal.GetWeekOfYear(strtdt, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                week = cal.GetWeekOfYear(strtdt, CalendarWeekRule.FirstFullWeek, DayOfWeek.Monday);
            }

            
            int year = strtdt.Year;

            DayOfWeek day = DayOfWeek.Monday;
            DateTime startOfYear = new DateTime(year, 1, 1);
            if (ip.year >= 2025)
            {
                DateTime baseDate = new DateTime(year, 1, 1);
                int daysUntilMonday = ((int)day - (int)baseDate.DayOfWeek + 7) % 7;
                if (daysUntilMonday > 0)
                {
                    daysUntilMonday -= 7;
                }
                startOfYear = baseDate.AddDays(daysUntilMonday);
            }

            int daysToFirstCorrectDay = (((int)day - (int)startOfYear.DayOfWeek) + 7) % 7;
            List<string> tmpw = new List<string>();

            if(week >52)
            {
                for (int i = week; i > 1; i--)
                {
                    DateTime FirstDay = startOfYear.AddDays(7 * (week - i) + daysToFirstCorrectDay);
                    DateTime Endaday = startOfYear.AddDays(7 * (week - i) + daysToFirstCorrectDay).AddDays(6);
                    string weekname;
                    weekname = FirstDay.ToString("dd-MMM-yyyy");
                    weekname = weekname + " To " + Endaday.ToString("dd-MMM-yyyy");
                    tmpw.Add(weekname);
                }
            }
            else
            {
                for (int i = week; i >= 1; i--)
                {
                    DateTime FirstDay = startOfYear.AddDays(7 * (week - i) + daysToFirstCorrectDay);
                    DateTime Endaday = startOfYear.AddDays(7 * (week - i) + daysToFirstCorrectDay).AddDays(6);
                    string weekname;
                    weekname = FirstDay.ToString("dd-MMM-yyyy");
                    weekname = weekname + " To " + Endaday.ToString("dd-MMM-yyyy");
                    tmpw.Add(weekname);
                }
            }
            
            op.weekstr = tmpw;



            List<TB_M_CALENDER_MASTER> tmpCalender = new List<TB_M_CALENDER_MASTER>();
            whereCondition = " Where PK_ID_PLANT = " + ip.plantId +" and YEAR = "+ ip.year;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCalender);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.calendarMaster = tmpCalender;

            List<TB_M_SHIFT_TIMING_MASTER> tmpShiftTiming = new List<TB_M_SHIFT_TIMING_MASTER>();
            whereCondition = " Where PK_ID > 0  and IS_ACTIVE = 1 AND SHIFT_YEAR = " + ip.year;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShiftTiming);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.shiftTimingMaster = tmpShiftTiming;

            for (int i = 0; i < tmpShiftTiming.Count; i++)
            {
                if (i != tmpShiftTiming.Count - 1)
                {
                    if (tmpShiftTiming[i].PK_ID == tmpShiftTiming[i + 1].PK_ID)
                    {
                        tmpShiftTiming[i].TO_TIME = tmpShiftTiming[i + 1].TO_TIME;
                        op.shiftTimingMaster.RemoveAt(i + 1);
                    }
                }

            }

            
            return rc;
        }
    }
}
