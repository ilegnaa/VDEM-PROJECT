using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.ScheduleMap;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using System.Data;
using System.IO;

using DocumentFormat.OpenXml.Drawing;
namespace VDEM.Lib.BusinessLogic.ScheduleMap
{
    public class GetScheduleMapDetailBL : BusinessLogicBC
    {
        public GetScheduleMapDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a Detail division.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// 
        public int GetScheduleMapDetail(ref GetScheduleMapDetailIP ip, ref GetScheduleMapDetailOP op)
        {

            TB_M_SCHEDULE tmpSch = new TB_M_SCHEDULE();
            whereCondition = " Where PK_ID = " + ip.pkId;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSch);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            TB_M_SCHEDULE tmpSc2 = new TB_M_SCHEDULE();
            whereCondition = "WHERE PK_ID = (SELECT MAX(PK_ID) " +
                 "FROM TB_M_SCHEDULE " +
                 "WHERE PK_ID_MODEL = '" + tmpSch.PK_ID_MODEL + "' " +
                 "AND PK_ID_PROCESS = '" + tmpSch.PK_ID_PROCESS + "' " +
                 "AND IS_ACTIVE = 1 " +
                 "AND PK_ID < (SELECT MAX(PK_ID) " +
                               "FROM TB_M_SCHEDULE " +
                               "WHERE PK_ID_MODEL = '" + tmpSch.PK_ID_MODEL + "' " +
                               "AND PK_ID_PROCESS = '" + tmpSch.PK_ID_PROCESS + "' " +
                               "AND IS_ACTIVE = 1))";


            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSc2);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            TB_M_PROCESS_MASTER tmpProcess = new TB_M_PROCESS_MASTER();
            whereCondition = " Where PK_ID = " + tmpSch.PK_ID_PROCESS;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            TB_M_LINE_MASTER tmpLine = new TB_M_LINE_MASTER();
            whereCondition = " Where PK_ID = " + tmpProcess.PK_ID_LINE;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpLine.IS_SUBLINE)
            {
                op.isSub = true;
            }
            else
            {
                op.isSub = false;
            }

            op.schedulemapping = tmpSch;
            op.oldschedule = tmpSc2;
            DataTable lastSchedule = new DataTable();
            whereCondition = "SELECT TOP 1 * FROM TB_M_SCHEDULE WHERE PK_ID_MODEL = '" + tmpSch.PK_ID_MODEL + "' AND PK_ID_PROCESS = '" + tmpSch.PK_ID_PROCESS + "'ORDER BY PK_ID DESC";

            rc = dbc.ExecuteSql(ref errorMessage, whereCondition, ref lastSchedule);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (lastSchedule.Rows.Count > 0)
            {
                int lastPkId = Convert.ToInt32(lastSchedule.Rows[0]["PK_ID"]);
                op.isLastRecord = (tmpSch.PK_ID == lastPkId);
            }
            else
            {
                op.isLastRecord = false;
            }
            TB_M_SCHEDULE tmpSche = new TB_M_SCHEDULE();

            string whereCondition3 = @"
            WHERE PK_ID = (
                SELECT MAX(PK_ID)
                FROM TB_M_SCHEDULE
                WHERE PK_ID_PROCESS = '" + tmpSch.PK_ID_PROCESS + @"'
                  AND PK_ID < (
                     '" + tmpSch.PK_ID + @"'
                  )
            )";

            rc = dbc.Select(ref errorMessage, whereCondition3, ref tmpSche);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.isLastRecordByProcess = tmpSche;

            if (tmpSch.PK_ID_VEHICLE.HasValue && tmpSch.PK_ID_VEHICLE.Value != 0)
            {
                List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
                whereCondition = " Where PK_ID = " + tmpSch.PK_ID_VEHICLE;

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.vehicleMaster = tmpVehicle;
            }

            if (tmpSch.PK_ID_SUBASSY.HasValue && tmpSch.PK_ID_SUBASSY.Value != 0)
            {

                List<VW_R_SUBASSEMBLY> tmpAssembly = new List<VW_R_SUBASSEMBLY>();
                whereCondition = " Where PK_ID = " + tmpSch.PK_ID_SUBASSY;

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAssembly);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.AssemblyMaster = tmpAssembly;
            }

            DataTable oData = new DataTable();
            DataSet tmpData = new DataSet();
            List<string> QuerLists = new List<string>();

            QuerLists.Add("select Count(*) as tmpCheckMap from TB_M_CHECK_ITEM_SFX_PR_MAP where START_SCHEDULE_PK_ID = " + ip.pkId + " OR  END_SCHEDULE_PK_ID = " + ip.pkId);
            QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where START_SCHEDULE_PK_ID = " + ip.pkId + " OR  END_SCHEDULE_PK_ID = " + ip.pkId);

            rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }

            if (tmpData.Tables.Count > 0)
            {
                if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpCheckMap"]) > 0)
                {
                    op.isMappedtoCheck = true;
                }
                if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecMap"]) > 0)
                {
                    op.isMappedtoSpec = true;

                }
            }
            else
            {
                op.isMapped = false;

            }

            return rc;
        }
    }
}