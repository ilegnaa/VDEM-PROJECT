using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Presentation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.ScheduleMap;

namespace VDEM.Lib.BusinessLogic.ScheduleMap
{
    public class PutScheduleMapDeleteBL : BusinessLogicBC
    {
        public PutScheduleMapDeleteBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a Edit division.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// 
        public int PutScheduleMapDelete(ref PutScheduleMapEditIP ip, ref PutScheduleMapEditOP op)
        {
            if (ip.pkIds == null || ip.pkIds.Count == 0)
            {
                op.returnMessage = "No pkIds provided.";
                op.returnValue = -1;
                return -1;
            }
            string whereCondition = "WHERE PK_ID IN (" + string.Join(",", ip.pkIds) + ")";


            List<TB_M_SCHEDULE> tmpConmap = new List<TB_M_SCHEDULE>();
            int rc = dbc.Select(ref errorMessage, whereCondition, ref tmpConmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpConmap.Count != ip.pkIds.Count)
            {
                op.returnValue = -2;
                op.returnMessage = "Mismatch in Data Count for provided pkIds.";
                return -2;
            }
            List<TB_M_PLANT_MASTER> tmpPlantCom = new List<TB_M_PLANT_MASTER>();
            string cond = "where PK_ID > 0 ";
            log.Info("whereCondition :  " + cond);
            rc = dbc.Select(ref errorMessage, cond, ref tmpPlantCom);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_DIVISION_MASTER> tmpDivisionCom = new List<TB_M_DIVISION_MASTER>();
            string cond1 = "where PK_ID > 0 " ;
            log.Info("whereCondition :  " + cond1);
            rc = dbc.Select(ref errorMessage, cond1, ref tmpDivisionCom);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            foreach (var pkId in ip.pkIds)
            {
                int pkIdInt = Convert.ToInt32(pkId);

                List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpCheckMap = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
                string whereConditionC1 = " Where END_SCHEDULE_PK_ID = '" + pkId + "'";

                rc = dbc.Select(ref errorMessage, whereConditionC1, ref tmpCheckMap);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                TB_M_SCHEDULE tmp = tmpConmap.FirstOrDefault(x => x.PK_ID == pkIdInt);
                TB_M_PLANT_MASTER tmpPlant = tmpPlantCom.FirstOrDefault(x => x.PK_ID == tmp.PK_ID_PLANT);
                TB_M_DIVISION_MASTER tmpDivision = tmpDivisionCom.FirstOrDefault(x => x.PK_ID == tmp.PK_ID_DIVISION);

                foreach (var item in tmpCheckMap)
                {
                    string whereConditionCw1 = "UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP " +
                                 "SET IS_ACTIVE = CASE WHEN IS_ACTIVE=0 THEN 1 ELSE IS_ACTIVE END, " +
                                 "END_SCHEDULE_PK_ID = NULL " +
                                ", UPDATE_BY = '" + ip.UserId + "', " +
                                "UPDATE_DATE = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "' " +
                                "WHERE PK_ID = " + item.PK_ID;
                    rc = dbc.ExecureNonQuery(ref errorMessage, whereConditionCw1);
                    string escapedWhereConditionC1 = whereConditionCw1.Replace("'", "''");

                    string ConditionC1 = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" +
                                         escapedWhereConditionC1 + "','TB_M_CHECK_ITEM_SFX_PR_MAP','" +
                                         item.PK_ID + "','','','" +
                                         tmpPlant.PLANT_CD + "','','" + tmpDivision.PK_ID + "','" + pkIdInt + "',NULL)";

                    rc = dbc.ExecureNonQuery(ref errorMessage, ConditionC1);


                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpCheckMap1 = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
                string whereConditionC2 = " WHERE START_SCHEDULE_PK_ID = '" + pkId + "' AND END_SCHEDULE_PK_ID IS NULL";
                rc = dbc.Select(ref errorMessage, whereConditionC2, ref tmpCheckMap1);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                foreach (var item in tmpCheckMap1)
                {
                    string whereConditionCw2 = "UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP " +
                     "SET IS_ACTIVE = 0, " +
                     "END_SCHEDULE_PK_ID = " + pkIdInt + ", " +
                     "MODIFIED_DESCRIPTION = 'Delete' " +
                      ", UPDATE_BY = '" + ip.UserId + "', " +
                    "UPDATE_DATE = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "' " +
                    "WHERE PK_ID = " + item.PK_ID;
                    rc = dbc.ExecureNonQuery(ref errorMessage, whereConditionCw2);

                    string escapedWhereConditionC2 = whereConditionCw2.Replace("'", "''");

                    string ConditionC2 = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" +
                                         escapedWhereConditionC2 + "','TB_M_CHECK_ITEM_SFX_PR_MAP','" +
                                         item.PK_ID + "','','','" +
                                         tmpPlant.PLANT_CD + "','','" + tmpDivision.PK_ID + "','" + pkIdInt + "',NULL)";

                    rc = dbc.ExecureNonQuery(ref errorMessage, ConditionC2);
                    
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }

            }

           
            foreach (var pkId in ip.pkIds)

            {
                int pkIdInt = Convert.ToInt32(pkId);

                TB_M_SCHEDULE tmp = tmpConmap.FirstOrDefault(x => x.PK_ID == pkIdInt);
                TB_M_PLANT_MASTER tmpPlant = tmpPlantCom.FirstOrDefault(x => x.PK_ID == tmp.PK_ID_PLANT);
                TB_M_DIVISION_MASTER tmpDivision = tmpDivisionCom.FirstOrDefault(x => x.PK_ID == tmp.PK_ID_DIVISION);

                List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSpecMap = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                string whereConditionS1 = "WHERE END_SCHEDULE_PK_ID = '" + pkId + "'";

                rc = dbc.Select(ref errorMessage, whereConditionS1, ref tmpSpecMap);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                foreach (var item in tmpSpecMap)
                {
                   
                    string whereConditionSw1 = "UPDATE TB_M_SPEC_CHECKLIST_MAPPING " +
                                                "SET IS_ACTIVE = CASE WHEN IS_ACTIVE=0 THEN 1 ELSE IS_ACTIVE END, " +
                                               "END_SCHEDULE_PK_ID = NULL " +
                                                ", UPDATE_BY = '" + ip.UserId + "', " +
                                                "UPDATE_DATE = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "' " +
                                                "WHERE PK_ID = " + item.PK_ID;

                    rc = dbc.ExecureNonQuery(ref errorMessage, whereConditionSw1);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                  
                    string escapedWhereConditionSw1 = whereConditionSw1.Replace("'", "''");

                  
                    string ConditionS1 = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" +
                                         escapedWhereConditionSw1 + "','TB_M_SPEC_CHECKLIST_MAPPING','" +
                                         item.PK_ID + "','','','" +
                                         tmpPlant.PLANT_CD + "','','" + tmpDivision.PK_ID + "','" + pkIdInt + "',NULL)";

                    rc = dbc.ExecureNonQuery(ref errorMessage, ConditionS1);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSpecMap1 = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                string whereConditionS2 = " WHERE START_SCHEDULE_PK_ID = '" + pkId + "' AND END_SCHEDULE_PK_ID IS NULL";

                rc = dbc.Select(ref errorMessage, whereConditionS2, ref tmpSpecMap1);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                foreach (var item in tmpSpecMap1)
                {
                    string whereConditionSw2 = "UPDATE TB_M_SPEC_CHECKLIST_MAPPING " +
                     "SET IS_ACTIVE = 0, " +
                     "END_SCHEDULE_PK_ID = " + pkIdInt + ", " +
                     "MODIFIED_DESCRIPTION = 'Delete' " +
                      ", UPDATE_BY = '" + ip.UserId + "', " +
                        "UPDATE_DATE = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "' " +
                        "WHERE PK_ID = " + item.PK_ID;
                    rc = dbc.ExecureNonQuery(ref errorMessage, whereConditionSw2);

                    string escapedWhereConditionS2 = whereConditionSw2.Replace("'", "''");

                    string ConditionS2 = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" +
                                         escapedWhereConditionS2 + "','TB_M_SPEC_CHECKLIST_MAPPING',0,'','','" +
                                         tmpPlant.PLANT_CD + "','','" + tmpDivision.PK_ID + "','" + pkIdInt + "',NULL)";

                    rc = dbc.ExecureNonQuery(ref errorMessage, ConditionS2);

                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
            }
            foreach (var schedule in tmpConmap)
            {
                schedule.IS_ACTIVE = false;
            }
               
            rc = dbc.Save(ref errorMessage, ref tmpConmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            return rc;
        }
    }
}