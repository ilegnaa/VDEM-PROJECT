using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using System.Collections.Generic;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class PutCheckItemMappingNewBL : BusinessLogicBC
    {
        public PutCheckItemMappingNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new CheckItemMapping master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemMappingNew(ref PutCheckItemMappingNewIP ip, ref PutCheckItemMappingNewOP op)
        {
            
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpCheckItem = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();

            for (int i = 0; i < ip.checkItemMapMaster.Count; i++)
            {
                ip.checkItemMapMaster[i].CREATED_DATE = DateTime.Now;
                ip.checkItemMapMaster[i].UPDATE_DATE = DateTime.Now;
                ip.checkItemMapMaster[i].IS_ACTIVE = true;
                ip.checkItemMapMaster[i].START_SCHEDULE_PK_ID = Convert.ToDecimal(ip.PK_ID_SCHEDULE);
                ip.checkItemMapMaster[i].END_SCHEDULE_PK_ID = null;
                if (!ip.IS_COPYDATA)
                {
                    ip.checkItemMapMaster[i].MODIFIED_DESCRIPTION = "Added";
                }
            }

            tmpCheckItem = ip.checkItemMapMaster;

            rc = dbc.Save(ref errorMessage, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.checkItemMapMaster.Add(tmpCheckItem[0]);
            string checkItemIds = string.Join(",", tmpCheckItem.Select(x => x.PK_ID));
            ip.CheckItemIDs = checkItemIds;

            rc = ProcesSync(ref ip);
            if (rc < 0)
            {
                op.returnValue = rc;
                op.returnMessage = "Process sync failed";
                return rc;
            }
            return rc;
        }


        public int ProcesSync(ref PutCheckItemMappingNewIP ip)
        {
            string connectionString = ip.databaseCon;
            string CheckItemSfxPrMapIDs = ip.CheckItemIDs;
            string Plant = ip.PlantCode;
            string sqlQuery = $@"
                DECLARE @CheckItemSfxPrMapIDs TABLE (ID INT);
                 CREATE TABLE #CheckItemSfxPrMapIDs (PK_ID INT);
                 CREATE TABLE #ProcessSyncIDs (ID INT);
                 CREATE TABLE #MissingIDs (PK_ID INT);

                INSERT INTO #CheckItemSfxPrMapIDs (PK_ID)
				SELECT PK_ID
				FROM TB_M_CHECK_ITEM_SFX_PR_MAP
				WHERE PK_ID IN ({CheckItemSfxPrMapIDs});                 

                 INSERT INTO #ProcessSyncIDs (ID)
                 SELECT  DISTINCT ID
                 FROM TB_M_PROCESS_MASTER_SYNC 
                 WHERE TABLE_NAME = 'TB_M_CHECK_ITEM_SFX_PR_MAP' AND QUERY_STRING LIKE 'INSERT%'
                 AND ID IN ({CheckItemSfxPrMapIDs});
                 
                 INSERT INTO #MissingIDs (PK_ID)
                 SELECT PK_ID FROM #CheckItemSfxPrMapIDs
                 WHERE PK_ID NOT IN (SELECT ID FROM #ProcessSyncIDs);
                 
                 IF EXISTS (SELECT 1 FROM #MissingIDs)
                 BEGIN
                   SELECT
                    'INSERT INTO TB_M_CHECK_ITEM_SFX_PR_MAP(PK_ID, PK_ID_PROCESS, PK_ID_MODEL, PK_ID_KATASHIKI, PK_ID_SUFFIX, PK_ID_COLOR, PK_ID_AREA, AREA_SEQUENCE, PK_ID_INSP_CHECK_ITEM, INSP_CHECK_ITEM_SEQUENCE, IS_ACTIVE, PK_ID_MANUAL, PK_ID_PLANT, PK_ID_DIVISION, START_SCHEDULE_PK_ID, END_SCHEDULE_PK_ID, MODIFIED_DESCRIPTION) VALUES('
                    + CAST(PK_ID AS VARCHAR) + ', '
                    + CAST(PK_ID_PROCESS AS VARCHAR) + ', '
                    + CAST(PK_ID_MODEL AS VARCHAR) + ', '
                    + CAST(PK_ID_KATASHIKI AS VARCHAR) + ', '
                    + CAST(PK_ID_SUFFIX AS VARCHAR) + ', '
                    + CAST(PK_ID_COLOR AS VARCHAR) + ', '
                    + CAST(PK_ID_AREA AS VARCHAR) + ', '
                    + CAST(AREA_SEQUENCE AS VARCHAR) + ', '
                    + CAST(PK_ID_INSP_CHECK_ITEM AS VARCHAR) + ', '
                    + CAST(INSP_CHECK_ITEM_SEQUENCE AS VARCHAR) + ', '
                    + CAST(IS_ACTIVE AS VARCHAR) + ', '
                    + CAST(PK_ID_MANUAL AS VARCHAR) + ', '
                    + CAST(PK_ID_PLANT AS VARCHAR) + ', '
                    + CAST(PK_ID_DIVISION AS VARCHAR) + ', '
                    + CAST(START_SCHEDULE_PK_ID AS VARCHAR) + ', '
                    + CAST(END_SCHEDULE_PK_ID AS VARCHAR) + ', '
                    + ISNULL('''' + MODIFIED_DESCRIPTION + '''', 'NULL') + ');' AS QUERY_STRING,
                    'TB_M_CHECK_ITEM_SFX_PR_MAP' AS TABLE_NAME,
                    PK_ID,
                    '{Plant}' AS PLANT_CD,PK_ID_DIVISION,START_SCHEDULE_PK_ID
                INTO #InsertCheckItemMap
                FROM TB_M_CHECK_ITEM_SFX_PR_MAP
                WHERE PK_ID IN (SELECT PK_ID FROM #MissingIDs);
                
                INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME, ID, PLANT_CD,PK_ID_DIVISION,SCHEDULE_PK_ID)
                SELECT QUERY_STRING, TABLE_NAME, PK_ID, PLANT_CD,PK_ID_DIVISION,START_SCHEDULE_PK_ID
                FROM #InsertCheckItemMap;
                
                INSERT INTO TB_SYNC_LOG (OLD_QUERY,UPDATED_QUERY, IS_PHOTO,PK_ID,PK_ID_PROCESS_SYNC, CREATED_DATE)
                SELECT '',QUERY_STRING, 0,PK_ID,(SELECT TOP 1  PK_ID FROM TB_M_PROCESS_MASTER_SYNC ORDER BY PK_ID DESC), GETDATE()
                FROM #InsertCheckItemMap;
                
                DROP TABLE #InsertCheckItemMap
                
                END
                DROP TABLE #CheckItemSfxPrMapIDs
                DROP TABLE #ProcessSyncIDs
                DROP TABLE #MissingIDs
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
                log.Error("ProcessSync error PutCheckItemMappingNew: " + ex.Message);
                return -1;
            }
        }
        public int PutCheckItemMappingNewOld(ref PutCheckItemMappingNewIP ip, ref PutCheckItemMappingNewOP op)
        {
            DataSet oDsCheckItems = new DataSet();
            DataTable oDtCheckItem = new DataTable();
            DataSet oDsQuerySync = new DataSet();
            DataTable oDtQuerySync = new DataTable();
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpInspCheckItem = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            DataTable oDtUnSyncCheckItem = new DataTable();
            try
            {
                SqlConnection sqlConn = new SqlConnection(ip.databaseCon);

                if (ip.checkItemMapMaster.Count > 0)
                {
                    #region Columns - CheckItem Mapping

                    oDtCheckItem.Columns.Add("PK_ID_PROCESS", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_MODEL", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_KATASHIKI", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_SUFFIX", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_COLOR", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_AREA", typeof(decimal));
                    oDtCheckItem.Columns.Add("AREA_SEQUENCE", typeof(decimal));
                    oDtCheckItem.Columns.Add("PK_ID_INSP_CHECK_ITEM", typeof(decimal));
                    oDtCheckItem.Columns.Add("INSP_CHECK_ITEM_SEQUENCE", typeof(decimal));
                    oDtCheckItem.Columns.Add("IS_ACTIVE", typeof(Boolean));
                    oDtCheckItem.Columns.Add("CREATED_BY");
                    oDtCheckItem.Columns.Add("CREATED_DATE", typeof(DateTime));
                    oDtCheckItem.Columns.Add("UPDATE_BY");
                    oDtCheckItem.Columns.Add("UPDATE_DATE", typeof(DateTime));

                    #endregion

                    #region Assign data to dataset - CheckItem Mapping

                    for (int i = 0; i < ip.checkItemMapMaster.Count; i++)
                    {
                        DataRow chkItem = oDtCheckItem.NewRow();
                        chkItem["PK_ID_PROCESS"] = ip.checkItemMapMaster[i].PK_ID_PROCESS;
                        chkItem["PK_ID_MODEL"] = ip.checkItemMapMaster[i].PK_ID_MODEL;
                        chkItem["PK_ID_KATASHIKI"] = ip.checkItemMapMaster[i].PK_ID_KATASHIKI;
                        chkItem["PK_ID_SUFFIX"] = ip.checkItemMapMaster[i].PK_ID_SUFFIX;
                        chkItem["PK_ID_COLOR"] = ip.checkItemMapMaster[i].PK_ID_COLOR;
                        chkItem["PK_ID_AREA"] = ip.checkItemMapMaster[i].PK_ID_AREA;
                        chkItem["AREA_SEQUENCE"] = ip.checkItemMapMaster[i].AREA_SEQUENCE;
                        chkItem["PK_ID_INSP_CHECK_ITEM"] = ip.checkItemMapMaster[i].PK_ID_INSP_CHECK_ITEM;
                        chkItem["INSP_CHECK_ITEM_SEQUENCE"] = ip.checkItemMapMaster[i].INSP_CHECK_ITEM_SEQUENCE;
                        chkItem["IS_ACTIVE"] = true;
                        chkItem["CREATED_BY"] = ip.checkItemMapMaster[i].CREATED_BY != null ? ip.checkItemMapMaster[i].CREATED_BY : string.Empty;
                        chkItem["CREATED_DATE"] = DateTime.Now;
                        chkItem["UPDATE_BY"] = ip.checkItemMapMaster[i].UPDATE_BY != null ? ip.checkItemMapMaster[i].UPDATE_BY : string.Empty;
                        chkItem["UPDATE_DATE"] = DateTime.Now;

                        oDtCheckItem.Rows.Add(chkItem);
                    }
                    oDsCheckItems.Tables.Add(oDtCheckItem);

                    #endregion

                    #region DB Insertion - CheckItem Mapping

                    sqlConn.Open();
                    using (SqlBulkCopy sqlbc = new SqlBulkCopy(sqlConn))
                    {
                        sqlbc.DestinationTableName = "TB_M_CHECK_ITEM_SFX_PR_MAP";
                        sqlbc.ColumnMappings.Add("PK_ID_PROCESS", "PK_ID_PROCESS");
                        sqlbc.ColumnMappings.Add("PK_ID_MODEL", "PK_ID_MODEL");
                        sqlbc.ColumnMappings.Add("PK_ID_KATASHIKI", "PK_ID_KATASHIKI");
                        sqlbc.ColumnMappings.Add("PK_ID_SUFFIX", "PK_ID_SUFFIX");
                        sqlbc.ColumnMappings.Add("PK_ID_COLOR", "PK_ID_COLOR");
                        sqlbc.ColumnMappings.Add("PK_ID_AREA", "PK_ID_AREA");
                        sqlbc.ColumnMappings.Add("AREA_SEQUENCE", "AREA_SEQUENCE");
                        sqlbc.ColumnMappings.Add("PK_ID_INSP_CHECK_ITEM", "PK_ID_INSP_CHECK_ITEM");
                        sqlbc.ColumnMappings.Add("INSP_CHECK_ITEM_SEQUENCE", "INSP_CHECK_ITEM_SEQUENCE");
                        sqlbc.ColumnMappings.Add("IS_ACTIVE", "IS_ACTIVE");
                        sqlbc.ColumnMappings.Add("CREATED_BY", "CREATED_BY");
                        sqlbc.ColumnMappings.Add("CREATED_DATE", "CREATED_DATE");
                        sqlbc.ColumnMappings.Add("UPDATE_BY", "UPDATE_BY");
                        sqlbc.ColumnMappings.Add("UPDATE_DATE", "UPDATE_DATE");
                        sqlbc.WriteToServer(oDsCheckItems.Tables[0]);
                    }
                    #endregion

                    #region Fetch Inserted records with PK_ID

                    string strQuery = @"SELECT CK.PK_ID, CK.PK_ID_PROCESS ,CK.PK_ID_SUFFIX , CK.PK_ID_COLOR , CK.PK_ID_AREA, CK.AREA_SEQUENCE,
                                        CK.PK_ID_INSP_CHECK_ITEM, CK.INSP_CHECK_ITEM_SEQUENCE, CK.PK_ID_KATASHIKI, CK.PK_ID_MODEL, CK.IS_ACTIVE ,PM.PLANT_CD,DM.PK_ID AS PK_ID_DIVISION
                                        FROM TB_M_CHECK_ITEM_SFX_PR_MAP CK
                                        JOIN TB_M_MODEL_MASTER MM ON CK.PK_ID_MODEL = MM.PK_ID
                                        JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID 
                                        JOIN TB_M_DIVISION_MASTER DM ON CK.PK_ID_DIVISION = DM.PK_ID 
                                        WHERE CK.PK_ID NOT IN(SELECT ID FROM TB_M_PROCESS_MASTER_SYNC WHERE TABLE_NAME = 'TB_M_CHECK_ITEM_SFX_PR_MAP') ORDER BY CK.PK_ID";
                    rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncCheckItem);
                    if (rc < 0)
                    {
                        throw new Exception(errorMessage);
                    }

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
                        TB_M_CHECK_ITEM_SFX_PR_MAP item = new TB_M_CHECK_ITEM_SFX_PR_MAP();
                        item.PK_ID = Convert.ToInt32(oDtUnSyncCheckItem.Rows[0]["PK_ID"]);
                        op.checkItemMapMaster.Add(item);

                        foreach (DataRow dr in oDtUnSyncCheckItem.Rows)
                        {
                            decimal pkId = 0;
                            decimal isActive = 0;
                            decimal pkIdProcess = 0;
                            decimal pkIdSuffix = 0;
                            decimal pkIdArea = 0;
                            decimal pkIdColor = 0;
                            decimal pkIdkatashiki = 0;
                            decimal pkIdAreaSequence = 0;
                            decimal pkIdCheckSequence = 0;
                            decimal pkIdCheckitem = 0;
                            decimal pkIdModel = 0;

                            string InsertQry = string.Empty;

                            decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                            decimal.TryParse(dr["PK_ID_PROCESS"].ToString(), out pkIdProcess);
                            decimal.TryParse(dr["PK_ID_SUFFIX"].ToString(), out pkIdSuffix);
                            decimal.TryParse(dr["PK_ID_COLOR"].ToString(), out pkIdColor);
                            decimal.TryParse(dr["PK_ID_AREA"].ToString(), out pkIdArea);
                            decimal.TryParse(dr["AREA_SEQUENCE"].ToString(), out pkIdAreaSequence);
                            decimal.TryParse(dr["PK_ID_INSP_CHECK_ITEM"].ToString(), out pkIdCheckitem);
                            decimal.TryParse(dr["INSP_CHECK_ITEM_SEQUENCE"].ToString(), out pkIdCheckSequence);
                            decimal.TryParse(dr["PK_ID_KATASHIKI"].ToString(), out pkIdkatashiki);
                            decimal.TryParse(dr["PK_ID_MODEL"].ToString(), out pkIdModel);
                            decimal.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);
                            string plantCode = dr["PLANT_CD"].ToString();
                            string divisionPkId = dr["PK_ID_DIVISION"].ToString();

                            if (dr["IS_ACTIVE"].ToString() == "True")
                            {
                                isActive = 1;
                            }

                            InsertQry = @"INSERT INTO TB_M_CHECK_ITEM_SFX_PR_MAP(PK_ID,PK_ID_PROCESS,PK_ID_SUFFIX,PK_ID_COLOR,PK_ID_AREA,AREA_SEQUENCE,PK_ID_INSP_CHECK_ITEM,INSP_CHECK_ITEM_SEQUENCE,PK_ID_KATASHIKI,PK_ID_MODEL,IS_ACTIVE) VALUES ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10});";

                            List<string> param = new List<string>();
                            param.Add(pkId.ToString());
                            param.Add(pkIdProcess.ToString());
                            param.Add(pkIdSuffix.ToString());
                            param.Add(pkIdColor.ToString());
                            param.Add(pkIdArea.ToString());
                            param.Add(pkIdAreaSequence.ToString());
                            param.Add(pkIdCheckitem.ToString());
                            param.Add(pkIdCheckSequence.ToString());
                            param.Add(pkIdkatashiki.ToString());
                            param.Add(pkIdModel.ToString());
                            param.Add(isActive.ToString());

                            InsertQry = string.Format(InsertQry, param.ToArray());

                            DataRow drSyncDetails = oDtQuerySync.NewRow();
                            drSyncDetails["QUERY_STRING"] = InsertQry;
                            drSyncDetails["TABLE_NAME"] = "TB_M_CHECK_ITEM_SFX_PR_MAP";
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
