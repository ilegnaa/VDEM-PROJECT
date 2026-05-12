using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Data;
using System.Data.SqlClient;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class PutCheckItemMappingEditBL : BusinessLogicBC
    {
        public PutCheckItemMappingEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a CheckItem Mapping master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemMappingEdit(ref PutCheckItemMappingEditIP ip, ref PutCheckItemMappingEditOP op)
        {
            TB_M_SCHEDULE SCHEDULE = new TB_M_SCHEDULE();
            string query = "Where PK_ID=" + ip.PK_ID_SCHEDULE;
            rc = dbc.Select(ref errorMessage, query, ref SCHEDULE);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            DataTable Data = new DataTable();
            string Sqlnewquery = @"
                                   SELECT ISNULL((SELECT TOP 1 Activitystarted FROM (
                                    SELECT 1 AS Activitystarted FROM TB_M_CHECK_ITEM_SFX_PR_MAP 
                                        WHERE PK_ID_PROCESS = " + SCHEDULE.PK_ID_PROCESS + @" AND PK_ID_MODEL = " + SCHEDULE.PK_ID_MODEL + @" AND PK_ID_DIVISION = " + SCHEDULE.PK_ID_DIVISION + @" 
                                         AND (START_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + @" OR (END_SCHEDULE_PK_ID IS NOT NULL AND END_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + @"))
                                        UNION ALL
                                        SELECT 1 AS Activitystarted FROM TB_M_SPEC_CHECKLIST_MAPPING 
                                        WHERE PK_ID_PROCESS = " + SCHEDULE.PK_ID_PROCESS + @" AND PK_ID_MODEL = " + SCHEDULE.PK_ID_MODEL + @" AND PK_ID_DIVISION = " + SCHEDULE.PK_ID_DIVISION + @" 
                                         AND (START_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + @" OR (END_SCHEDULE_PK_ID IS NOT NULL AND END_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + @")
                                    )) AS t),0) AS Activitystarted";

            rc = dbc.ExecuteSql(ref errorMessage, Sqlnewquery, ref Data);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            bool IsActivityStarted = Convert.ToInt32(Data.Rows[0]["Activitystarted"]) == 1 ? true : false;
            if(IsActivityStarted)
            {
                op.returnValue = -2;
                op.returnMessage = "Next Schedule Activity Started for the Process. Please Select new schedule";
                return -2;
            }

            var PlantCode = ip.PlantCode;
            if (ip.isCopyData == true)
            {
                if (ip.delValues.Count > 0)
                {
                    TB_M_PROCESS_MASTER tmp = new TB_M_PROCESS_MASTER();
                    string con = "where PK_ID = " + ip.delValues[0].processPkid;
                    log.Info("whereCondition :  " + con);
                    rc = dbc.Select(ref errorMessage, con, ref tmp);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }


                    TB_M_PLANT_MASTER tmpPlant = new TB_M_PLANT_MASTER();
                    string cond = "where PK_ID = " + tmp.PK_ID_PLANT;
                    log.Info("whereCondition :  " + cond);
                    rc = dbc.Select(ref errorMessage, cond, ref tmpPlant);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    TB_M_DIVISION_MASTER tmpDivision = new TB_M_DIVISION_MASTER();
                    string cond1 = "where PK_ID = " + tmp.PK_ID_DIVISION;
                    log.Info("whereCondition :  " + cond1);
                    rc = dbc.Select(ref errorMessage, cond1, ref tmpDivision);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    string Value = ip.IsScheduleEdit ? "'Y'" : "null";
                    for (int i = 0; i < ip.delValues.Count; i++)
                    {
                        string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        whereCondition = " Update TB_M_CHECK_ITEM_SFX_PR_MAP set UPDATE_DATE='"+ date + "', UPDATE_BY='"+ ip.checkItemMapMaster[0].CREATED_BY +"',IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE +
                                         " Where PK_ID_PROCESS = " + ip.delValues[i].processPkid +
                                         " and PK_ID_PLANT = " + ip.delValues[i].plantPkid +
                                         " and PK_ID_DIVISION = " + ip.delValues[i].divisionPkid +
                                         " and PK_ID_SUFFIX = " + ip.delValues[i].suffixPkid +
                                         " and PK_ID_MODEL = " + ip.delValues[i].modelPkid +
                                         " and PK_ID_COLOR = " + ip.delValues[i].colorPkid +
                                         " and PK_ID_KATASHIKI = " + ip.delValues[i].katashikiPkid +
                                         " and PK_ID_MANUAL = " + ip.delValues[i].manualPkid +
                                         " and START_SCHEDULE_PK_ID <= " + ip.PK_ID_SCHEDULE + " AND (END_SCHEDULE_PK_ID is null OR CAST(END_SCHEDULE_PK_ID as varchar)= '' OR END_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + ") ";

                        rc = dbc.ExecureNonQuery(ref errorMessage, whereCondition);
                        whereCondition = " Update TB_M_CHECK_ITEM_SFX_PR_MAP set IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE +
                                         " Where PK_ID_PROCESS = " + ip.delValues[i].processPkid +
                                         " and PK_ID_PLANT = " + ip.delValues[i].plantPkid +
                                         " and PK_ID_DIVISION = " + ip.delValues[i].divisionPkid +
                                         " and PK_ID_SUFFIX = " + ip.delValues[i].suffixPkid +
                                         " and PK_ID_MODEL = " + ip.delValues[i].modelPkid +
                                         " and PK_ID_COLOR = " + ip.delValues[i].colorPkid +
                                         " and PK_ID_KATASHIKI = " + ip.delValues[i].katashikiPkid +
                                         " and PK_ID_MANUAL = " + ip.delValues[i].manualPkid +
                                         " and START_SCHEDULE_PK_ID <= " + ip.PK_ID_SCHEDULE + " AND (END_SCHEDULE_PK_ID is null OR CAST(END_SCHEDULE_PK_ID as varchar)= '' OR END_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + ") ";

                        string Condition = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" + whereCondition.Replace("'", "''") + "', 'TB_M_CHECK_ITEM_SFX_PR_MAP', 0, '', '', '" + tmpPlant.PLANT_CD + "', '', '" + tmpDivision.PK_ID + "', " + ip.PK_ID_SCHEDULE + "," + Value +")";

                       rc = dbc.ExecureNonQuery(ref errorMessage, Condition);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                }
            }

            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpAddList = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpEditList = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();

            tmpAddList = ip.checkItemMapMaster.Where(a => a.PK_ID == 0).ToList();
            tmpEditList = ip.checkItemMapMaster.Where(a => a.PK_ID > 0).ToList();

            if (ip != null && ip.deletedRecords != null && ip.deletedRecords.Count > 0)
            {
                for (int i = 0; i < ip.deletedRecords.Count; i++)
                {
                    TB_M_PROCESS_MASTER tmp = new TB_M_PROCESS_MASTER();
                    string con = "where PK_ID = " + ip.deletedRecords[i].PK_ID_PROCESS;
                    log.Info("whereCondition :  " + con);
                    rc = dbc.Select(ref errorMessage, con, ref tmp);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    TB_M_PLANT_MASTER tmpPlant = new TB_M_PLANT_MASTER();
                    string cond = "where PK_ID = " + tmp.PK_ID_PLANT;
                    log.Info("whereCondition :  " + cond);
                    rc = dbc.Select(ref errorMessage, cond, ref tmpPlant);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    decimal? scheduleId = ip.IsScheduleEdit ? null : ip.PK_ID_SCHEDULE;
                    string scheduleIdValue = scheduleId.HasValue ? "null" : "'Y'";

                    string whereConditionSynch = "";
                    if (ip.PK_ID_SCHEDULE == ip.deletedRecords[i].START_SCHEDULE_PK_ID)
                    {
                        whereCondition = $"UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP SET IS_ACTIVE = 0, END_SCHEDULE_PK_ID={ip.PK_ID_SCHEDULE},UPDATE_DATE=GETDATE(),UPDATE_BY='{ip.deletedRecords[i].UPDATE_BY}',MODIFIED_DESCRIPTION='Delete' WHERE PK_ID = {ip.deletedRecords[i].PK_ID}";
                        whereConditionSynch = $"UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP SET IS_ACTIVE = 0, END_SCHEDULE_PK_ID={ip.PK_ID_SCHEDULE},MODIFIED_DESCRIPTION='Delete' WHERE PK_ID = {ip.deletedRecords[i].PK_ID}";                  
                    }
                    else
                    {
                        whereCondition = $"UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP SET IS_ACTIVE = 0, END_SCHEDULE_PK_ID={ip.PK_ID_SCHEDULE},UPDATE_DATE=GETDATE(),UPDATE_BY='{ip.deletedRecords[i].UPDATE_BY}' WHERE PK_ID = {ip.deletedRecords[i].PK_ID}";
                        whereConditionSynch = $"UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP SET IS_ACTIVE = 0, END_SCHEDULE_PK_ID={ip.PK_ID_SCHEDULE} WHERE PK_ID = {ip.deletedRecords[i].PK_ID}";
                    }
                    string Condition = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" + whereConditionSynch.Replace("'", "''")+"','TB_M_CHECK_ITEM_SFX_PR_MAP',0,'','','" + tmpPlant.PLANT_CD + "',''," + tmp.PK_ID_DIVISION +"," + ip.PK_ID_SCHEDULE + "," + scheduleIdValue + ")";
                    rc = dbc.ExecureNonQuery(ref errorMessage, whereCondition);
                    rc = dbc.ExecureNonQuery(ref errorMessage, Condition);

                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
            }

            if (tmpAddList.Count > 0)
            {
                PutCheckItemMappingNewIP newIp = new PutCheckItemMappingNewIP();
                PutCheckItemMappingNewOP newOp = new PutCheckItemMappingNewOP();
                PutCheckItemMappingNewBL BL = new PutCheckItemMappingNewBL(ref dbc);
                if (ip.isCopyData)
                {
                    foreach (var item in tmpAddList)
                    {
                        item.MODIFIED_DESCRIPTION = "Overwrite";
                    }
                }
                newIp.checkItemMapMaster = tmpAddList;
                newIp.PK_ID_SCHEDULE = ip.PK_ID_SCHEDULE;
                newIp.databaseCon = ip.databaseCon;
                newIp.IS_COPYDATA = ip.isCopyData;
                newIp.PlantCode = PlantCode;
                int rc = BL.PutCheckItemMappingNew(ref newIp, ref newOp);
                if (newOp.checkItemMapMaster.Count > 0)
                {
                    op.checkItemMapMaster = newOp.checkItemMapMaster[0];
                }
                if (rc < 0)
                {
                    log.Error("Error: " + newOp.returnMessage);
                    op.returnMessage = newOp.returnMessage;
                    op.returnValue = newOp.returnValue;
                    return rc;
                }
            }

            if (tmpEditList.Count > 0)
            {
                try
                {
                    List<string> updateQuery = new List<string>();
                    DataSet oDsQuerySync = new DataSet();
                    DataTable oDtQuerySync = new DataTable();
                    DataTable oDtUnSyncCheckItem = new DataTable();
                    DataTable oDtUnSyncCheckItem1 = new DataTable();
                    string ModifiedIds = "";
                    var modifiedDict = ip.ModifiedPKIds.ToDictionary(x => x.PK_ID, x => x.Desc);
                    if (ip.ModifiedPKIds.Count > 0)
                    {
                        ModifiedIds = string.Join(',', modifiedDict.Keys.ToArray());
                    }
                    List<TB_M_CHECK_ITEM_SFX_PR_MAP> updateList = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
                    if (ModifiedIds != "")
                    {
                        whereCondition = "Where PK_ID in (" + ModifiedIds + ")";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref updateList);
                        if (rc < 0)
                        {
                            log.Error("Error: " + op.returnMessage);
                            op.returnMessage = op.returnMessage;
                            op.returnValue = op.returnValue;
                            return rc;
                        }
                    string strQuery = @"Select PM.PLANT_CD from TB_M_MODEL_MASTER MM LEFT JOIN  TB_M_PLANT_MASTER PM ON PM.PK_ID = MM.PK_ID_PLANT WHERE MM.PK_ID = " + tmpEditList[0].PK_ID_MODEL;
                    rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncCheckItem);
                    if (rc < 0)
                    {
                        throw new Exception(errorMessage);
                    }
                       
                    string plantCode = oDtUnSyncCheckItem.Rows[0]["PLANT_CD"].ToString();

                    //string strQuery2 = @"Select DM.PK_ID from TB_M_DIVISION_MASTER DM  WHERE DM.PK_ID = " + tmpEditList[0].PK_ID_DIVISION;
                    //rc = dbc.ExecuteSql(ref errorMessage, strQuery2, ref oDtUnSyncCheckItem1);
                    //if (rc < 0)
                    //{
                    //    throw new Exception(errorMessage);
                    //}

                    string divisionPkId = tmpEditList[0].PK_ID_DIVISION.ToString();

                    #region Columns - Sync Table
                    oDtQuerySync = new DataTable();
                    oDtQuerySync.Columns.Add("QUERY_STRING");
                    oDtQuerySync.Columns.Add("TABLE_NAME");
                    oDtQuerySync.Columns.Add("ID", typeof(decimal));
                    oDtQuerySync.Columns.Add("IMAGE_CONTENT");
                    oDtQuerySync.Columns.Add("FILE_PATH");
                    oDtQuerySync.Columns.Add("PLANT_CD");
                    oDtQuerySync.Columns.Add("GROUP_ID");
                    oDtQuerySync.Columns.Add("PK_ID_DIVISION");
                    oDtQuerySync.Columns.Add("SCHEDULE_PK_ID");
                    oDtQuerySync.Columns.Add("MODIFIED_FLAG");
                    #endregion

                    foreach (var item in tmpEditList)
                    {
                        if (modifiedDict.ContainsKey(item.PK_ID))
                        {
                            string InsertQry = "";
                            string SyncQry = "";
                            var ModifiedItem = updateList.FirstOrDefault(x => x.PK_ID == item.PK_ID);
                            if (item.START_SCHEDULE_PK_ID == ip.PK_ID_SCHEDULE)
                            {
                                InsertQry = @"UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP SET AREA_SEQUENCE = {1}, INSP_CHECK_ITEM_SEQUENCE = {2} ,UPDATE_BY = '{3}', UPDATE_DATE = GETDATE() where PK_ID = {0}";
                                SyncQry = @"UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP SET AREA_SEQUENCE = {1}, INSP_CHECK_ITEM_SEQUENCE = {2} where PK_ID = {0}";
                            }
                            else
                            {
                                InsertQry = @"UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP SET AREA_SEQUENCE = {1}, INSP_CHECK_ITEM_SEQUENCE = {2} ,UPDATE_BY = '{3}', UPDATE_DATE = GETDATE(),END_SCHEDULE_PK_ID={4} where PK_ID = {0}";
                                SyncQry = @"UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP SET AREA_SEQUENCE = {1}, INSP_CHECK_ITEM_SEQUENCE = {2},END_SCHEDULE_PK_ID={4} where PK_ID = {0}";
                            }

                            List<string> param = new List<string>();
                            param.Add(item.PK_ID.ToString());
                            if(item.START_SCHEDULE_PK_ID == ip.PK_ID_SCHEDULE)
                            {
                                param.Add(item.AREA_SEQUENCE.ToString());
                                param.Add(item.INSP_CHECK_ITEM_SEQUENCE.ToString());
                            }
                            else
                            {
                                param.Add(ModifiedItem.AREA_SEQUENCE.ToString());
                                param.Add(ModifiedItem.INSP_CHECK_ITEM_SEQUENCE.ToString());
                            }
                            param.Add(item.UPDATE_BY);
                            param.Add(ip.PK_ID_SCHEDULE.ToString());

                            InsertQry = string.Format(InsertQry, param.ToArray());
                            SyncQry = string.Format(SyncQry, param.ToArray());

                            updateQuery.Add(InsertQry);

                            DataRow drSyncDetails = oDtQuerySync.NewRow();
                            drSyncDetails["QUERY_STRING"] = SyncQry;
                            drSyncDetails["TABLE_NAME"] = "TB_M_CHECK_ITEM_SFX_PR_MAP";
                            drSyncDetails["ID"] = item.PK_ID;
                            drSyncDetails["IMAGE_CONTENT"] = "";
                            drSyncDetails["FILE_PATH"] = "";
                            drSyncDetails["PLANT_CD"] = plantCode;
                            drSyncDetails["GROUP_ID"] = "";
                            drSyncDetails["PK_ID_DIVISION"] = divisionPkId;
                            drSyncDetails["SCHEDULE_PK_ID"] = ip.PK_ID_SCHEDULE;
                            drSyncDetails["MODIFIED_FLAG"] = ip.IsScheduleEdit?"Y":null;

                            oDtQuerySync.Rows.Add(drSyncDetails);
                        }
                    }

                    oDsQuerySync.Tables.Add(oDtQuerySync);

                    rc = dbc.ExecuteSql(ref errorMessage, updateQuery);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    #region Columns - Sync Table
                    oDtQuerySync = new DataTable();
                    oDtQuerySync.Columns.Add("QUERY_STRING");
                    oDtQuerySync.Columns.Add("TABLE_NAME");
                    oDtQuerySync.Columns.Add("ID", typeof(decimal));
                    oDtQuerySync.Columns.Add("IMAGE_CONTENT");
                    oDtQuerySync.Columns.Add("FILE_PATH");
                    oDtQuerySync.Columns.Add("PLANT_CD");
                    oDtQuerySync.Columns.Add("GROUP_ID");
                    oDtQuerySync.Columns.Add("PK_ID_DIVISION");
                    oDtQuerySync.Columns.Add("SCHEDULE_PK_ID");
                    oDtQuerySync.Columns.Add("MODIFIED_FLAG");
                    #endregion

                    #region DB Insertion - Sync Table
                    SqlConnection sqlConn = new SqlConnection(ip.databaseCon);
                    sqlConn.Open();
                    using (SqlBulkCopy sqlbc = new SqlBulkCopy(sqlConn))
                    {
                        sqlbc.DestinationTableName = "TB_M_PROCESS_MASTER_SYNC";
                        sqlbc.ColumnMappings.Add("QUERY_STRING", "QUERY_STRING");
                        sqlbc.ColumnMappings.Add("TABLE_NAME", "TABLE_NAME");
                        sqlbc.ColumnMappings.Add("ID", "ID");
                        sqlbc.ColumnMappings.Add("IMAGE_CONTENT", "IMAGE_CONTENT");
                        sqlbc.ColumnMappings.Add("FILE_PATH", "FILE_PATH");
                        sqlbc.ColumnMappings.Add("PLANT_CD", "PLANT_CD");
                        sqlbc.ColumnMappings.Add("GROUP_ID", "GROUP_ID");
                        sqlbc.ColumnMappings.Add("PK_ID_DIVISION", "PK_ID_DIVISION");
                        sqlbc.ColumnMappings.Add("SCHEDULE_PK_ID","SCHEDULE_PK_ID");
                        sqlbc.ColumnMappings.Add("MODIFIED_FLAG", "MODIFIED_FLAG");
                        sqlbc.WriteToServer(oDsQuerySync.Tables[0]);
                    }
                    #endregion

                    #region Adding changed checkItems for new Schedule ID.
                    List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpCheckItem = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
                    for (int i = 0; i < tmpEditList.Count; i++)
                    {
                        if (modifiedDict.TryGetValue(tmpEditList[i].PK_ID, out var desc) && tmpEditList[i].START_SCHEDULE_PK_ID != ip.PK_ID_SCHEDULE)
                        {
                            tmpEditList[i].PK_ID = 0;
                            tmpEditList[i].CREATED_DATE = DateTime.Now;
                            tmpEditList[i].UPDATE_DATE = DateTime.Now;
                            tmpEditList[i].IS_ACTIVE = true;
                            tmpEditList[i].START_SCHEDULE_PK_ID = Convert.ToDecimal(ip.PK_ID_SCHEDULE);
                            tmpEditList[i].MODIFIED_DESCRIPTION = desc;
                            tmpCheckItem.Add(tmpEditList[i]);
                        }
                    }
                    if (tmpCheckItem.Count > 0)
                    {
                        rc = dbc.Save(ref errorMessage, ref tmpCheckItem);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                  }

                    #endregion 

                }
                catch (Exception ex)
                {
                    log.Error("Error: PutCheckItemMappingEdit -" + ex.ToString());
                    op.returnMessage = ex.Message;
                    op.returnValue = -2;
                    return rc;
                }
            }
           
            op.returnValue = 2;
            rc = ProcesSync(ref ip);
            if (rc < 0)
            {
                op.returnValue = rc;
                op.returnMessage = "Process sync failed";
                return rc;
            }
            return 2;
        }

        public int ProcesSync(ref PutCheckItemMappingEditIP ip)
        {
            string connectionString = ip.databaseCon;
            string Plant = ip.PlantCode;
            string sqlQuery = $@"
                CREATE TABLE #CheckUpdateIDs (PK_ID INT);
                
                INSERT INTO #CheckUpdateIDs (PK_ID)
                SELECT PK_ID
                FROM TB_M_CHECK_ITEM_SFX_PR_MAP
                WHERE CONVERT(DATE, UPDATE_DATE) = CONVERT(DATE, GETDATE())
                AND CAST(CREATED_DATE AS DATETIME2(0)) <> CAST(UPDATE_DATE AS DATETIME2(0)) 
                
                IF EXISTS (SELECT 1 FROM #CheckUpdateIDs)
                BEGIN
                  WITH RankedSync AS (
                    SELECT *,
                        ROW_NUMBER() OVER (PARTITION BY ID ORDER BY PK_ID DESC) AS RN
                    FROM TB_M_PROCESS_MASTER_SYNC
                    WHERE TABLE_NAME = 'TB_M_CHECK_ITEM_SFX_PR_MAP' 
                     -- AND QUERY_STRING LIKE 'UPDATE%'  
                      AND ID IN (SELECT PK_ID FROM #CheckUpdateIDs)
                )
                
               SELECT
                   RSYNC.QUERY_STRING AS OLD_QUERY_STRING,
                   'UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP SET ' + 
                   STUFF(
                       (
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_PROCESS%' THEN ', PK_ID_PROCESS = ' + CAST(M.PK_ID_PROCESS AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_MODEL%' THEN ', PK_ID_MODEL = ' + CAST(M.PK_ID_MODEL AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_KATASHIKI%' THEN ', PK_ID_KATASHIKI = ' + CAST(M.PK_ID_KATASHIKI AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_SUFFIX%' THEN ', PK_ID_SUFFIX = ' + CAST(M.PK_ID_SUFFIX AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_COLOR%' THEN ', PK_ID_COLOR = ' + CAST(M.PK_ID_COLOR AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_AREA%' THEN ', PK_ID_AREA = ' + CAST(M.PK_ID_AREA AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%AREA_SEQUENCE%' THEN ', AREA_SEQUENCE = ' + CAST(M.AREA_SEQUENCE AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_INSP_CHECK_ITEM%' THEN ', PK_ID_INSP_CHECK_ITEM = ' + CAST(M.PK_ID_INSP_CHECK_ITEM AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%INSP_CHECK_ITEM_SEQUENCE%' THEN ', INSP_CHECK_ITEM_SEQUENCE = ' + CAST(M.INSP_CHECK_ITEM_SEQUENCE AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%IS_ACTIVE%' THEN ', IS_ACTIVE = ' + CAST(M.IS_ACTIVE AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_MANUAL%' THEN ', PK_ID_MANUAL = ' + CAST(M.PK_ID_MANUAL AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_PLANT%' THEN ', PK_ID_PLANT = ' + CAST(M.PK_ID_PLANT AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_DIVISION%' THEN ', PK_ID_DIVISION = ' + CAST(M.PK_ID_DIVISION AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%START_SCHEDULE_PK_ID%' THEN ', START_SCHEDULE_PK_ID = ' + CAST(M.START_SCHEDULE_PK_ID AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%END_SCHEDULE_PK_ID%' THEN ', END_SCHEDULE_PK_ID = ' + CAST(M.END_SCHEDULE_PK_ID AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%MODIFIED_DESCRIPTION%' THEN ', MODIFIED_DESCRIPTION = ' + ISNULL('''' + M.MODIFIED_DESCRIPTION + '''', 'NULL') ELSE '' END
                       ), 1, 2, '') 
                   + ' WHERE PK_ID = ' + CAST(M.PK_ID AS VARCHAR) AS QUERY_STRING,
                   M.PK_ID,M.PK_ID_DIVISION,M.START_SCHEDULE_PK_ID,M.END_SCHEDULE_PK_ID
               INTO #UpdateQueryTemp
               FROM TB_M_CHECK_ITEM_SFX_PR_MAP M
               JOIN RankedSync RSYNC ON RSYNC.ID = M.PK_ID AND RSYNC.RN = 1
               WHERE REPLACE(REPLACE(REPLACE( 
                   'UPDATE TB_M_CHECK_ITEM_SFX_PR_MAP SET ' + 
                   STUFF(
                       (
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_PROCESS%' THEN ', PK_ID_PROCESS = ' + CAST(M.PK_ID_PROCESS AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_MODEL%' THEN ', PK_ID_MODEL = ' + CAST(M.PK_ID_MODEL AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_KATASHIKI%' THEN ', PK_ID_KATASHIKI = ' + CAST(M.PK_ID_KATASHIKI AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_SUFFIX%' THEN ', PK_ID_SUFFIX = ' + CAST(M.PK_ID_SUFFIX AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_COLOR%' THEN ', PK_ID_COLOR = ' + CAST(M.PK_ID_COLOR AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_AREA%' THEN ', PK_ID_AREA = ' + CAST(M.PK_ID_AREA AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%AREA_SEQUENCE%' THEN ', AREA_SEQUENCE = ' + CAST(M.AREA_SEQUENCE AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_INSP_CHECK_ITEM%' THEN ', PK_ID_INSP_CHECK_ITEM = ' + CAST(M.PK_ID_INSP_CHECK_ITEM AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%INSP_CHECK_ITEM_SEQUENCE%' THEN ', INSP_CHECK_ITEM_SEQUENCE = ' + CAST(M.INSP_CHECK_ITEM_SEQUENCE AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%IS_ACTIVE%' THEN ', IS_ACTIVE = ' + CAST(M.IS_ACTIVE AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_MANUAL%' THEN ', PK_ID_MANUAL = ' + CAST(M.PK_ID_MANUAL AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_PLANT%' THEN ', PK_ID_PLANT = ' + CAST(M.PK_ID_PLANT AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%PK_ID_DIVISION%' THEN ', PK_ID_DIVISION = ' + CAST(M.PK_ID_DIVISION AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%START_SCHEDULE_PK_ID%' THEN ', START_SCHEDULE_PK_ID = ' + CAST(M.START_SCHEDULE_PK_ID AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%END_SCHEDULE_PK_ID%' THEN ', END_SCHEDULE_PK_ID = ' + CAST(M.END_SCHEDULE_PK_ID AS VARCHAR) ELSE '' END +
                           CASE WHEN RSYNC.QUERY_STRING LIKE '%MODIFIED_DESCRIPTION%' THEN ', MODIFIED_DESCRIPTION = ' + ISNULL('''' + M.MODIFIED_DESCRIPTION + '''', 'NULL') ELSE '' END
                       ), 1, 2, '') 
                   + ' WHERE PK_ID = ' + CAST(M.PK_ID AS VARCHAR),' ', ''), CHAR(13), ''), CHAR(10), '')  <> REPLACE(REPLACE(REPLACE(RSYNC.QUERY_STRING, ' ', ''), CHAR(13), ''), CHAR(10), '');
                
                INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME, ID, PLANT_CD,PK_ID_DIVISION,SCHEDULE_PK_ID)
                SELECT QUERY_STRING, 'TB_M_CHECK_ITEM_SFX_PR_MAP', PK_ID, '{Plant}',PK_ID_DIVISION,CASE 
                    WHEN END_SCHEDULE_PK_ID IS NULL OR LTRIM(RTRIM(END_SCHEDULE_PK_ID)) = '' 
                        THEN START_SCHEDULE_PK_ID 
                    ELSE END_SCHEDULE_PK_ID 
                END
                FROM #UpdateQueryTemp;
                
                INSERT INTO TB_SYNC_LOG (OLD_QUERY,UPDATED_QUERY, IS_PHOTO,PK_ID,PK_ID_PROCESS_SYNC, CREATED_DATE)
                SELECT OLD_QUERY_STRING,QUERY_STRING, 0,PK_ID,(SELECT TOP 1  PK_ID FROM TB_M_PROCESS_MASTER_SYNC ORDER BY PK_ID DESC), GETDATE()
                FROM #UpdateQueryTemp;
                
                DROP TABLE #UpdateQueryTemp;
                
                END
                
                DROP TABLE #CheckUpdateIDs;
               ";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                return 1;
            }
            catch (Exception ex)
            {
                log.Error("ProcessSync error PutCheckItemMappingEdit: " + ex.Message);
                return -1;
            }
        }

        public int GetCheckItemMappingCount(ref PutCheckItemMappingEditIP ip, ref PutCheckItemMappingEditOP op)
        {
            for (int i = 0; i < ip.delValues.Count; i++)
            {
                DataTable oData = new DataTable();
                string tempQuery = "Where PK_ID_PROCESS = '" + ip.delValues[i].processPkid +
                     "' and PK_ID_PLANT = '" + ip.delValues[i].plantPkid +
                     "' and PK_ID_DIVISION = '" + ip.delValues[i].divisionPkid +
                                         "' and PK_ID_SUFFIX = '" + ip.delValues[i].suffixPkid +
                                         "' and PK_ID_MODEL = '" + ip.delValues[i].modelPkid +
                                         "' and PK_ID_COLOR = '" + ip.delValues[i].colorPkid +
                                         "' and PK_ID_KATASHIKI = '" + ip.delValues[i].katashikiPkid +
                                         "' and PK_ID_MANUAL = '" + ip.delValues[i].manualPkid +
                                         "' and IS_ACTIVE = 1 ";

                string strQuery = "select Count(*) as tmpRow from TB_M_CHECK_ITEM_SFX_PR_MAP " + tempQuery;
                log.Info("whereCondition :  " + strQuery);
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }

                int rowCount = Convert.ToInt32(oData.Rows[0]["tmpRow"]);

                if (rowCount > 0)
                {
                    SuffixColorList tmp = new SuffixColorList();
                    tmp.color = ip.delValues[i].colorPkid;
                    tmp.suffix = ip.delValues[i].suffixPkid;
                    tmp.process = ip.delValues[i].processPkid;
                    tmp.manual = ip.delValues[i].manualPkid;
                    op.returnList.Add(tmp);
                }
            }

            op.returnValue = 2;

            return rc;
        }

        public int GetCheckItemMergeValidate(ref PutCheckItemMappingEditIP ip, ref PutCheckItemMappingEditOP op)
        {
            for (int i = 0; i < ip.MergeValues.Count; i++)
            {
                DataTable oData = new DataTable();
                string tempQuery = "Where PK_ID_PROCESS = '" + ip.MergeValues[i].processPkid +
                     "' and PK_ID_PLANT = '" + ip.MergeValues[i].plantPkid +
                     "' and PK_ID_DIVISION = '" + ip.MergeValues[i].divisionPkid +
                                         "' and PK_ID_SUFFIX = '" + ip.MergeValues[i].suffixPkid +
                                         "' and PK_ID_MODEL = '" + ip.MergeValues[i].modelPkid +
                                         "' and PK_ID_COLOR = '" + ip.MergeValues[i].colorPkid +
                                         "' and PK_ID_KATASHIKI = '" + ip.MergeValues[i].katashikiPkid +
                                         "' and PK_ID_AREA = '" + ip.MergeValues[i].areaPkid +
                                         "' and PK_ID_MANUAL = '" + ip.MergeValues[i].manualPkid +
                                         "' and PK_ID_INSP_CHECK_ITEM = '" + ip.MergeValues[i].checkitemPkid +
                                         "' and IS_ACTIVE = 1 ";

                string strQuery = "select Count(*) as tmpRow from TB_M_CHECK_ITEM_SFX_PR_MAP " + tempQuery;
                log.Info("whereCondition :  " + strQuery);
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }

                int rowCount = Convert.ToInt32(oData.Rows[0]["tmpRow"]);

                if (rowCount > 0)
                {
                    SuffixColorList tmp = new SuffixColorList();
                    tmp.color = ip.MergeValues[i].colorPkid;
                    tmp.manual = ip.MergeValues[i].manualPkid;
                    tmp.suffix = ip.MergeValues[i].suffixPkid;
                    tmp.process = ip.MergeValues[i].processPkid;
                    tmp.area = ip.MergeValues[i].areaPkid;
                    tmp.checkitem = ip.MergeValues[i].checkitemPkid;
                    op.returnList.Add(tmp);
                }
            }

            op.returnValue = 2;

            return rc;
        }

        public int PutCheckItemMerge(ref PutCheckItemMappingEditIP ip, ref PutCheckItemMappingEditOP op)
        {
            string processValues = string.Join(",", ip.delValues.Select(x => x.processPkid).Distinct().ToArray());

            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpMapping = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            whereCondition = " Where PK_ID_PROCESS in ( " + processValues + " ) and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMapping);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpCheckItem = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpValues = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();

            foreach (var item in ip.checkItemMapMaster)
            {
                var some = tmpValues.Any(x => x.PK_ID_PROCESS == item.PK_ID_PROCESS
                               && x.PK_ID_PLANT == item.PK_ID_PLANT
                                  && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                                  && x.PK_ID_MODEL == item.PK_ID_MODEL
                               && x.PK_ID_SUFFIX == item.PK_ID_SUFFIX
                               && x.PK_ID_MANUAL == item.PK_ID_MANUAL
                               && x.PK_ID_COLOR == item.PK_ID_COLOR 
                               );

                if (!some)
                {
                    var mapItems = tmpMapping.Where(x => x.PK_ID_PROCESS == item.PK_ID_PROCESS
                               && x.PK_ID_PLANT == item.PK_ID_PLANT
                                 && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                                 && x.PK_ID_MODEL == item.PK_ID_MODEL
                               && x.PK_ID_SUFFIX == item.PK_ID_SUFFIX
                               && x.PK_ID_MANUAL == item.PK_ID_MANUAL
                               && x.PK_ID_COLOR == item.PK_ID_COLOR
                               ).ToList();

                    var SelectedItems = ip.checkItemMapMaster.Where(x => x.PK_ID_PROCESS == item.PK_ID_PROCESS
                               && x.PK_ID_PLANT == item.PK_ID_PLANT
                                && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                                && x.PK_ID_MODEL == item.PK_ID_MODEL
                               && x.PK_ID_SUFFIX == item.PK_ID_SUFFIX
                               && x.PK_ID_MANUAL == item.PK_ID_MANUAL
                               && x.PK_ID_COLOR == item.PK_ID_COLOR
                               ).ToList();

                    List<decimal> areaIds = new List<decimal>();
                    int count = 0;

                    for (int i = 0; i < SelectedItems.Count; i++)
                    {
                        var result = areaIds.Any(x => x == SelectedItems[i].PK_ID_AREA);

                        if (mapItems.Count == 0)
                        {
                            if (!result)
                            {
                                count += 1;
                                var inputValue = SelectedItems.Where(x => x.PK_ID_AREA == SelectedItems[i].PK_ID_AREA).ToList();
                                for (int j = 0; j < inputValue.Count; j++)
                                {
                                    TB_M_CHECK_ITEM_SFX_PR_MAP data = new TB_M_CHECK_ITEM_SFX_PR_MAP();
                                    data = inputValue[j];
                                    data.AREA_SEQUENCE = count;
                                    data.INSP_CHECK_ITEM_SEQUENCE = j + 1;
                                    data.CREATED_DATE = DateTime.Now;
                                    data.UPDATE_DATE = DateTime.Now;
                                    data.IS_ACTIVE = true;
                                    data.START_SCHEDULE_PK_ID = ip.PK_ID_SCHEDULE;
                                    data.END_SCHEDULE_PK_ID = null;
                                    data.MODIFIED_DESCRIPTION = "Merge";
                                    tmpCheckItem.Add(data);
                                }
                                areaIds.Add(inputValue[0].PK_ID_AREA);
                            }
                        }

                        if (mapItems.Count > 0)
                        {
                            if (!result)
                            {
                                var inputValue = SelectedItems.Where(x => x.PK_ID_AREA == SelectedItems[i].PK_ID_AREA).ToList();
                                var isPresent = mapItems.Where(x => x.PK_ID_PROCESS == SelectedItems[i].PK_ID_PROCESS
                                                && x.PK_ID_PLANT == SelectedItems[i].PK_ID_PLANT
                                                  && x.PK_ID_DIVISION == SelectedItems[i].PK_ID_DIVISION
                                                  && x.PK_ID_MODEL == SelectedItems[i].PK_ID_MODEL
                                                && x.PK_ID_SUFFIX == SelectedItems[i].PK_ID_SUFFIX
                                                && x.PK_ID_COLOR == SelectedItems[i].PK_ID_COLOR
                                                && x.PK_ID_MANUAL == SelectedItems[i].PK_ID_MANUAL
                                                && x.PK_ID_AREA == SelectedItems[i].PK_ID_AREA
                                                ).ToList();

                                if (isPresent.Count > 0)
                                {
                                    int presentCount = 0;
                                    var areaCount = isPresent.OrderByDescending(x => x.AREA_SEQUENCE).First().AREA_SEQUENCE;
                                    var checkItemCount = isPresent.OrderByDescending(x => x.INSP_CHECK_ITEM_SEQUENCE).First().INSP_CHECK_ITEM_SEQUENCE;
                                    for (int j = 0; j < inputValue.Count; j++)
                                    {
                                        presentCount += 1;
                                        TB_M_CHECK_ITEM_SFX_PR_MAP data = new TB_M_CHECK_ITEM_SFX_PR_MAP();
                                        data = inputValue[j];
                                        data.AREA_SEQUENCE = areaCount;
                                        data.INSP_CHECK_ITEM_SEQUENCE = checkItemCount + presentCount;
                                        data.CREATED_DATE = DateTime.Now;
                                        data.UPDATE_DATE = DateTime.Now;
                                        data.IS_ACTIVE = true;
                                        data.START_SCHEDULE_PK_ID = ip.PK_ID_SCHEDULE;
                                        data.END_SCHEDULE_PK_ID = null;
                                        data.MODIFIED_DESCRIPTION = "Merge";
                                        tmpCheckItem.Add(data);
                                    }
                                }
                                else
                                {
                                    var areaCount = mapItems.Where(x => x.PK_ID_PROCESS == SelectedItems[i].PK_ID_PROCESS
                                                && x.PK_ID_PLANT == SelectedItems[i].PK_ID_PLANT
                                                 && x.PK_ID_DIVISION == SelectedItems[i].PK_ID_DIVISION
                                                && x.PK_ID_SUFFIX == SelectedItems[i].PK_ID_SUFFIX
                                                && x.PK_ID_MANUAL == SelectedItems[i].PK_ID_MANUAL
                                                && x.PK_ID_COLOR == SelectedItems[i].PK_ID_COLOR
                                                ).OrderByDescending(x => x.AREA_SEQUENCE).First().AREA_SEQUENCE;
                                    count += 1;
                                    for (int j = 0; j < inputValue.Count; j++)
                                    {
                                        TB_M_CHECK_ITEM_SFX_PR_MAP data = new TB_M_CHECK_ITEM_SFX_PR_MAP();
                                        data = inputValue[j];
                                        data.AREA_SEQUENCE = areaCount + count;
                                        data.INSP_CHECK_ITEM_SEQUENCE = j + 1;
                                        data.CREATED_DATE = DateTime.Now;
                                        data.UPDATE_DATE = DateTime.Now;
                                        data.IS_ACTIVE = true;
                                        data.START_SCHEDULE_PK_ID = ip.PK_ID_SCHEDULE;
                                        data.END_SCHEDULE_PK_ID = null;
                                        data.MODIFIED_DESCRIPTION = "Merge";
                                        tmpCheckItem.Add(data);
                                    }
                                }
                                areaIds.Add(inputValue[0].PK_ID_AREA);
                            }
                        }
                    }
                    tmpValues.Add(SelectedItems[0]);
                }
            }

            rc = dbc.Save(ref errorMessage, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            //if (tmpCheckItem.Count > 0)
            //{
            //    PutCheckItemMappingNewIP newIp = new PutCheckItemMappingNewIP();
            //    PutCheckItemMappingNewOP newOp = new PutCheckItemMappingNewOP();
            //    PutCheckItemMappingNewBL BL = new PutCheckItemMappingNewBL(ref dbc);
            //    newIp.checkItemMapMaster = tmpCheckItem;
            //    newIp.databaseCon = ip.databaseCon;
            //    newIp.PK_ID_SCHEDULE = ip.PK_ID_SCHEDULE;
            //    newIp.IS_COPYDATA = true;
            //    int rc = BL.PutCheckItemMappingNew(ref newIp, ref newOp);
            //    if (rc < 0)
            //    {
            //        log.Error("Error: " + newOp.returnMessage);
            //        op.returnMessage = newOp.returnMessage;
            //        op.returnValue = newOp.returnValue;
            //        return rc;
            //    }
            //}

            op.returnValue = 2;

            return rc;
        }

        public int PutCheckItemDelete(ref PutCheckItemMappingEditIP ip, ref PutCheckItemMappingEditOP op)
        {
            TB_M_PLANT_MASTER tmpPlant = new TB_M_PLANT_MASTER();
            string cond = "where PLANT_NAME = '" + ip.plantName+"'";
            rc = dbc.Select(ref errorMessage, cond, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpValues = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            string Value = ip.IsScheduleEdit ? "'Y'" : "null";
            foreach (var item in ip.checkItemMapMaster)
            {
                item.END_SCHEDULE_PK_ID = item.END_SCHEDULE_PK_ID != 0 || item.END_SCHEDULE_PK_ID ==null ? item.END_SCHEDULE_PK_ID : null;
                var some = tmpValues.Any(x => x.PK_ID_PROCESS == item.PK_ID_PROCESS
                               && x.PK_ID_PLANT == item.PK_ID_PLANT
                               && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                               && x.PK_ID_MODEL == item.PK_ID_MODEL
                               && x.PK_ID_SUFFIX == item.PK_ID_SUFFIX
                               && x.PK_ID_MANUAL== item.PK_ID_MANUAL
                               && x.PK_ID_COLOR == item.PK_ID_COLOR 
                               && x.START_SCHEDULE_PK_ID == item.START_SCHEDULE_PK_ID 
                              );

                if (!some)
                {
                    var SelectedItems = ip.checkItemMapMaster.Where(x => x.PK_ID_PROCESS == item.PK_ID_PROCESS
                               && x.PK_ID_PLANT == item.PK_ID_PLANT
                                 && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                                 && x.PK_ID_MODEL == item.PK_ID_MODEL
                               && x.PK_ID_SUFFIX == item.PK_ID_SUFFIX
                               && x.PK_ID_MANUAL == item.PK_ID_MANUAL
                               && x.PK_ID_COLOR == item.PK_ID_COLOR).ToList();

                    List<decimal> areaIds = new List<decimal>();

                    foreach (TB_M_CHECK_ITEM_SFX_PR_MAP checks in SelectedItems)
                    {
                        string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        var result = areaIds.Any(x => x == checks.PK_ID_AREA);

                        if (!result)
                        {
                            string checkItems = string.Join(",", SelectedItems.Where(x => x.PK_ID_PROCESS == checks.PK_ID_PROCESS
                                              && x.PK_ID_PLANT == checks.PK_ID_PLANT
                                                && x.PK_ID_DIVISION == checks.PK_ID_DIVISION
                                                && x.PK_ID_MODEL == checks.PK_ID_MODEL
                                              && x.PK_ID_SUFFIX == checks.PK_ID_SUFFIX
                                              && x.PK_ID_COLOR == checks.PK_ID_COLOR
                                              && x.PK_ID_MANUAL == item.PK_ID_MANUAL
                                              && x.PK_ID_AREA == checks.PK_ID_AREA).ToList().Select(x => x.PK_ID_INSP_CHECK_ITEM).Distinct().ToArray());


                            if (checks.START_SCHEDULE_PK_ID == ip.PK_ID_SCHEDULE)
                            {
                                whereCondition = " Update TB_M_CHECK_ITEM_SFX_PR_MAP set UPDATE_DATE='"+ date + "', UPDATE_BY ='" + ip.checkItemMapMaster[0].UPDATE_BY + "', IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE +",MODIFIED_DESCRIPTION='Delete'" +
                                                " Where PK_ID_PROCESS = " + checks.PK_ID_PROCESS +
                                                " and PK_ID_PLANT = " + checks.PK_ID_PLANT +
                                                 " and PK_ID_DIVISION = " + checks.PK_ID_DIVISION +
                                                 " and PK_ID_SUFFIX = " + checks.PK_ID_SUFFIX +
                                                " and PK_ID_MODEL = " + checks.PK_ID_MODEL +
                                                " and PK_ID_COLOR = " + checks.PK_ID_COLOR +
                                                " and PK_ID_AREA = " + checks.PK_ID_AREA +
                                                " and PK_ID_MANUAL = " + checks.PK_ID_MANUAL +
                                                //" and START_SCHEDULE_PK_ID=" + checks.START_SCHEDULE_PK_ID +
                                                " and PK_ID_INSP_CHECK_ITEM in (" + checkItems +
                                                ") and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL ";
                            }
                            else
                            {
                                whereCondition = " Update TB_M_CHECK_ITEM_SFX_PR_MAP set UPDATE_DATE='"+ date + "',UPDATE_BY ='" + ip.checkItemMapMaster[0].UPDATE_BY + "', IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE +
                                                    " Where PK_ID_PROCESS = " + checks.PK_ID_PROCESS +
                                                    " and PK_ID_PLANT = " + checks.PK_ID_PLANT +
                                                     " and PK_ID_DIVISION = " + checks.PK_ID_DIVISION +
                                                     " and PK_ID_SUFFIX = " + checks.PK_ID_SUFFIX +
                                                    " and PK_ID_MODEL = " + checks.PK_ID_MODEL +
                                                    " and PK_ID_COLOR = " + checks.PK_ID_COLOR +
                                                    " and PK_ID_AREA = " + checks.PK_ID_AREA +
                                                    " and PK_ID_MANUAL = " + checks.PK_ID_MANUAL +
                                                    //" and START_SCHEDULE_PK_ID=" + checks.START_SCHEDULE_PK_ID +
                                                    " and PK_ID_INSP_CHECK_ITEM in (" + checkItems +
                                                    ") and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL";

                            }

                            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpSepc = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
                            string NewCondition = " Where PK_ID_PROCESS = " + checks.PK_ID_PROCESS +
                                                " and PK_ID_PLANT = " + checks.PK_ID_PLANT +
                                                  " and PK_ID_DIVISION = " + checks.PK_ID_DIVISION +
                                                  " and PK_ID_SUFFIX = " + checks.PK_ID_SUFFIX +
                                                " and PK_ID_MODEL = " + checks.PK_ID_MODEL +
                                                " and PK_ID_COLOR = " + checks.PK_ID_COLOR +
                                                " and PK_ID_AREA = " + checks.PK_ID_AREA +
                                                " and PK_ID_MANUAL = " + checks.PK_ID_MANUAL +
                                                //" and START_SCHEDULE_PK_ID=" + checks.START_SCHEDULE_PK_ID +
                                                " and PK_ID_INSP_CHECK_ITEM in (" + checkItems +
                                                ") and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL ";
                            rc = dbc.Select(ref errorMessage, NewCondition, ref tmpSepc);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }

                            string checkMapPkid = string.Join(",", tmpSepc.Select(x => x.PK_ID));

                            if (checkMapPkid != "")
                            {
                                string queryCondition = "";
                                if(ip.PK_ID_SCHEDULE == item.START_SCHEDULE_PK_ID)
                                {
                                    queryCondition = "Update TB_M_CHECK_ITEM_SFX_PR_MAP set IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE + ", MODIFIED_DESCRIPTION=''Delete''  WHERE PK_ID in (" + checkMapPkid + ")";
                                }
                                else
                                {
                                    queryCondition = "Update TB_M_CHECK_ITEM_SFX_PR_MAP set IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE + "  WHERE PK_ID in (" + checkMapPkid + ")";
                                }
                                string Condition = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" + queryCondition + "','TB_M_CHECK_ITEM_SFX_PR_MAP',0,'','','" + tmpPlant.PLANT_CD + "','','" + ip.delValues[0].divisionPkid + "',"+ ip.PK_ID_SCHEDULE+","+ Value + ")";

                                rc = dbc.ExecureNonQuery(ref errorMessage, Condition);
                                if (rc < 0)
                                {
                                    log.Error("Error: " + errorMessage);
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }
                            }
                            rc = dbc.ExecureNonQuery(ref errorMessage, whereCondition);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            areaIds.Add(checks.PK_ID_AREA);
                        }
                    }
                    tmpValues.Add(SelectedItems[0]);
                }
            }

            op.returnValue = 2;
            return rc;
        }
    }
}
