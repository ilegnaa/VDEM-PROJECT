using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Data;
using System.Data.SqlClient;

namespace VDEM.Lib.BusinessLogic.ProcessMappingMaster
{
    public class PutProcessMappingEditBL : BusinessLogicBC
    {
        public PutProcessMappingEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Process Mapping master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutProcessMappingEdit(ref PutProcessMappingEditIP ip, ref PutProcessMappingEditOP op)
        {

            List<TB_M_PROCESS_GROUP_MAP> tmpAddList = new List<TB_M_PROCESS_GROUP_MAP>();
            List<TB_M_PROCESS_GROUP_MAP> tmpEditList = new List<TB_M_PROCESS_GROUP_MAP>();

            tmpAddList = ip.processMapMaster.Where(a => a.PK_ID == 0).ToList();
            tmpEditList = ip.processMapMaster.Where(a => a.PK_ID > 0).ToList();

            if (tmpAddList.Count > 0)
            {
                PutProcessMappingNewIP newIp = new PutProcessMappingNewIP();
                PutProcessMappingNewOP newOp = new PutProcessMappingNewOP();
                PutProcessMappingNewBL BL = new PutProcessMappingNewBL(ref dbc);
                newIp.processMapMaster = tmpAddList;
                newIp.databaseCon = ip.databaseCon;
                int rc = BL.PutProcessMappingNew(ref newIp, ref newOp);
                if (newOp.processMapMaster.Count > 0)
                {
                    op.processMapMaster = newOp.processMapMaster[0];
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
                    DataTable oDtUnSyncProcess = new DataTable();

                    string strQuery = @"Select PM.PLANT_CD from TB_M_GROUP_MASTER MM LEFT JOIN  TB_M_PLANT_MASTER PM ON PM.PK_ID = MM.PK_ID_PLANT WHERE MM.PK_ID = " + tmpEditList[0].PK_ID_GROUP;
                    rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncProcess);
                    if (rc < 0)
                    {
                        throw new Exception(errorMessage);
                    }

                    string plantCode = oDtUnSyncProcess.Rows[0]["PLANT_CD"].ToString();

                    //string strQuery2 = @"Select DM.PK_ID from TB_M_DIVISION_MASTER DM  WHERE DM.PK_ID = " + tmpEditList[0].PK_ID_DIVISION;
                    //rc = dbc.ExecuteSql(ref errorMessage, strQuery2, ref oDtUnSyncProcess);
                    //if (rc < 0)
                    //{
                    //    throw new Exception(errorMessage);
                    //}

                    string divisionPkId = tmpEditList[0].PK_ID_DIVISION.ToString(); // oDtUnSyncProcess.Rows[0]["PK_ID"].ToString();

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
                    #endregion

                    foreach (var item in tmpEditList)
                    {
                        string InsertQry = @"UPDATE TB_M_PROCESS_GROUP_MAP SET PK_ID_GROUP = {1}, UPDATE_BY = '{2}', UPDATE_DATE = GETDATE() where PK_ID = {0}";
                        string SyncQry = @"UPDATE TB_M_PROCESS_GROUP_MAP SET PK_ID_GROUP = {1} where PK_ID = {0}";


                        List<string> param = new List<string>();
                        param.Add(item.PK_ID.ToString());
                        param.Add(item.PK_ID_GROUP.ToString());
                        param.Add(item.UPDATE_BY);

                        InsertQry = string.Format(InsertQry, param.ToArray());
                        SyncQry = string.Format(SyncQry, param.ToArray());

                        updateQuery.Add(InsertQry);

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = SyncQry;
                        drSyncDetails["TABLE_NAME"] = "TB_M_PROCESS_GROUP_MAP";
                        drSyncDetails["ID"] = item.PK_ID;
                        drSyncDetails["IMAGE_CONTENT"] = "";
                        drSyncDetails["FILE_PATH"] = "";
                        drSyncDetails["PLANT_CD"] = plantCode;
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = divisionPkId;

                        oDtQuerySync.Rows.Add(drSyncDetails);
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
                        sqlbc.WriteToServer(oDsQuerySync.Tables[0]);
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
            return 2;
        }

        public int GetProcessMappingCount(ref PutProcessMappingEditIP ip, ref PutProcessMappingEditOP op)
        {
            for (int i = 0; i < ip.delValues.Count; i++)
            {
                DataTable oData = new DataTable();
                string tempQuery = "Where PK_ID_GROUP = '" + ip.delValues[i].groupPkid +
                                         " and PK_ID_PLANT = " + ip.delValues[i].plantPkid +
                                         " and PK_ID_DIVISION = " + ip.delValues[i].divisionPkid +
                                         " and PK_ID_DEPT= " + ip.delValues[i].deptPkid +
                                         " and PK_ID_LINE= " + ip.delValues[i].linePkid +
                                         "' and IS_ACTIVE = 1 ";
                

                string strQuery = "select Count(*) as tmpRow from TB_M_PROCESS_GROUP_MAP " + tempQuery;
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

                
            }

            op.returnValue = 2;

            return rc;
        }
        public int GetProcessMappingExists(ref PutProcessMappingEditIP ip, ref PutProcessMappingEditOP op)
        {
            int rc = 0;
            string errorMessage = string.Empty;
            DataTable oData = new DataTable();
            string strQuery = "SELECT COUNT(*) AS tmpRow FROM TB_M_PROCESS_GROUP_MAP WHERE PK_ID_GROUP = '" + ip.groupPkId + "'";
            log.Info("whereCondition : " + strQuery);

            // Execute the query
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }

            if (oData.Rows.Count > 0)
            {
                int rowCount = Convert.ToInt32(oData.Rows[0]["tmpRow"]);
                if (rowCount > 0)
                {
                    op.returnValue = 1; 
                    return rc;
                }
            }
            else
            {
                log.Error("No rows found.");
                op.returnValue = -1;
                op.returnMessage = "No rows found.";
                return -1;
            }
            op.returnValue = 2; 
            return rc;
        }



        public int PutProcessDelete(ref PutProcessMappingEditIP ip, ref PutProcessMappingEditOP op)
        {
            List<TB_M_PROCESS_GROUP_MAP> tmpValues = new List<TB_M_PROCESS_GROUP_MAP>();

            foreach (var item in ip.processMapMaster)
            {
                var some = tmpValues.Any(x => x.PK_ID_GROUP == item.PK_ID_GROUP
                               && x.PK_ID_PLANT == item.PK_ID_PLANT
                               && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                               && x.PK_ID_DEPT == item.PK_ID_DEPT
                               && x.PK_ID_LINE == item.PK_ID_LINE);

                if (!some)
                {
                    var SelectedItems = ip.processMapMaster.Where(x => x.PK_ID_GROUP == item.PK_ID_GROUP
                               && x.PK_ID_PLANT == item.PK_ID_PLANT
                               && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                               && x.PK_ID_DEPT == item.PK_ID_DEPT
                               && x.PK_ID_LINE == item.PK_ID_LINE).ToList();

                    List<decimal> lineIds = new List<decimal>();

                    foreach (TB_M_PROCESS_GROUP_MAP checks in SelectedItems)
                    {
                        var result = lineIds.Any(x => x == checks.PK_ID_LINE);

                        if (!result)
                        {
                            string Processs = string.Join(",", SelectedItems.Where(x => x.PK_ID_GROUP == checks.PK_ID_GROUP
                                              && x.PK_ID_PLANT == item.PK_ID_PLANT
                               && x.PK_ID_DIVISION == item.PK_ID_DIVISION
                               && x.PK_ID_DEPT == item.PK_ID_DEPT
                               && x.PK_ID_LINE == item.PK_ID_LINE).ToList().Select(x => x.PK_ID_PROCESS).Distinct().ToArray());

                            whereCondition = " Update TB_M_PROCESS_GROUP_MAP set IS_ACTIVE = 0" +
                                                " and PK_ID_PLANT = " + checks.PK_ID_PLANT +
                                                " and PK_ID_DIVISION = " + checks.PK_ID_DIVISION +
                                                " and PK_ID_DEPT = " + checks.PK_ID_DEPT +
                                                " and PK_ID_LINE = " + checks.PK_ID_LINE +
                                                " and PK_ID_GROUP = " + checks.PK_ID_GROUP +
                                                " and PK_ID_PROCESS in (" + Processs +
                                                ") and IS_ACTIVE = 1 ";

                            List<TB_M_PROCESS_GROUP_MAP> tmpSepc = new List<TB_M_PROCESS_GROUP_MAP>();
                            string NewCondition =
                                                " and PK_ID_PLANT = " + checks.PK_ID_PLANT +
                                                " and PK_ID_DIVISION = " + checks.PK_ID_DIVISION +
                                                " and PK_ID_DEPT = " + checks.PK_ID_DEPT +
                                                " and PK_ID_LINE = " + checks.PK_ID_LINE +
                                                 " and PK_ID_GROUP = " + checks.PK_ID_GROUP +
                                                " and PK_ID_PROCESS in (" + Processs +
                                                ") and IS_ACTIVE = 1 ";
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
                                string queryCondition = "Update TB_M_PROCESS_GROUP_MAP set IS_ACTIVE = 0 WHERE PK_ID in (" + checkMapPkid + ")";

                                string Condition = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" + queryCondition + "','TB_M_PROCESS_GROUP_MAP',0,'','','" + ip.plantName + "','','" + ip.divisionPkId + "',NULL,NULL)";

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
                            lineIds.Add(checks.PK_ID_LINE);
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
