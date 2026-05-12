using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMappingMaster;
using System.Collections.Generic;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMappingMaster
{
    public class PutSpecCheckItemMappingNewBL : BusinessLogicBC
    {
        public PutSpecCheckItemMappingNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Spec CheckItemMapping master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemMappingNew(ref PutSpecCheckItemMappingNewIP ip, ref PutSpecCheckItemMappingNewOP op)
        {
            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpCheckItem = new List<TB_M_SPEC_CHECKLIST_MAPPING>();

            for (int i = 0; i < ip.SpecCheckItemMapMaster.Count; i++)
            {
                ip.SpecCheckItemMapMaster[i].CREATED_DATE = DateTime.Now;
                ip.SpecCheckItemMapMaster[i].UPDATE_DATE = DateTime.Now;
                ip.SpecCheckItemMapMaster[i].IS_ACTIVE = true;
                ip.SpecCheckItemMapMaster[i].START_SCHEDULE_PK_ID = ip.PK_ID_SCHEDULE;
                ip.SpecCheckItemMapMaster[i].END_SCHEDULE_PK_ID = null;
                if (!ip.IS_COPYDATA)
                {
                    ip.SpecCheckItemMapMaster[i].MODIFIED_DESCRIPTION = "Added";
                }
            }

            tmpCheckItem = ip.SpecCheckItemMapMaster;

            rc = dbc.Save(ref errorMessage, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.SpecCheckItemMapMaster.Add(tmpCheckItem[0]);

            string specItemIds = string.Join(",", tmpCheckItem.Select(x => x.PK_ID));
            ip.SpecItemIDs = specItemIds;

            rc = ProcesSync(ref ip);
            if (rc < 0)
            {
                op.returnValue = rc;
                op.returnMessage = "Process sync failed";
                return rc;
            }

            return rc;
        }

        public int ProcesSync(ref PutSpecCheckItemMappingNewIP ip)
        {
            string connectionString = ip.databaseCon;
            string SpecChecklistMappingIDs = ip.SpecItemIDs;
            string Plant = ip.PlantCode;
            string sqlQuery = $@"
               CREATE TABLE #SpecChecklistMappingIDs (PK_ID INT);
                CREATE TABLE #ProcessSyncIDs (ID INT);
                CREATE TABLE #MissingIDs (PK_ID INT);
            
                INSERT INTO #SpecChecklistMappingIDs (PK_ID)
                SELECT PK_ID
                FROM TB_M_SPEC_CHECKLIST_MAPPING
                WHERE PK_ID IN ({SpecChecklistMappingIDs});
            
                INSERT INTO #ProcessSyncIDs (ID)
                SELECT DISTINCT ID FROM TB_M_PROCESS_MASTER_SYNC
                WHERE TABLE_NAME = 'TB_M_SPEC_CHECKLIST_MAPPING' AND QUERY_STRING LIKE 'INSERT%'
                AND ID IN ({SpecChecklistMappingIDs});
            
                INSERT INTO #MissingIDs (PK_ID)
                SELECT PK_ID FROM #SpecChecklistMappingIDs
                WHERE PK_ID NOT IN (SELECT ID FROM #ProcessSyncIDs);
            
            		IF EXISTS (SELECT 1 FROM #MissingIDs)
            BEGIN
                
                SELECT
                   'INSERT INTO TB_M_SPEC_CHECKLIST_MAPPING(PK_ID, PK_ID_PROCESS, PK_ID_MODEL, PK_ID_KATASHIKI, PK_ID_SUFFIX, PK_ID_COLOR, PK_ID_SPEC_CHECK_ITEM, SPEC_CHECK_ITEM_SEQUENCE, PK_ID_STANDARD_SPEC, IS_ACTIVE, PK_ID_MANUAL, PK_ID_PLANT, PK_ID_DIVISION, START_SCHEDULE_PK_ID, END_SCHEDULE_PK_ID, MODIFIED_DESCRIPTION) VALUES('
                   + CAST(PK_ID AS VARCHAR) + ', '
                   + CAST(PK_ID_PROCESS AS VARCHAR) + ', '
                   + CAST(PK_ID_MODEL AS VARCHAR) + ', '
                   + CAST(PK_ID_KATASHIKI AS VARCHAR) + ', '
                   + CAST(PK_ID_SUFFIX AS VARCHAR) + ', '
                   + CAST(PK_ID_COLOR AS VARCHAR) + ', '
                   + CAST(PK_ID_SPEC_CHECK_ITEM AS VARCHAR) + ', '
                   + CAST(SPEC_CHECK_ITEM_SEQUENCE AS VARCHAR) + ', '
                   + CAST(PK_ID_STANDARD_SPEC AS VARCHAR) + ', '
                   + CAST(IS_ACTIVE AS VARCHAR) + ', '
                   + ISNULL(CAST(PK_ID_MANUAL AS VARCHAR), 'NULL') + ', '
                   + ISNULL(CAST(PK_ID_PLANT AS VARCHAR), 'NULL') + ', '
                   + ISNULL(CAST(PK_ID_DIVISION AS VARCHAR), 'NULL') + ', '
                   + ISNULL(CAST(START_SCHEDULE_PK_ID AS VARCHAR), 'NULL') + ', '
                   + ISNULL(CAST(END_SCHEDULE_PK_ID AS VARCHAR), 'NULL') + ', '
                   + ISNULL('''' + MODIFIED_DESCRIPTION + '''', 'NULL') +
                   ');' AS QUERY_STRING,
                    PK_ID,PK_ID_DIVISION,START_SCHEDULE_PK_ID INTO #InsertQueryTemp
                FROM TB_M_SPEC_CHECKLIST_MAPPING
                WHERE PK_ID IN (SELECT PK_ID FROM #MissingIDs)
            
             INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME, ID, PLANT_CD,PK_ID_DIVISION,SCHEDULE_PK_ID)
             SELECT QUERY_STRING, 'TB_M_SPEC_CHECKLIST_MAPPING', PK_ID, '{Plant}',PK_ID_DIVISION,START_SCHEDULE_PK_ID
             FROM #InsertQueryTemp;
             
             INSERT INTO TB_SYNC_LOG (OLD_QUERY,UPDATED_QUERY, IS_PHOTO,PK_ID,PK_ID_PROCESS_SYNC, CREATED_DATE)
             SELECT '',QUERY_STRING, 0,PK_ID,(SELECT TOP 1  PK_ID FROM TB_M_PROCESS_MASTER_SYNC ORDER BY PK_ID DESC), GETDATE()
             FROM #InsertQueryTemp;
             
             DROP TABLE #InsertQueryTemp
             END
            	
                DROP TABLE #SpecChecklistMappingIDs;
                DROP TABLE  #ProcessSyncIDs;
                DROP TABLE  #MissingIDs;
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
                log.Error("ProcessSync error PutSpecCheckItemMappingNewBL: " + ex.Message);
                return -1;
            }
        }

        public int PutSpecCheckItemMappingNewOld(ref PutSpecCheckItemMappingNewIP ip, ref PutSpecCheckItemMappingNewOP op)
        {
            DataSet oDsCheckItems = new DataSet();
            DataTable oDtCheckItem = new DataTable();
            DataSet oDsQuerySync = new DataSet();
            DataTable oDtQuerySync = new DataTable();
            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSpecItem = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            DataTable oDtUnSyncCheckItem = new DataTable();
            try
            {
                SqlConnection sqlConn = new SqlConnection(ip.databaseCon);

                if (ip.SpecCheckItemMapMaster.Count > 0)
                {
                    #region Columns - SpecItem Mapping

                    oDtCheckItem.Columns.Add("PK_ID_PROCESS", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_MODEL", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_KATASHIKI", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_SUFFIX", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_COLOR", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_SPEC_CHECK_ITEM", typeof(decimal));
                    oDtCheckItem.Columns.Add("SPEC_CHECK_ITEM_SEQUENCE", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_STANDARD_SPEC", typeof(decimal));
                    oDtCheckItem.Columns.Add("IS_ACTIVE", typeof(Boolean));
                    oDtCheckItem.Columns.Add("CREATED_BY");
                    oDtCheckItem.Columns.Add("CREATED_DATE", typeof(DateTime));
                    oDtCheckItem.Columns.Add("UPDATE_BY");
                    oDtCheckItem.Columns.Add("UPDATE_DATE", typeof(DateTime));

                    #endregion

                    #region Assign data to dataset - SpecItem Mapping

                    for (int i = 0; i < ip.SpecCheckItemMapMaster.Count; i++)
                    {
                        DataRow chkItem = oDtCheckItem.NewRow();
                        chkItem["PK_ID_PROCESS"] = ip.SpecCheckItemMapMaster[i].PK_ID_PROCESS;
                        chkItem["PK_ID_MODEL"] = ip.SpecCheckItemMapMaster[i].PK_ID_MODEL;
                        chkItem["PK_ID_KATASHIKI"] = ip.SpecCheckItemMapMaster[i].PK_ID_KATASHIKI;
                        chkItem["PK_ID_SUFFIX"] = ip.SpecCheckItemMapMaster[i].PK_ID_SUFFIX;
                        chkItem["PK_ID_COLOR"] = ip.SpecCheckItemMapMaster[i].PK_ID_COLOR;
                        chkItem["PK_ID_SPEC_CHECK_ITEM"] = ip.SpecCheckItemMapMaster[i].PK_ID_SPEC_CHECK_ITEM;
                        chkItem["SPEC_CHECK_ITEM_SEQUENCE"] = ip.SpecCheckItemMapMaster[i].SPEC_CHECK_ITEM_SEQUENCE;
                        chkItem["PK_ID_STANDARD_SPEC"] = ip.SpecCheckItemMapMaster[i].PK_ID_STANDARD_SPEC;
                        chkItem["IS_ACTIVE"] = true;
                        chkItem["CREATED_BY"] = ip.SpecCheckItemMapMaster[i].CREATED_BY != null ? ip.SpecCheckItemMapMaster[i].CREATED_BY : string.Empty;
                        chkItem["CREATED_DATE"] = DateTime.Now;
                        chkItem["UPDATE_BY"] = ip.SpecCheckItemMapMaster[i].UPDATE_BY != null ? ip.SpecCheckItemMapMaster[i].UPDATE_BY : string.Empty;
                        chkItem["UPDATE_DATE"] = DateTime.Now;

                        oDtCheckItem.Rows.Add(chkItem);
                    }
                    oDsCheckItems.Tables.Add(oDtCheckItem);

                    #endregion

                    #region DB Insertion - SpecItem Mapping

                    sqlConn.Open();
                    using (SqlBulkCopy sqlbc = new SqlBulkCopy(sqlConn))
                    {
                        sqlbc.DestinationTableName = "TB_M_SPEC_CHECKLIST_MAPPING";
                        sqlbc.ColumnMappings.Add("PK_ID_PROCESS", "PK_ID_PROCESS");
                        sqlbc.ColumnMappings.Add("PK_ID_MODEL", "PK_ID_MODEL");
                        sqlbc.ColumnMappings.Add("PK_ID_KATASHIKI", "PK_ID_KATASHIKI");
                        sqlbc.ColumnMappings.Add("PK_ID_SUFFIX", "PK_ID_SUFFIX");
                        sqlbc.ColumnMappings.Add("PK_ID_COLOR", "PK_ID_COLOR");
                        sqlbc.ColumnMappings.Add("PK_ID_SPEC_CHECK_ITEM", "PK_ID_SPEC_CHECK_ITEM");
                        sqlbc.ColumnMappings.Add("SPEC_CHECK_ITEM_SEQUENCE", "SPEC_CHECK_ITEM_SEQUENCE");
                        sqlbc.ColumnMappings.Add("PK_ID_STANDARD_SPEC", "PK_ID_STANDARD_SPEC");
                        sqlbc.ColumnMappings.Add("IS_ACTIVE", "IS_ACTIVE");
                        sqlbc.ColumnMappings.Add("CREATED_BY", "CREATED_BY");
                        sqlbc.ColumnMappings.Add("CREATED_DATE", "CREATED_DATE");
                        sqlbc.ColumnMappings.Add("UPDATE_BY", "UPDATE_BY");
                        sqlbc.ColumnMappings.Add("UPDATE_DATE", "UPDATE_DATE");
                        sqlbc.WriteToServer(oDsCheckItems.Tables[0]);
                    }
                    #endregion

                    #region Fetch Inserted records with PK_ID

                    string strQuery = @"SELECT SM.PK_ID, SM.PK_ID_PROCESS ,SM.PK_ID_SUFFIX , SM.PK_ID_COLOR , SM.PK_ID_SPEC_CHECK_ITEM, SM.SPEC_CHECK_ITEM_SEQUENCE,
                                        SM.PK_ID_STANDARD_SPEC, SM.IS_ACTIVE ,PM.PLANT_CD,DM.PK_ID AS PK_ID_DIVISION
                                        FROM TB_M_SPEC_CHECKLIST_MAPPING SM
                                        JOIN TB_M_MODEL_MASTER MM ON SM.PK_ID_MODEL = MM.PK_ID
                                        JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID 
                                        JOIN TB_M_DIVISION_MASTER DM ON SM.PK_ID_DIVISION = DM.PK_ID 
                                        WHERE SM.PK_ID NOT IN(SELECT ID FROM TB_M_PROCESS_MASTER_SYNC WHERE TABLE_NAME = 'TB_M_SPEC_CHECKLIST_MAPPING') ORDER BY SM.PK_ID";
                    rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncCheckItem);
                    if (rc < 0)
                    {
                        throw new Exception(errorMessage);
                    }
                    TB_M_SPEC_CHECKLIST_MAPPING item = new TB_M_SPEC_CHECKLIST_MAPPING();
                    item.PK_ID = Convert.ToInt32(oDtUnSyncCheckItem.Rows[0]["PK_ID"]);
                    op.SpecCheckItemMapMaster.Add(item);
                    #endregion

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

                    #region Assign data to dataset - Sync Table

                    if (oDtUnSyncCheckItem != null && oDtUnSyncCheckItem.Rows != null && oDtUnSyncCheckItem.Rows.Count > 0)
                    {
                        foreach (DataRow dr in oDtUnSyncCheckItem.Rows)
                        {
                            decimal pkId = 0;
                            decimal isActive = 0;
                            decimal pkIdProcess = 0;
                            decimal pkIdSuffix = 0;
                            decimal pkIdColor = 0;
                            decimal pkIdstdSpec = 0;
                            decimal pkIdSpecSequence = 0;
                            decimal pkIdSpecitem = 0;

                            string InsertQry = string.Empty;

                            decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                            decimal.TryParse(dr["PK_ID_PROCESS"].ToString(), out pkIdProcess);
                            decimal.TryParse(dr["PK_ID_SUFFIX"].ToString(), out pkIdSuffix);
                            decimal.TryParse(dr["PK_ID_COLOR"].ToString(), out pkIdColor);
                            decimal.TryParse(dr["PK_ID_SPEC_CHECK_ITEM"].ToString(), out pkIdSpecitem);
                            decimal.TryParse(dr["SPEC_CHECK_ITEM_SEQUENCE"].ToString(), out pkIdSpecSequence);
                            decimal.TryParse(dr["PK_ID_STANDARD_SPEC"].ToString(), out pkIdstdSpec);
                            decimal.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);
                            string plantCode = dr["PLANT_CD"].ToString();
                            string divisionPkId = dr["PK_ID_DIVISION"].ToString();

                            if (dr["IS_ACTIVE"].ToString() == "True")
                            {
                                isActive = 1;
                            }

                            InsertQry = @"INSERT INTO TB_M_SPEC_CHECKLIST_MAPPING(PK_ID,PK_ID_PROCESS,PK_ID_SUFFIX,PK_ID_COLOR,PK_ID_SPEC_CHECK_ITEM,SPEC_CHECK_ITEM_SEQUENCE,PK_ID_STANDARD_SPEC,IS_ACTIVE) VALUES ({0},{1},{2},{3},{4},{5},{6},{7});";

                            List<string> param = new List<string>();
                            param.Add(pkId.ToString());
                            param.Add(pkIdProcess.ToString());
                            param.Add(pkIdSuffix.ToString());
                            param.Add(pkIdColor.ToString());
                            param.Add(pkIdSpecitem.ToString());
                            param.Add(pkIdSpecSequence.ToString());
                            param.Add(pkIdstdSpec.ToString());
                            param.Add(isActive.ToString());

                            InsertQry = string.Format(InsertQry, param.ToArray());

                            DataRow drSyncDetails = oDtQuerySync.NewRow();
                            drSyncDetails["QUERY_STRING"] = InsertQry;
                            drSyncDetails["TABLE_NAME"] = "TB_M_SPEC_CHECKLIST_MAPPING";
                            drSyncDetails["ID"] = pkId;
                            drSyncDetails["IMAGE_CONTENT"] = "";
                            drSyncDetails["FILE_PATH"] = "";
                            drSyncDetails["PLANT_CD"] = plantCode;
                            drSyncDetails["GROUP_ID"] = "";
                            drSyncDetails["PK_ID_DIVISION"] = divisionPkId;

                            oDtQuerySync.Rows.Add(drSyncDetails);
                        }
                    }

                    oDsQuerySync.Tables.Add(oDtQuerySync);

                    #endregion

                    #region DB Insertion - Sync Table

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
            }
            catch (Exception ex)
            {
                op.returnValue = -2;
                op.returnMessage = ex.Message;
            }

            return rc;
        }
    }
}
