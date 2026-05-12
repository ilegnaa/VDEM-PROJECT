using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CalenderMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.CalenderMaster
{
    public class PutCalenderMasterNewBL : BusinessLogicBC
    {
        public PutCalenderMasterNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Calender master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCalenderMasterNew(ref PutCalenderMasterNewIP ip, ref PutCalenderMasterNewOP op)
        {
            
            //if (ip.brandNameMaster.PK_ID != 0)
            //{
            //    op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.brandNameMaster.PK_ID.ToString();
            //    op.returnValue = -1;
            //    return -1;
            //}

            //TB_M_CALENDER_MASTER tmpCalenderMasterDelete = new TB_M_CALENDER_MASTER();
            //string tableName = "TB_M_CALENDER_MASTER";
            //string whereCondition = " where YEAR = " + ip.calenderMaster[0].YEAR + "and PK_ID_PLANT = " + ip.calenderMaster[0].PK_ID_PLANT;
            //rc = dbc.DeleteAllRowsCondition(ref errorMessage, tableName, whereCondition);
            //if (rc < 0)
            //{
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            List<TB_M_CALENDER_MASTER> tmpCalenderMaster = new List<TB_M_CALENDER_MASTER>();
            for (int i = 0; i < ip.calenderMaster.Count; i++)
            {
                ip.calenderMaster[i].UPDATE_DATE = DateTime.Now;
                ip.calenderMaster[i].CREATED_DATE = DateTime.Now;
                ip.calenderMaster[i].CREATED_BY = "vinay";
                ip.calenderMaster[i].UPDATE_BY = "vinay";
                if (ip.calenderMaster[i].TO_DATE != null)
                {
                    DateTime toDate = ip.calenderMaster[i].TO_DATE.Value.Date;
                    ip.calenderMaster[i].TO_DATE = new DateTime(toDate.Year, toDate.Month, toDate.Day, 23, 59, 59, 0);
                }
                tmpCalenderMaster.Add(ip.calenderMaster[i]);
            }
            rc = dbc.Save(ref errorMessage, ref tmpCalenderMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.calenderMaster = tmpCalenderMaster;
            return rc;
        }
    }
}
