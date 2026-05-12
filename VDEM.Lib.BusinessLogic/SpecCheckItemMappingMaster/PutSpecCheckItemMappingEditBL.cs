using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Data;
using System.Data.SqlClient;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMappingMaster
{
    public class PutSpecCheckItemMappingEditBL : BusinessLogicBC
    {
        public PutSpecCheckItemMappingEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Spec CheckItem Mapping master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemMappingEdit(ref PutSpecCheckItemMappingEditIP ip, ref PutSpecCheckItemMappingEditOP op)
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
            if (IsActivityStarted)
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
                        whereCondition = " Update TB_M_SPEC_CHECKLIST_MAPPING set UPDATE_DATE='"+ date + "',UPDATE_BY ='"+ ip.SpecCheckItemMapMaster[0].CREATED_BY +"', IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE +
                                         " Where PK_ID_PROCESS = " + ip.delValues[i].processPkid +
                                         " and PK_ID_PLANT = " + ip.delValues[i].plantPkid +
                                         " and PK_ID_DIVISION = " + ip.delValues[i].divisionPkid +
                                         " and PK_ID_SUFFIX = " + ip.delValues[i].suffixPkid +
                                         " and PK_ID_MODEL = " + ip.delValues[i].modelPkid +
                                         " and PK_ID_COLOR = " + ip.delValues[i].colorPkid +
                                         " and PK_ID_MANUAL = " + ip.delValues[i].manualPkid +
                                         " and PK_ID_KATASHIKI = " + ip.delValues[i].katashikiPkid +
                                         " and START_SCHEDULE_PK_ID <= "+ ip.PK_ID_SCHEDULE + " AND (END_SCHEDULE_PK_ID is null OR CAST(END_SCHEDULE_PK_ID as varchar)= '' OR END_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE +") ";

                        List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSepc = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                        string NewCondition = "Where PK_ID_PROCESS = " + ip.delValues[i].processPkid +
                                              " and PK_ID_PLANT = " + ip.delValues[i].plantPkid +
                                              " and PK_ID_DIVISION = " + ip.delValues[i].divisionPkid +
                                              " and PK_ID_SUFFIX = " + ip.delValues[i].suffixPkid +
                                              " and PK_ID_MODEL = " + ip.delValues[i].modelPkid +
                                              " and PK_ID_COLOR = " + ip.delValues[i].colorPkid +
                                              " and PK_ID_MANUAL = " + ip.delValues[i].manualPkid +
                                              " and PK_ID_KATASHIKI = " + ip.delValues[i].katashikiPkid +
                                              " and START_SCHEDULE_PK_ID <= " + ip.PK_ID_SCHEDULE + " AND (END_SCHEDULE_PK_ID is null OR CAST(END_SCHEDULE_PK_ID as varchar)= '' OR END_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + ") ";
                        rc = dbc.Select(ref errorMessage, NewCondition, ref tmpSepc);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        string SpecMapPkid = string.Join(",", tmpSepc.Select(x => x.PK_ID));

                        if (SpecMapPkid != "")
                        {
                            string queryCondition = "Update TB_M_SPEC_CHECKLIST_MAPPING set IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE +" WHERE PK_ID in (" + SpecMapPkid + ")";

                            string Condition = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" + queryCondition + "','TB_M_SPEC_CHECKLIST_MAPPING',0,'','','" + tmpPlant.PLANT_CD + "','','" + tmpDivision.PK_ID + "'," + ip.PK_ID_SCHEDULE + "," + Value + ")";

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
                    }
                }
            }

            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpAddList = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpEditList = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpDeleteList = new List<TB_M_SPEC_CHECKLIST_MAPPING>();

            tmpAddList = ip.SpecCheckItemMapMaster.Where(a => a.PK_ID == 0).ToList();
            tmpEditList = ip.SpecCheckItemMapMaster.Where(a => (a.PK_ID > 0 && a.IS_ACTIVE == true)).ToList();
            tmpDeleteList = ip.SpecCheckItemMapMaster.Where(a => (a.PK_ID > 0 && a.IS_ACTIVE == false)).ToList();

            if (tmpAddList.Count > 0)
            {
                PutSpecCheckItemMappingNewIP newIp = new PutSpecCheckItemMappingNewIP();
                PutSpecCheckItemMappingNewOP newOp = new PutSpecCheckItemMappingNewOP();
                PutSpecCheckItemMappingNewBL BL = new PutSpecCheckItemMappingNewBL(ref dbc);
                if (ip.isCopyData)
                {
                    foreach (var item in tmpAddList)
                    {
                        item.MODIFIED_DESCRIPTION = "Overwrite";
                    }
                }            
                newIp.SpecCheckItemMapMaster = tmpAddList;
                newIp.databaseCon = ip.databaseCon;
                newIp.PK_ID_SCHEDULE = ip.PK_ID_SCHEDULE;
                newIp.IS_COPYDATA = ip.isCopyData;
                newIp.PlantCode = PlantCode;
                
                int rc = BL.PutSpecCheckItemMappingNew(ref newIp, ref newOp);
                if (newOp.SpecCheckItemMapMaster.Count > 0)
                {
                    op.SpecCheckItemMapMaster = newOp.SpecCheckItemMapMaster[0];
                }
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = newOp.returnMessage;
                    op.returnValue = newOp.returnValue;
                    return rc;
                }
            }

            if (tmpEditList.Count > 0)
            {
                List<string> updateQuery = new List<string>();
                DataSet oDsQuerySync = new DataSet();
                DataTable oDtQuerySync = new DataTable();
                DataTable oDtUnSyncCheckItem = new DataTable();

                string ModifiedIds = "";
                var modifiedDict = ip.ModifiedPKIds.ToDictionary(x => x.PK_ID, x => x.Desc);
                if (ip.ModifiedPKIds.Count > 0)
                {
                    ModifiedIds = string.Join(',', modifiedDict.Keys.ToArray());
                }
                List<TB_M_SPEC_CHECKLIST_MAPPING> updateList = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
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

                oDtUnSyncCheckItem = new DataTable();
                string strQuery2 = @"Select DM.PK_ID from TB_M_DIVISION_MASTER DM  WHERE DM.PK_ID = " + tmpEditList[0].PK_ID_DIVISION;
                rc = dbc.ExecuteSql(ref errorMessage, strQuery2, ref oDtUnSyncCheckItem);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }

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
                            InsertQry = @"UPDATE TB_M_SPEC_CHECKLIST_MAPPING SET SPEC_CHECK_ITEM_SEQUENCE = {1}, PK_ID_STANDARD_SPEC = {2} ,UPDATE_BY = '{3}', UPDATE_DATE = GETDATE() where PK_ID = {0}";
                            SyncQry = @"UPDATE TB_M_SPEC_CHECKLIST_MAPPING SET SPEC_CHECK_ITEM_SEQUENCE = {1}, PK_ID_STANDARD_SPEC = {2} where PK_ID = {0}";
                        }
                        else
                        {
                            InsertQry = @"UPDATE TB_M_SPEC_CHECKLIST_MAPPING SET SPEC_CHECK_ITEM_SEQUENCE = {1}, PK_ID_STANDARD_SPEC = {2} ,UPDATE_BY = '{3}', UPDATE_DATE = GETDATE(),END_SCHEDULE_PK_ID={4} where PK_ID = {0}";
                            SyncQry = @"UPDATE TB_M_SPEC_CHECKLIST_MAPPING SET SPEC_CHECK_ITEM_SEQUENCE = {1}, PK_ID_STANDARD_SPEC = {2},END_SCHEDULE_PK_ID={4} where PK_ID = {0}";
                        }

                        List<string> param = new List<string>();
                        param.Add(item.PK_ID.ToString());
                        if (item.START_SCHEDULE_PK_ID == ip.PK_ID_SCHEDULE)
                        {
                            param.Add(item.SPEC_CHECK_ITEM_SEQUENCE.ToString());
                            param.Add(item.PK_ID_STANDARD_SPEC.ToString());
                        }
                        else
                        {
                            param.Add(ModifiedItem.SPEC_CHECK_ITEM_SEQUENCE.ToString());
                            param.Add(ModifiedItem.PK_ID_STANDARD_SPEC.ToString());
                        }
                        param.Add(item.UPDATE_BY);
                        param.Add(ip.PK_ID_SCHEDULE.ToString());

                        InsertQry = string.Format(InsertQry, param.ToArray());
                        SyncQry = string.Format(SyncQry, param.ToArray());

                        updateQuery.Add(InsertQry);

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = SyncQry;
                        drSyncDetails["TABLE_NAME"] = "TB_M_SPEC_CHECKLIST_MAPPING";
                        drSyncDetails["ID"] = item.PK_ID;
                        drSyncDetails["IMAGE_CONTENT"] = "";
                        drSyncDetails["FILE_PATH"] = "";
                        drSyncDetails["PLANT_CD"] = plantCode;
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = divisionPkId;
                        drSyncDetails["SCHEDULE_PK_ID"] = ip.PK_ID_SCHEDULE;
                        drSyncDetails["MODIFIED_FLAG"] = ip.IsScheduleEdit ? "Y" : null;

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
                    sqlbc.ColumnMappings.Add("SCHEDULE_PK_ID", "SCHEDULE_PK_ID");
                    sqlbc.ColumnMappings.Add("MODIFIED_FLAG", "MODIFIED_FLAG");
                    sqlbc.WriteToServer(oDsQuerySync.Tables[0]);
                }
                #endregion

                #region Adding changed checkItems for new Schedule ID.
                List<TB_M_SPEC_CHECKLIST_MAPPING> tmpCheckItem = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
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

            if (tmpDeleteList.Count > 0)
            {
                string deletePkids = string.Join(",", tmpDeleteList.Select(x => x.PK_ID).ToArray());
                DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select PK_ID_SPEC_CHECK_ITEM_MAP from TB_R_VEH_DEFECT_H where PK_ID_SPEC_CHECK_ITEM_MAP in (" + deletePkids + ")");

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
                        bool isReturn = false;
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows.Count) > 0)
                        {
                            //isReturn = true;
                            //if (op.returnMessage != null)
                            //{
                            //    op.returnMessage = op.returnMessage + ", transactions";
                            //}
                            //else
                            //{
                            //    op.returnMessage = "Some mappings are referenced to transactions";
                            //}

                        }

                        if (isReturn == true)
                        {
                            op.returnValue = -9;
                            return -1;
                        }
                    }

                

                List<TB_M_SPEC_CHECKLIST_MAPPING> tmpConmap = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                whereCondition = "WHERE PK_ID in (" + deletePkids + ")";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpConmap);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                foreach (var item in tmpConmap)
                {
                    var edit = tmpDeleteList.Where(x => x.PK_ID == item.PK_ID).ToList();
                    item.IS_ACTIVE = false;
                    item.UPDATE_BY = edit[0].UPDATE_BY;
                    item.UPDATE_DATE = DateTime.Now;
                    if(ip.PK_ID_SCHEDULE == item.START_SCHEDULE_PK_ID)
                    {
                        item.MODIFIED_DESCRIPTION = "Delete";
                    }
                    item.END_SCHEDULE_PK_ID = ip.PK_ID_SCHEDULE;
                }

                rc = dbc.Save(ref errorMessage, ref tmpConmap);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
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
            return rc;
        }

        public int ProcesSync(ref PutSpecCheckItemMappingEditIP ip)
        {
            string connectionString = ip.databaseCon;
            string Plant = ip.PlantCode;
            string sqlQuery = $@"
               	CREATE TABLE #CheckUpdateIDs (PK_ID INT);
                   
               INSERT INTO #CheckUpdateIDs (PK_ID)
               SELECT PK_ID
               FROM TB_M_SPEC_CHECKLIST_MAPPING
               WHERE CONVERT(DATE, UPDATE_DATE) = CONVERT(DATE, GETDATE()) 
               AND CAST(CREATED_DATE AS DATETIME2(0)) <> CAST(UPDATE_DATE AS DATETIME2(0)) 
               
               IF EXISTS (SELECT 1 FROM #CheckUpdateIDs)
               BEGIN
               
               WITH RankedSync AS (
                   SELECT *,
                       ROW_NUMBER() OVER (PARTITION BY ID ORDER BY PK_ID DESC) AS RN
                   FROM TB_M_PROCESS_MASTER_SYNC
                   WHERE TABLE_NAME = 'TB_M_SPEC_CHECKLIST_MAPPING' --AND QUERY_STRING LIKE 'UPDATE%'  
                     AND ID IN (SELECT PK_ID FROM #CheckUpdateIDs) 
               )
               
               SELECT
                     RSYNC.QUERY_STRING AS OLD_QUERY_STRING,
                     'UPDATE TB_M_SPEC_CHECKLIST_MAPPING SET ' + 
                     'PK_ID_PROCESS = ' + CAST(MAPPING.PK_ID_PROCESS AS VARCHAR) + ', ' +
                     'PK_ID_MODEL = ' + CAST(MAPPING.PK_ID_MODEL AS VARCHAR) + ', ' +
                     'PK_ID_KATASHIKI = ' + CAST(MAPPING.PK_ID_KATASHIKI AS VARCHAR) + ', ' +
                     'PK_ID_SUFFIX = ' + CAST(MAPPING.PK_ID_SUFFIX AS VARCHAR) + ', ' +
                     'PK_ID_COLOR = ' + CAST(MAPPING.PK_ID_COLOR AS VARCHAR) + ', ' +
                     'PK_ID_SPEC_CHECK_ITEM = ' + CAST(MAPPING.PK_ID_SPEC_CHECK_ITEM AS VARCHAR) + ', ' +
                     'SPEC_CHECK_ITEM_SEQUENCE = ' + CAST(MAPPING.SPEC_CHECK_ITEM_SEQUENCE AS VARCHAR) + ', ' +
                     'PK_ID_STANDARD_SPEC = ' + CAST(MAPPING.PK_ID_STANDARD_SPEC AS VARCHAR) + ', ' +
                     'IS_ACTIVE = ' + CAST(MAPPING.IS_ACTIVE AS VARCHAR) + ', ' +
                     'PK_ID_MANUAL = ' + ISNULL(CAST(MAPPING.PK_ID_MANUAL AS VARCHAR), 'NULL') + ', ' +
                     'PK_ID_PLANT = ' + ISNULL(CAST(MAPPING.PK_ID_PLANT AS VARCHAR), 'NULL') + ', ' +
                     'PK_ID_DIVISION = ' + ISNULL(CAST(MAPPING.PK_ID_DIVISION AS VARCHAR), 'NULL') + ', ' +
                     'START_SCHEDULE_PK_ID = ' + ISNULL(CAST(MAPPING.START_SCHEDULE_PK_ID AS VARCHAR), 'NULL') + ', ' +
                     'END_SCHEDULE_PK_ID = ' + ISNULL(CAST(MAPPING.END_SCHEDULE_PK_ID AS VARCHAR), 'NULL') + ', ' +
                     'MODIFIED_DESCRIPTION = ' + ISNULL('''' + MAPPING.MODIFIED_DESCRIPTION + '''', 'NULL') +
                     ' WHERE PK_ID = ' + CAST(MAPPING.PK_ID AS VARCHAR) AS QUERY_STRING,
                     MAPPING.PK_ID ,MAPPING.PK_ID_DIVISION,MAPPING.START_SCHEDULE_PK_ID,MAPPING.END_SCHEDULE_PK_ID INTO #UpdateQueryTemp
                 FROM TB_M_SPEC_CHECKLIST_MAPPING MAPPING
                 JOIN RankedSync RSYNC
                     ON RSYNC.ID = MAPPING.PK_ID
                     AND RSYNC.RN = 1 
                 WHERE REPLACE(REPLACE(REPLACE( 
                     'UPDATE TB_M_SPEC_CHECKLIST_MAPPING SET ' + 
                     'PK_ID_PROCESS = ' + CAST(MAPPING.PK_ID_PROCESS AS VARCHAR) + ', ' +
                     'PK_ID_MODEL = ' + CAST(MAPPING.PK_ID_MODEL AS VARCHAR) + ', ' +
                     'PK_ID_KATASHIKI = ' + CAST(MAPPING.PK_ID_KATASHIKI AS VARCHAR) + ', ' +
                     'PK_ID_SUFFIX = ' + CAST(MAPPING.PK_ID_SUFFIX AS VARCHAR) + ', ' +
                     'PK_ID_COLOR = ' + CAST(MAPPING.PK_ID_COLOR AS VARCHAR) + ', ' +
                     'PK_ID_SPEC_CHECK_ITEM = ' + CAST(MAPPING.PK_ID_SPEC_CHECK_ITEM AS VARCHAR) + ', ' +
                     'SPEC_CHECK_ITEM_SEQUENCE = ' + CAST(MAPPING.SPEC_CHECK_ITEM_SEQUENCE AS VARCHAR) + ', ' +
                     'PK_ID_STANDARD_SPEC = ' + CAST(MAPPING.PK_ID_STANDARD_SPEC AS VARCHAR) + ', ' +
                     'IS_ACTIVE = ' + CAST(MAPPING.IS_ACTIVE AS VARCHAR) + ', ' +
                     'PK_ID_MANUAL = ' + ISNULL(CAST(MAPPING.PK_ID_MANUAL AS VARCHAR), 'NULL') + ', ' +
                     'PK_ID_PLANT = ' + ISNULL(CAST(MAPPING.PK_ID_PLANT AS VARCHAR), 'NULL') + ', ' +
                     'PK_ID_DIVISION = ' + ISNULL(CAST(MAPPING.PK_ID_DIVISION AS VARCHAR), 'NULL') + ', ' +
                     'START_SCHEDULE_PK_ID = ' + ISNULL(CAST(MAPPING.START_SCHEDULE_PK_ID AS VARCHAR), 'NULL') + ', ' +
                     'END_SCHEDULE_PK_ID = ' + ISNULL(CAST(MAPPING.END_SCHEDULE_PK_ID AS VARCHAR), 'NULL') + ', ' +
                     'MODIFIED_DESCRIPTION = ' + ISNULL('''' + MAPPING.MODIFIED_DESCRIPTION + '''', 'NULL') +
                     ' WHERE PK_ID = ' + CAST(MAPPING.PK_ID AS VARCHAR),' ', ''), CHAR(13), ''), CHAR(10), '')
                     <> REPLACE(REPLACE(REPLACE(RSYNC.QUERY_STRING, ' ', ''), CHAR(13), ''), CHAR(10), '');
               INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME, ID, PLANT_CD,PK_ID_DIVISION,SCHEDULE_PK_ID)
               SELECT QUERY_STRING, 'TB_M_SPEC_CHECKLIST_MAPPING', PK_ID, '{Plant}',PK_ID_DIVISION,CASE 
                   WHEN END_SCHEDULE_PK_ID IS NULL OR LTRIM(RTRIM(END_SCHEDULE_PK_ID)) = '' 
                       THEN START_SCHEDULE_PK_ID 
                   ELSE END_SCHEDULE_PK_ID 
               END
               FROM #UpdateQueryTemp;
               
               INSERT INTO TB_SYNC_LOG (OLD_QUERY,UPDATED_QUERY, IS_PHOTO,PK_ID,PK_ID_PROCESS_SYNC, CREATED_DATE)
               SELECT OLD_QUERY_STRING,QUERY_STRING, 0,PK_ID,(SELECT TOP 1  PK_ID FROM TB_M_PROCESS_MASTER_SYNC ORDER BY PK_ID DESC), GETDATE()
               FROM #UpdateQueryTemp;
               
               DROP TABLE #UpdateQueryTemp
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
                log.Error("ProcessSync error PutSpecCheckItemMappingEdit: " + ex.Message);
                return -1;
            }
        }

        public int GetSpecItemMappingCount(ref PutSpecCheckItemMappingEditIP ip, ref PutSpecCheckItemMappingEditOP op)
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
                                         "' and PK_ID_MANUAL = '" + ip.delValues[i].manualPkid +
                                         "' and PK_ID_KATASHIKI = '" + ip.delValues[i].katashikiPkid +
                                         "' and IS_ACTIVE = 1";

                string strQuery = "select Count(*) as tmpRow from TB_M_SPEC_CHECKLIST_MAPPING " + tempQuery;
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

        public int GetSpecItemMergeValidate(ref PutSpecCheckItemMappingEditIP ip, ref PutSpecCheckItemMappingEditOP op)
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
                                         "' and PK_ID_MANUAL = '" + ip.MergeValues[i].manualPkid +
                                         "' and PK_ID_KATASHIKI = '" + ip.MergeValues[i].katashikiPkid +
                                         "' and PK_ID_SPEC_CHECK_ITEM = '" + ip.MergeValues[i].specitemPkid +
                                         "' and IS_ACTIVE = 1 ";

                string strQuery = "select Count(*) as tmpRow from TB_M_SPEC_CHECKLIST_MAPPING " + tempQuery;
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
                    tmp.suffix = ip.MergeValues[i].suffixPkid;
                    tmp.process = ip.MergeValues[i].processPkid;
                    tmp.specitem = ip.MergeValues[i].specitemPkid;
                    tmp.manual = ip.MergeValues[i].manualPkid;
                    op.returnList.Add(tmp);
                }
            }

            op.returnValue = 2;

            return rc;
        }

        public int PutSpecItemMerge(ref PutSpecCheckItemMappingEditIP ip, ref PutSpecCheckItemMappingEditOP op)
        {
            string processValues = string.Join(",", ip.delValues.Select(x => x.processPkid).Distinct().ToArray());

            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpMapping = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            whereCondition = " Where PK_ID_PROCESS in ( " + processValues + " ) and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMapping);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSpecItem = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpValues = new List<TB_M_SPEC_CHECKLIST_MAPPING>();

            foreach (var item in ip.SpecCheckItemMapMaster)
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

                    var SelectedItems = ip.SpecCheckItemMapMaster.Where(x => x.PK_ID_PROCESS == item.PK_ID_PROCESS
                               && x.PK_ID_PLANT == item.PK_ID_PLANT
                                && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                                && x.PK_ID_MODEL == item.PK_ID_MODEL
                               && x.PK_ID_SUFFIX == item.PK_ID_SUFFIX
                               && x.PK_ID_MANUAL == item.PK_ID_MANUAL
                               && x.PK_ID_COLOR == item.PK_ID_COLOR
                               ).ToList();

                    if (mapItems.Count == 0)
                    {
                        for (int i = 0; i < SelectedItems.Count; i++)
                        {
                            TB_M_SPEC_CHECKLIST_MAPPING data = new TB_M_SPEC_CHECKLIST_MAPPING();
                            data = SelectedItems[i];
                            data.SPEC_CHECK_ITEM_SEQUENCE = i + 1;
                            data.CREATED_DATE = DateTime.Now;
                            data.UPDATE_DATE = DateTime.Now;
                            data.IS_ACTIVE = true;
                            data.START_SCHEDULE_PK_ID = ip.PK_ID_SCHEDULE;
                            data.END_SCHEDULE_PK_ID = null;
                            data.MODIFIED_DESCRIPTION = "Merge";
                            tmpSpecItem.Add(data);
                        }
                    }

                    if (mapItems.Count > 0)
                    {
                        var specItemCount = mapItems.OrderByDescending(x => x.SPEC_CHECK_ITEM_SEQUENCE).First().SPEC_CHECK_ITEM_SEQUENCE;

                        for (int i = 0; i < SelectedItems.Count; i++)
                        {
                            specItemCount += 1;
                            TB_M_SPEC_CHECKLIST_MAPPING data = new TB_M_SPEC_CHECKLIST_MAPPING();
                            data = SelectedItems[i];
                            data.SPEC_CHECK_ITEM_SEQUENCE = specItemCount;
                            data.CREATED_DATE = DateTime.Now;
                            data.UPDATE_DATE = DateTime.Now;
                            data.IS_ACTIVE = true;
                            data.START_SCHEDULE_PK_ID = ip.PK_ID_SCHEDULE;
                            data.END_SCHEDULE_PK_ID = null;
                            data.MODIFIED_DESCRIPTION = "Merge";
                            tmpSpecItem.Add(data);
                        }
                    }
                    tmpValues.Add(SelectedItems[0]);
                }
            }

            rc = dbc.Save(ref errorMessage, ref tmpSpecItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            //if (tmpSpecItem.Count > 0)
            //{
            //    PutSpecCheckItemMappingNewIP newIp = new PutSpecCheckItemMappingNewIP();
            //    PutSpecCheckItemMappingNewOP newOp = new PutSpecCheckItemMappingNewOP();
            //    PutSpecCheckItemMappingNewBL BL = new PutSpecCheckItemMappingNewBL(ref dbc);
            //    newIp.SpecCheckItemMapMaster = tmpSpecItem;
            //    newIp.databaseCon = ip.databaseCon;
            //    newIp.PK_ID_SCHEDULE = ip.PK_ID_SCHEDULE;
            //    newIp.IS_COPYDATA = true;
            //    int rc = BL.PutSpecCheckItemMappingNew(ref newIp, ref newOp);
            //    if (rc < 0)
            //    {
            //        log.Error("Error: " + errorMessage);
            //        op.returnMessage = newOp.returnMessage;
            //        op.returnValue = newOp.returnValue;
            //        return rc;
            //    }
            //}

            op.returnValue = 2;

            return rc;
        }

        public int PutSpecItemDelete(ref PutSpecCheckItemMappingEditIP ip, ref PutSpecCheckItemMappingEditOP op)
        {
            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpValues = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            string Value = ip.IsScheduleEdit ? "'Y'" : "null";
            foreach (var item in ip.SpecCheckItemMapMaster)
            {
                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                item.END_SCHEDULE_PK_ID = item.END_SCHEDULE_PK_ID != 0 || item.END_SCHEDULE_PK_ID == null ? item.END_SCHEDULE_PK_ID : null;
                var some = tmpValues.Any(x => x.PK_ID_PROCESS == item.PK_ID_PROCESS
                               && x.PK_ID_PLANT == item.PK_ID_PLANT
                                && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                                 && x.PK_ID_MODEL == item.PK_ID_MODEL
                               && x.PK_ID_SUFFIX == item.PK_ID_SUFFIX
                               && x.PK_ID_MANUAL == item.PK_ID_MANUAL
                               && x.PK_ID_COLOR == item.PK_ID_COLOR
                                && x.START_SCHEDULE_PK_ID == item.START_SCHEDULE_PK_ID);

                if (!some)
                {
                    var SelectedItems = ip.SpecCheckItemMapMaster.Where(x => x.PK_ID_PROCESS == item.PK_ID_PROCESS
                               && x.PK_ID_PLANT == item.PK_ID_PLANT
                                && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                                && x.PK_ID_MODEL == item.PK_ID_MODEL
                               && x.PK_ID_SUFFIX == item.PK_ID_SUFFIX
                               && x.PK_ID_MANUAL == item.PK_ID_MANUAL
                               && x.PK_ID_COLOR == item.PK_ID_COLOR).ToList();

                    string specitems = string.Join(",", SelectedItems.Select(x => x.PK_ID_SPEC_CHECK_ITEM).Distinct().ToArray());
                    if (item.START_SCHEDULE_PK_ID == ip.PK_ID_SCHEDULE)
                    {
                        whereCondition = " Update TB_M_SPEC_CHECKLIST_MAPPING set UPDATE_DATE='"+ date +"', UPDATE_BY = '" + ip.SpecCheckItemMapMaster[0].UPDATE_BY + "', IS_ACTIVE = 0 , END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE + ",MODIFIED_DESCRIPTION='Delete'" +
                                        " Where PK_ID_PROCESS = " + item.PK_ID_PROCESS +
                                        " and PK_ID_PLANT = " + item.PK_ID_PLANT +
                                         " and PK_ID_DIVISION = " + item.PK_ID_DIVISION +
                                         " and PK_ID_SUFFIX = " + item.PK_ID_SUFFIX +
                                        " and PK_ID_MODEL = " + item.PK_ID_MODEL +
                                        " and PK_ID_COLOR = " + item.PK_ID_COLOR +
                                        " and PK_ID_MANUAL = " + item.PK_ID_MANUAL +
                                         //" and START_SCHEDULE_PK_ID=" + item.START_SCHEDULE_PK_ID +
                                        " and PK_ID_SPEC_CHECK_ITEM in (" + specitems +
                                        ") and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL";
                    }
                    else
                    {
                        whereCondition = " Update TB_M_SPEC_CHECKLIST_MAPPING set UPDATE_DATE='"+ date + "', UPDATE_BY = '" + ip.SpecCheckItemMapMaster[0].UPDATE_BY + "', IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE +
                                        " Where PK_ID_PROCESS = " + item.PK_ID_PROCESS +
                                        " and PK_ID_PLANT = " + item.PK_ID_PLANT +
                                         " and PK_ID_DIVISION = " + item.PK_ID_DIVISION +
                                         " and PK_ID_SUFFIX = " + item.PK_ID_SUFFIX +
                                        " and PK_ID_MODEL = " + item.PK_ID_MODEL +
                                        " and PK_ID_COLOR = " + item.PK_ID_COLOR +
                                        " and PK_ID_MANUAL = " + item.PK_ID_MANUAL +
                                        // " and START_SCHEDULE_PK_ID=" + item.START_SCHEDULE_PK_ID +
                                        " and PK_ID_SPEC_CHECK_ITEM in (" + specitems +
                                        ") and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL";
                    }
                    List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSepc = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                    string NewCondition = " Where PK_ID_PROCESS = " + item.PK_ID_PROCESS +
                                        " and PK_ID_PLANT = " + item.PK_ID_PLANT +
                                         " and PK_ID_DIVISION = " + item.PK_ID_DIVISION +
                                         " and PK_ID_SUFFIX = " + item.PK_ID_SUFFIX +
                                        " and PK_ID_MODEL = " + item.PK_ID_MODEL +
                                        " and PK_ID_COLOR = " + item.PK_ID_COLOR +
                                        " and PK_ID_MANUAL = " + item.PK_ID_MANUAL +
                                        //" and START_SCHEDULE_PK_ID=" + item.START_SCHEDULE_PK_ID +
                                        " and PK_ID_SPEC_CHECK_ITEM in (" + specitems +
                                        ") and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL";
                    rc = dbc.Select(ref errorMessage, NewCondition, ref tmpSepc);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    string SpecMapPkid = string.Join(",", tmpSepc.Select(x => x.PK_ID));

                    if (SpecMapPkid != "")
                    {
                        string queryCondition = "";
                        if (ip.PK_ID_SCHEDULE == item.START_SCHEDULE_PK_ID)
                        {
                            queryCondition = "UPDATE TB_M_SPEC_CHECKLIST_MAPPING SET IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE + ", MODIFIED_DESCRIPTION=''Delete'' WHERE PK_ID in (" + SpecMapPkid + ")";
                        }
                        else
                        {
                            queryCondition = "UPDATE TB_M_SPEC_CHECKLIST_MAPPING SET  IS_ACTIVE = 0,END_SCHEDULE_PK_ID=" + ip.PK_ID_SCHEDULE + " WHERE PK_ID in (" + SpecMapPkid + ")";
                        }

                        string Condition = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" + queryCondition + "','TB_M_SPEC_CHECKLIST_MAPPING',0,'','','" + ip.PlantCode + "','','" + ip.divisionPkId + "'," + ip.PK_ID_SCHEDULE + "," + Value + ")";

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

                    tmpValues.Add(SelectedItems[0]);
                }
            }

            op.returnValue = 2;

            return rc;
        }
    }
}
