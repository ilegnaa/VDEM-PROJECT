using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.ScheduleMap;
using System.Data;
namespace VDEM.Lib.BusinessLogic.ScheduleMap
{
    public class PutScheduleMapNewBL : BusinessLogicBC
    {
        public PutScheduleMapNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new division.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// 
        public int PutScheduleMapNew(ref PutScheduleMapNewIP ip, ref PutScheduleMapNewOP op)
        {

            if (ip.scheduleMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equal To Zero, Primary Key ID = " + ip.scheduleMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }
 
            TB_M_PROCESS_MASTER tmpProcess = new TB_M_PROCESS_MASTER();
            whereCondition = " Where PK_ID = '" + ip.scheduleMaster.PK_ID_PROCESS + "'";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            TB_M_SCHEDULE tmpSch = new TB_M_SCHEDULE();
            whereCondition = " WHERE PK_ID = (SELECT MAX(PK_ID) FROM TB_M_SCHEDULE WHERE  PK_ID_PROCESS = " + ip.scheduleMaster.PK_ID_PROCESS + " AND PK_ID_MODEL = " +ip.scheduleMaster.PK_ID_MODEL+")";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSch);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            
            if (tmpSch.IS_ACTIVE && !tmpSch.SCHEDULE_IMPLIMENT_DATE.HasValue)
            {
                 op.returnMessage = "The last schedule isn't implemented";
                 op.returnValue = -1;
                 return -1;
            }

            TB_M_SCHEDULE tmpSc = new TB_M_SCHEDULE();
            whereCondition = " WHERE PK_ID = (SELECT MAX(PK_ID) FROM TB_M_SCHEDULE WHERE  PK_ID_PROCESS = '" + ip.scheduleMaster.PK_ID_PROCESS + "')";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSc);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_SCHEDULE> tmpSchedule = new List<TB_M_SCHEDULE>();

            ip.scheduleMaster.SCHEDULE_YEAR = DateTime.Now.Year;
            string scheduleSeq = tmpSc.SCHEDULE_SEQUENCE;
            string formattedPK_ID = "00001";

            if (!string.IsNullOrEmpty(scheduleSeq))
            {
                string lastSeq = scheduleSeq;

                if (ip.scheduleMaster.SCHEDULE_YEAR == DateTime.Now.Year)
                {
                    int nextSeq = int.Parse(lastSeq) + 1;
                    formattedPK_ID = nextSeq.ToString("D5");
                }
                else
                {

                    formattedPK_ID = "00001";
                }
            }

            ip.scheduleMaster.SCHEDULE_SEQUENCE = formattedPK_ID;
            ip.scheduleMaster.IS_ACTIVE = true;
            ip.scheduleMaster.CREATED_DATE = DateTime.Now;
            ip.scheduleMaster.UPDATE_DATE = DateTime.Now;

            tmpSchedule.Add(ip.scheduleMaster);

            rc = dbc.Save(ref errorMessage, ref tmpSchedule);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.scheduleMaster = tmpSchedule[0];
            return rc;
        }
    }
}