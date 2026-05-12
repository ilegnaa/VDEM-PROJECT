using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.MasterData;

namespace VDEM.Lib.BusinessLogic.MasterData
{
    public class PutMasterDataBL : BusinessLogicBC
    {
        public PutMasterDataBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        string applicationPath = string.Empty;
        public int PutMasterDataOld(ref PutMasterDataIP ip, ref PutMasterDataOP op)
        {
            DataTable oDtQuerySync = new DataTable();
            DataTable oDtUnSyncData = new DataTable();
            List<string> sParams = new List<string>();
            string strQuery = string.Empty;
            try
            {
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

                #region TB_M_SUFFIX_MASTER

                strQuery = @"SELECT SM.PK_ID,SM.VEHICLE_SUFFIX_CODE,SM.IS_ACTIVE,PM.PLANT_CD  FROM TB_M_SUFFIX_MASTER SM
                                    JOIN TB_M_PLANT_MASTER PM ON SM.PK_ID_PLANT = PM.PK_ID";
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncData);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }

                if (oDtUnSyncData != null && oDtUnSyncData.Rows != null && oDtUnSyncData.Rows.Count > 0)
                {
                    foreach (DataRow dr in oDtUnSyncData.Rows)
                    {
                        decimal pkId = 0;
                        int isActive = 0;
                        sParams = new List<string>();
                        decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                        int.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);

                        sParams.Add(pkId.ToString());
                        sParams.Add(dr["VEHICLE_SUFFIX_CODE"].ToString());
                        sParams.Add(isActive.ToString());
                        string insertQuery = @"INSERT INTO TB_M_SUFFIX_MASTER(PK_ID,VEHICLE_SUFFIX_CODE,IS_ACTIVE) VALUES({0},'{1}',{2}) ";
                        insertQuery = string.Format(insertQuery, sParams.ToArray());

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = insertQuery;
                        drSyncDetails["TABLE_NAME"] = "TB_M_SUFFIX_MASTER";
                        drSyncDetails["ID"] = pkId;
                        drSyncDetails["IMAGE_CONTENT"] = string.Empty;
                        drSyncDetails["FILE_PATH"] = string.Empty;
                        drSyncDetails["PLANT_CD"] = dr["PLANT_CD"].ToString();
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = "";

                        oDtQuerySync.Rows.Add(drSyncDetails);
                    }
                }

                #endregion

                #region TB_M_PROCESS_MASTER

                oDtUnSyncData = new DataTable();
                strQuery = @"SELECT PRM.PK_ID,PRM.PK_ID_LINE,PRM.PK_ID_PITCH,PRM.PROCESS_CODE,PRM.PROCESS_NAME,PRM.IS_ACTIVE,PM.PLANT_CD,DM.PK_ID AS PK_ID_DIVISION FROM TB_M_PROCESS_MASTER PRM
                            JOIN TB_M_DIVISION_MASTER DM ON PRM.PK_ID_DIVISION = DM.PK_ID                                
                            JOIN TB_M_PLANT_MASTER PM ON PRM.PK_ID_PLANT = PM.PK_ID";
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncData);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }

                if (oDtUnSyncData != null && oDtUnSyncData.Rows != null && oDtUnSyncData.Rows.Count > 0)
                {
                    foreach (DataRow dr in oDtUnSyncData.Rows)
                    {
                        decimal pkId = 0;
                        decimal pkIdLine = 0;
                        decimal pkIdPitch = 0;
                        int isActive = 0;
                        sParams = new List<string>();
                        decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                        decimal.TryParse(dr["PK_ID_LINE"].ToString(), out pkIdLine);
                        decimal.TryParse(dr["PK_ID_PITCH"].ToString(), out pkIdPitch);
                        int.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);

                        sParams.Add(pkId.ToString());
                        sParams.Add(pkIdLine.ToString());
                        sParams.Add(pkIdPitch.ToString());
                        sParams.Add(dr["PROCESS_CODE"].ToString());
                        sParams.Add(dr["PROCESS_NAME"].ToString());
                        sParams.Add(isActive.ToString());
                        string insertQuery = @"INSERT INTO TB_M_PROCESS_MASTER(PK_ID,PK_ID_LINE,PK_ID_PITCH,PROCESS_CODE,PROCESS_NAME,IS_ACTIVE) VALUES({0},{1},{2},'{3}','{4}',{5})";
                        insertQuery = string.Format(insertQuery, sParams.ToArray());

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = insertQuery;
                        drSyncDetails["TABLE_NAME"] = "TB_M_PROCESS_MASTER";
                        drSyncDetails["ID"] = pkId;
                        drSyncDetails["IMAGE_CONTENT"] = string.Empty;
                        drSyncDetails["FILE_PATH"] = string.Empty;
                        drSyncDetails["PLANT_CD"] = dr["PLANT_CD"].ToString();
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = dr["PK_ID_DIVISION"].ToString();

                        oDtQuerySync.Rows.Add(drSyncDetails);
                    }
                }

                #endregion

                #region TB_M_AREA_MASTER

                oDtUnSyncData = new DataTable();
                strQuery = @"SELECT PK_ID,AREA_CODE,AREA_NAME,PHOTO_PATH,IS_ACTIVE FROM TB_M_AREA_MASTER";
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncData);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }

                if (oDtUnSyncData != null && oDtUnSyncData.Rows != null && oDtUnSyncData.Rows.Count > 0)
                {
                    foreach (DataRow dr in oDtUnSyncData.Rows)
                    {
                        decimal pkId = 0;
                        int isActive = 0;
                        string imageContent = string.Empty;
                        string photoPath = dr["PHOTO_PATH"].ToString();
                        sParams = new List<string>();
                        decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                        int.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);

                        sParams.Add(pkId.ToString());
                        sParams.Add(dr["AREA_CODE"].ToString());
                        sParams.Add(dr["AREA_NAME"].ToString());
                        sParams.Add(dr["PHOTO_PATH"].ToString());
                        sParams.Add(isActive.ToString());
                        string insertQuery = @"INSERT INTO TB_M_AREA_MASTER(PK_ID,AREA_CODE,AREA_NAME,PHOTO_PATH,IS_ACTIVE) VALUES({0},'{1}','{2}','{3}',{4})";
                        insertQuery = string.Format(insertQuery, sParams.ToArray());

                        if (!string.IsNullOrEmpty(photoPath))
                        {
                            string OrginalPath = ip.applicationPath + photoPath;
                            System.IO.FileInfo chkItemFile = new System.IO.FileInfo(OrginalPath);
                            // Check if file is there  
                            if (chkItemFile.Exists)
                            {
                                byte[] filebyteArr = System.IO.File.ReadAllBytes(OrginalPath);
                                imageContent = Convert.ToBase64String(filebyteArr);
                            }
                        }

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = insertQuery;
                        drSyncDetails["TABLE_NAME"] = "TB_M_AREA_MASTER";
                        drSyncDetails["ID"] = pkId;
                        drSyncDetails["IMAGE_CONTENT"] = imageContent;
                        drSyncDetails["FILE_PATH"] = photoPath;
                        drSyncDetails["PLANT_CD"] = string.Empty;
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = string.Empty;

                        oDtQuerySync.Rows.Add(drSyncDetails);
                    }
                }

                #endregion

                #region TB_M_DEFECT_RANK_MASTER

                oDtUnSyncData = new DataTable();
                strQuery = @"SELECT PK_ID,DEFECT_RANK_NAME,DISPLAY_SEQUENCE,IS_ACTIVE FROM TB_M_DEFECT_RANK_MASTER";
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncData);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }

                if (oDtUnSyncData != null && oDtUnSyncData.Rows != null && oDtUnSyncData.Rows.Count > 0)
                {
                    foreach (DataRow dr in oDtUnSyncData.Rows)
                    {
                        decimal pkId = 0;
                        decimal DisplaySequence = 0;
                        int isActive = 0;
                        sParams = new List<string>();
                        decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                        decimal.TryParse(dr["DISPLAY_SEQUENCE"].ToString(), out DisplaySequence);
                        int.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);

                        sParams.Add(pkId.ToString());
                        sParams.Add(dr["DEFECT_RANK_NAME"].ToString());
                        sParams.Add(isActive.ToString());
                        sParams.Add(DisplaySequence.ToString());
                        string insertQuery = @"INSERT INTO TB_M_DEFECT_RANK_MASTER(PK_ID,DEFECT_RANK_NAME,IS_ACTIVE,DISPLAY_SEQUENCE) VALUES({0},'{1}',{2},{3})";
                        insertQuery = string.Format(insertQuery, sParams.ToArray());

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = insertQuery;
                        drSyncDetails["TABLE_NAME"] = "TB_M_DEFECT_RANK_MASTER";
                        drSyncDetails["ID"] = pkId;
                        drSyncDetails["IMAGE_CONTENT"] = string.Empty;
                        drSyncDetails["FILE_PATH"] = string.Empty;
                        drSyncDetails["PLANT_CD"] = string.Empty;
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = string.Empty;

                        oDtQuerySync.Rows.Add(drSyncDetails);
                    }
                }

                #endregion

                #region TB_M_DEFECT_RESP_MASTER

                oDtUnSyncData = new DataTable();
                strQuery = @"SELECT PK_ID,DEFECT_RESP_SHOP_NAME,DISPLAY_SEQUENCE,IS_ACTIVE FROM TB_M_DEFECT_RESP_MASTER";
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncData);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }

                if (oDtUnSyncData != null && oDtUnSyncData.Rows != null && oDtUnSyncData.Rows.Count > 0)
                {
                    foreach (DataRow dr in oDtUnSyncData.Rows)
                    {
                        decimal pkId = 0;
                        decimal DisplaySequence = 0;
                        int isActive = 0;
                        sParams = new List<string>();
                        decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                        decimal.TryParse(dr["DISPLAY_SEQUENCE"].ToString(), out DisplaySequence);
                        int.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);

                        sParams.Add(pkId.ToString());
                        sParams.Add(dr["DEFECT_RESP_SHOP_NAME"].ToString());
                        sParams.Add(isActive.ToString());
                        sParams.Add(DisplaySequence.ToString());
                        string insertQuery = @"INSERT INTO TB_M_DEFECT_RESP_MASTER(PK_ID,DEFECT_RESP_SHOP_NAME,IS_ACTIVE,DISPLAY_SEQUENCE) VALUES({0},'{1}',{2},{3})";
                        insertQuery = string.Format(insertQuery, sParams.ToArray());

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = insertQuery;
                        drSyncDetails["TABLE_NAME"] = "TB_M_DEFECT_RESP_MASTER";
                        drSyncDetails["ID"] = pkId;
                        drSyncDetails["IMAGE_CONTENT"] = string.Empty;
                        drSyncDetails["FILE_PATH"] = string.Empty;
                        drSyncDetails["PLANT_CD"] = string.Empty;
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = string.Empty;

                        oDtQuerySync.Rows.Add(drSyncDetails);
                    }
                }

                #endregion

                #region TB_M_DEFECT_CATAGORY_MASTER

                oDtUnSyncData = new DataTable();
                strQuery = @"SELECT PK_ID,DEFECT_CATAGORY_NAME,IS_ACTIVE FROM TB_M_DEFECT_CATAGORY_MASTER";
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncData);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }

                if (oDtUnSyncData != null && oDtUnSyncData.Rows != null && oDtUnSyncData.Rows.Count > 0)
                {
                    foreach (DataRow dr in oDtUnSyncData.Rows)
                    {
                        decimal pkId = 0;
                        int isActive = 0;
                        sParams = new List<string>();
                        decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                        int.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);

                        sParams.Add(pkId.ToString());
                        sParams.Add(dr["DEFECT_CATAGORY_NAME"].ToString());
                        sParams.Add(isActive.ToString());
                        string insertQuery = @"INSERT INTO TB_M_DEFECT_CATAGORY_MASTER(PK_ID,DEFECT_CATAGORY_NAME,IS_ACTIVE) VALUES({0},'{1}',{2})";
                        insertQuery = string.Format(insertQuery, sParams.ToArray());

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = insertQuery;
                        drSyncDetails["TABLE_NAME"] = "TB_M_DEFECT_CATAGORY_MASTER";
                        drSyncDetails["ID"] = pkId;
                        drSyncDetails["IMAGE_CONTENT"] = string.Empty;
                        drSyncDetails["FILE_PATH"] = string.Empty;
                        drSyncDetails["PLANT_CD"] = string.Empty;
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = string.Empty;


                        oDtQuerySync.Rows.Add(drSyncDetails);
                    }
                }

                #endregion

                #region TB_M_UOM_MASTER

                oDtUnSyncData = new DataTable();
                strQuery = @"SELECT PK_ID,UOM_CD,UOM_NAME,IS_ACTIVE FROM TB_M_UOM_MASTER";
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncData);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }

                if (oDtUnSyncData != null && oDtUnSyncData.Rows != null && oDtUnSyncData.Rows.Count > 0)
                {
                    foreach (DataRow dr in oDtUnSyncData.Rows)
                    {
                        decimal pkId = 0;
                        int isActive = 0;
                        sParams = new List<string>();
                        decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                        int.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);

                        sParams.Add(pkId.ToString());
                        sParams.Add(dr["UOM_CD"].ToString());
                        sParams.Add(dr["UOM_NAME"].ToString());
                        sParams.Add(isActive.ToString());
                        string insertQuery = @"INSERT INTO TB_M_UOM_MASTER(PK_ID,UOM_CD,UOM_NAME,IS_ACTIVE) VALUES({0},'{1}','{2}',{3}) ";
                        insertQuery = string.Format(insertQuery, sParams.ToArray());

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = insertQuery;
                        drSyncDetails["TABLE_NAME"] = "TB_M_UOM_MASTER";
                        drSyncDetails["ID"] = pkId;
                        drSyncDetails["IMAGE_CONTENT"] = string.Empty;
                        drSyncDetails["FILE_PATH"] = string.Empty;
                        drSyncDetails["PLANT_CD"] = string.Empty;
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = string.Empty;

                        oDtQuerySync.Rows.Add(drSyncDetails);
                    }
                }

                #endregion

                #region TB_M_ABNORMAL_GROUP

                oDtUnSyncData = new DataTable();
                strQuery = @"SELECT PK_ID,ABNORMAL_GROUP_NAME,IS_ACTIVE FROM TB_M_ABNORMAL_GROUP";
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncData);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }

                if (oDtUnSyncData != null && oDtUnSyncData.Rows != null && oDtUnSyncData.Rows.Count > 0)
                {
                    foreach (DataRow dr in oDtUnSyncData.Rows)
                    {
                        decimal pkId = 0;
                        int isActive = 0;
                        sParams = new List<string>();
                        decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                        int.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);

                        sParams.Add(pkId.ToString());
                        sParams.Add(dr["ABNORMAL_GROUP_NAME"].ToString());
                        sParams.Add(isActive.ToString());
                        string insertQuery = @"INSERT INTO TB_M_ABNORMAL_GROUP(PK_ID,ABNORMAL_GROUP_NAME,IS_ACTIVE) VALUES({0},'{1}',{2})";
                        insertQuery = string.Format(insertQuery, sParams.ToArray());

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = insertQuery;
                        drSyncDetails["TABLE_NAME"] = "TB_M_ABNORMAL_GROUP";
                        drSyncDetails["ID"] = pkId;
                        drSyncDetails["IMAGE_CONTENT"] = string.Empty;
                        drSyncDetails["FILE_PATH"] = string.Empty;
                        drSyncDetails["PLANT_CD"] = string.Empty;
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = string.Empty;

                        oDtQuerySync.Rows.Add(drSyncDetails);
                    }
                }

                #endregion

                #region TB_M_PROCESS_MASTER

                oDtUnSyncData = new DataTable();
                strQuery = @"SELECT PK_ID,PK_ID_GROUP,ABNORMAL_CONDITION_NAME,IS_ACTIVE FROM TB_M_ABNORMAL_CONDITION";
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncData);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }

                if (oDtUnSyncData != null && oDtUnSyncData.Rows != null && oDtUnSyncData.Rows.Count > 0)
                {
                    foreach (DataRow dr in oDtUnSyncData.Rows)
                    {
                        decimal pkId = 0;
                        int isActive = 0;
                        sParams = new List<string>();
                        decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                        int.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);

                        sParams.Add(pkId.ToString());
                        sParams.Add(dr["ABNORMAL_CONDITION_NAME"].ToString());
                        sParams.Add(isActive.ToString());
                        string insertQuery = @"INSERT INTO TB_M_ABNORMAL_CONDITION(PK_ID,ABNORMAL_CONDITION_NAME,IS_ACTIVE) VALUES({0},'{1}',{2})";
                        insertQuery = string.Format(insertQuery, sParams.ToArray());

                        DataRow drSyncDetails = oDtQuerySync.NewRow();
                        drSyncDetails["QUERY_STRING"] = insertQuery;
                        drSyncDetails["TABLE_NAME"] = "TB_M_ABNORMAL_CONDITION";
                        drSyncDetails["ID"] = pkId;
                        drSyncDetails["IMAGE_CONTENT"] = string.Empty;
                        drSyncDetails["FILE_PATH"] = string.Empty;
                        drSyncDetails["PLANT_CD"] = string.Empty;
                        drSyncDetails["GROUP_ID"] = "";
                        drSyncDetails["PK_ID_DIVISION"] = string.Empty;

                        oDtQuerySync.Rows.Add(drSyncDetails);
                    }
                }

                #endregion
            }
            catch (Exception Ex)
            {
                throw;
            }
            return 0;
        }
        public int PutMasterData(ref PutMasterDataIP ip, ref PutMasterDataOP op)
        {
            try
            {
                applicationPath = ip.applicationPath;
                DataTable oDtSyncQueries = new DataTable();
                string errMessage = string.Empty;
                string queryStr = string.Empty;
                List<string> queryLists = new List<string>();
                string truncateQuery = "DELETE FROM TB_M_PROCESS_MASTER_SYNC";

                rc = dbc.ExecuteSql(ref errorMessage, truncateQuery);

                #region Delete queries

                queryStr = "DELETE FROM TB_M_SUFFIX_MASTER";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_PROCESS_MASTER";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_AREA_MASTER";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_DEFECT_RANK_MASTER";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_DEFECT_RESP_MASTER";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_DEFECT_CATAGORY_MASTER";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_UOM_MASTER";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_ABNORMAL_GROUP";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_ABNORMAL_CONDITION";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_SPEC_CHECKLIST_MASTER";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_SPEC_CONDITION";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_SPEC_CHECKLIST_MAPPING";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_INSP_CHECKITEM";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_INSP_CHKITEM_GRP_MAPPING";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_CHKITEM_GR_ABNORML_CON_MAP";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_MODEL_COLOR";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_CHECK_ITEM_SFX_PR_MAP";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_REASON_MASTER";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_DEFECT_PRIORITY_MASTER";
                queryLists.Add(queryStr);
                queryStr = "DELETE FROM TB_M_AREA_MAIN";
                queryLists.Add(queryStr);

                #endregion

                SqlConnection sqlConn = new SqlConnection(ip.databaseCon);

                #region Columns - Sync Table
                oDtSyncQueries = new DataTable();
                oDtSyncQueries.Columns.Add("QUERY_STRING");
                oDtSyncQueries.Columns.Add("TABLE_NAME");
                oDtSyncQueries.Columns.Add("ID", typeof(decimal));
                oDtSyncQueries.Columns.Add("IMAGE_CONTENT");
                oDtSyncQueries.Columns.Add("FILE_PATH");
                oDtSyncQueries.Columns.Add("PLANT_CD");
                oDtSyncQueries.Columns.Add("GROUP_ID");
                oDtSyncQueries.Columns.Add("PK_ID_DIVISION");

                #endregion

                foreach (var query in queryLists)
                {
                    DataRow drSyncDetails = oDtSyncQueries.NewRow();
                    drSyncDetails["QUERY_STRING"] = query;
                    drSyncDetails["TABLE_NAME"] = string.Empty;
                    drSyncDetails["ID"] = 0;
                    drSyncDetails["IMAGE_CONTENT"] = string.Empty;
                    drSyncDetails["FILE_PATH"] = string.Empty;
                    drSyncDetails["PLANT_CD"] = string.Empty;
                    drSyncDetails["GROUP_ID"] = string.Empty;
                    drSyncDetails["PK_ID_DIVISION"] = string.Empty;

                    oDtSyncQueries.Rows.Add(drSyncDetails);
                }

                #region TB_M_SUFFIX_MASTER

                List<TB_M_SUFFIX_MASTER> osuffixData = new List<TB_M_SUFFIX_MASTER>();
                dbc.Select(ref errMessage, "", ref osuffixData);
                GetInsertQueriesForTable(ref osuffixData, ref oDtSyncQueries);

                #endregion

                #region TB_M_PROCESS_MASTER

                List<TB_M_PROCESS_MASTER> processMasterData = new List<TB_M_PROCESS_MASTER>();
                dbc.Select(ref errMessage, "", ref processMasterData);
                GetInsertQueriesForTable(ref processMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_AREA_MASTER

                List<TB_M_AREA_MASTER> areaMasterData = new List<TB_M_AREA_MASTER>();
                dbc.Select(ref errMessage, "", ref areaMasterData);
                GetInsertQueriesForTable(ref areaMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_DEFECT_RANK_MASTER

                List<TB_M_DEFECT_RANK_MASTER> rankMasterData = new List<TB_M_DEFECT_RANK_MASTER>();
                dbc.Select(ref errMessage, "", ref rankMasterData);
                GetInsertQueriesForTable(ref rankMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_DEFECT_RESP_MASTER

                List<TB_M_DEFECT_RESP_MASTER> respMasterData = new List<TB_M_DEFECT_RESP_MASTER>();
                dbc.Select(ref errMessage, "", ref respMasterData);
                GetInsertQueriesForTable(ref respMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_DEFECT_CATAGORY_MASTER

                List<TB_M_DEFECT_CATAGORY_MASTER> categoryMasterData = new List<TB_M_DEFECT_CATAGORY_MASTER>();
                dbc.Select(ref errMessage, "", ref categoryMasterData);
                GetInsertQueriesForTable(ref categoryMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_UOM_MASTER

                List<TB_M_UOM_MASTER> uomMasterData = new List<TB_M_UOM_MASTER>();
                dbc.Select(ref errMessage, "", ref uomMasterData);
                GetInsertQueriesForTable(ref uomMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_ABNORMAL_GROUP

                List<TB_M_ABNORMAL_GROUP> abnormalGrpMasterData = new List<TB_M_ABNORMAL_GROUP>();
                dbc.Select(ref errMessage, "", ref abnormalGrpMasterData);
                GetInsertQueriesForTable(ref abnormalGrpMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_ABNORMAL_CONDITION

                List<TB_M_ABNORMAL_CONDITION> abnormalConMasterData = new List<TB_M_ABNORMAL_CONDITION>();
                dbc.Select(ref errMessage, "", ref abnormalConMasterData);
                GetInsertQueriesForTable(ref abnormalConMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_SPEC_CHECKLIST_MASTER

                List<TB_M_SPEC_CHECKLIST_MASTER> specChkListMasterData = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                dbc.Select(ref errMessage, "", ref specChkListMasterData);
                GetInsertQueriesForTable(ref specChkListMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_SPEC_CONDITION

                List<TB_M_SPEC_CONDITION> SpecConditionMasterDta = new List<TB_M_SPEC_CONDITION>();
                dbc.Select(ref errMessage, "", ref SpecConditionMasterDta);
                GetInsertQueriesForTable(ref SpecConditionMasterDta, ref oDtSyncQueries);

                #endregion

                #region TB_M_SPEC_CHECKLIST_MAPPING

                List<TB_M_SPEC_CHECKLIST_MAPPING> specChkListMpngMasterData = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                dbc.Select(ref errMessage, "", ref specChkListMpngMasterData);
                GetInsertQueriesForTable(ref specChkListMpngMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_INSP_CHECKITEM

                List<TB_M_INSP_CHECKITEM> InspChkItemMasterData = new List<TB_M_INSP_CHECKITEM>();
                dbc.Select(ref errMessage, "", ref InspChkItemMasterData);
                GetInsertQueriesForTable(ref InspChkItemMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_CHKITEM_GR_ABNORML_CON_MAP

                List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> chkItemABConMapMaster = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                dbc.Select(ref errMessage, "", ref chkItemABConMapMaster);
                GetInsertQueriesForTable(ref chkItemABConMapMaster, ref oDtSyncQueries);

                #endregion

                #region TB_M_MODEL_COLOR

                List<TB_M_MODEL_COLOR> modelColorMasterData = new List<TB_M_MODEL_COLOR>();
                dbc.Select(ref errMessage, "", ref modelColorMasterData);
                GetInsertQueriesForTable(ref modelColorMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_CHECK_ITEM_SFX_PR_MAP

                List<TB_M_CHECK_ITEM_SFX_PR_MAP> chkItemSufxMapMasterData = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
                dbc.Select(ref errMessage, "", ref chkItemSufxMapMasterData);
                GetInsertQueriesForTable(ref chkItemSufxMapMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_REASON_MASTER

                List<TB_M_REASON_MASTER> reasonMasterData = new List<TB_M_REASON_MASTER>();
                dbc.Select(ref errMessage, "", ref reasonMasterData);
                GetInsertQueriesForTable(ref reasonMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_DEFECT_PRIORITY_MASTER

                List<TB_M_DEFECT_PRIORITY_MASTER> priorityMasterData = new List<TB_M_DEFECT_PRIORITY_MASTER>();
                dbc.Select(ref errMessage, "", ref priorityMasterData);
                GetInsertQueriesForTable(ref priorityMasterData, ref oDtSyncQueries);

                #endregion

                #region TB_M_AREA_MAIN

                List<TB_M_AREA_MAIN> areaMainMasterData = new List<TB_M_AREA_MAIN>();
                dbc.Select(ref errMessage, "", ref areaMainMasterData);
                GetInsertQueriesForTable(ref areaMainMasterData, ref oDtSyncQueries);

                #endregion

                #region DB Insertion - Sync Table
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
                    sqlbc.WriteToServer(oDtSyncQueries);
                }
                #endregion

                UpdatePlantCodeAfterQueryGeneration();

            }
            catch (Exception Ex)
            {

            }
            return 0;
        }

        public void UpdatePlantCodeAfterQueryGeneration()
        {
            List<string> queryLists = new List<string>();
            string strQry = string.Empty;
            try
            {
                strQry = @"UPDATE PMS SET PLANT_CD = PM.PLANT_CD FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_MODEL_COLOR TBM ON PMS.ID = TBM.PK_ID
                            LEFT JOIN TB_M_PLANT_MASTER PM ON TBM.PK_ID_PLANT = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_MODEL_COLOR'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PLANT_CD = PM.PLANT_CD FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_SUFFIX_MASTER TSM ON PMS.ID = TSM.PK_ID
                            LEFT JOIN TB_M_PLANT_MASTER PM ON TSM.PK_ID_PLANT = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_SUFFIX_MASTER' ";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PLANT_CD = PM.PLANT_CD FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_PROCESS_MASTER TBPM ON PMS.ID = TBPM.PK_ID
                            LEFT JOIN TB_M_PLANT_MASTER PM ON TBPM.PK_ID_PLANT = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_PROCESS_MASTER'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PLANT_CD = PM.PLANT_CD FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON PMS.ID = SCM.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_SPEC_CHECKLIST_MASTER' ";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PLANT_CD = PM.PLANT_CD FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_SPEC_CONDITION SC ON PMS.ID = SC.PK_ID
                            JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON SC.PK_ID_SPEC_CHECKITEM = SCM.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_SPEC_CONDITION'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PLANT_CD = PM.PLANT_CD FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_SPEC_CHECKLIST_MAPPING SCMP ON PMS.ID = SCMP.PK_ID
                            JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON SCMP.PK_ID_SPEC_CHECK_ITEM = SCM.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_SPEC_CHECKLIST_MAPPING'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PLANT_CD = PM.PLANT_CD FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_INSP_CHECKITEM IC ON PMS.ID = IC.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_INSP_CHECKITEM'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PLANT_CD = PM.PLANT_CD FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_INSP_CHKITEM_GRP_MAPPING ICM ON PMS.ID = ICM.PK_ID
                            JOIN TB_M_INSP_CHECKITEM IC ON ICM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_INSP_CHKITEM_GRP_MAPPING'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PLANT_CD = PM.PLANT_CD FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_CHKITEM_GR_ABNORML_CON_MAP CACM ON PMS.ID = CACM.PK_ID
                            JOIN TB_M_INSP_CHECKITEM IC ON CACM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_CHKITEM_GR_ABNORML_CON_MAP'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PLANT_CD = PM.PLANT_CD FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_CHECK_ITEM_SFX_PR_MAP CISPM ON PMS.ID = CISPM.PK_ID
                            JOIN TB_M_INSP_CHECKITEM IC ON CISPM.PK_ID_INSP_CHECK_ITEM = IC.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_CHECK_ITEM_SFX_PR_MAP'";
                queryLists.Add(strQry);

                rc = dbc.ExecuteSql(ref errorMessage, queryLists);
            }
            catch (Exception Ex)
            {

            }
        }

        public void UpdateDivisionIdAfterQueryGeneration()
        {
            List<string> queryLists = new List<string>();
            string strQry = string.Empty;
            try
            {
                strQry = @"UPDATE PMS SET PK_ID_DIVISION = PM.PK_ID FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_MODEL_COLOR TBM ON PMS.ID = TBM.PK_ID
                            LEFT JOIN TB_M_DIVISION_MASTER PM ON TBM.PK_ID_DIVISION = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_MODEL_COLOR'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PK_ID_DIVISION = PM.PK_ID FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_SUFFIX_MASTER TSM ON PMS.ID = TSM.PK_ID
                            LEFT JOIN TB_M_DIVISION_MASTER PM ON TSM.PK_ID_DIVISION = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_SUFFIX_MASTER' ";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PK_ID_DIVISION = PM.PK_ID FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_PROCESS_MASTER TBPM ON PMS.ID = TBPM.PK_ID
                            LEFT JOIN TB_M_DIVISION_MASTER PM ON TBPM.PK_ID_DIVISION = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_PROCESS_MASTER'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PK_ID_DIVISION = PM.PK_ID FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON PMS.ID = SCM.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_DIVISION_MASTER PM ON MM.PK_ID_DIVISION = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_SPEC_CHECKLIST_MASTER' ";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PK_ID_DIVISION = PM.PK_ID FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_SPEC_CONDITION SC ON PMS.ID = SC.PK_ID
                            JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON SC.PK_ID_SPEC_CHECKITEM = SCM.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_DIVISION_MASTER PM ON MM.PK_ID_DIVISION = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_SPEC_CONDITION'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PK_ID_DIVISION = PM.PK_ID FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_SPEC_CHECKLIST_MAPPING SCMP ON PMS.ID = SCMP.PK_ID
                            JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON SCMP.PK_ID_SPEC_CHECK_ITEM = SCM.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_DIVISION_MASTER PM ON MM.PK_ID_DIVISION = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_SPEC_CHECKLIST_MAPPING'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PK_ID_DIVISION = PM.PK_ID FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_INSP_CHECKITEM IC ON PMS.ID = IC.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_DIVISION_MASTER PM ON MM.PK_ID_DIVISION = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_INSP_CHECKITEM'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PK_ID_DIVISION = PM.PK_ID FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_INSP_CHKITEM_GRP_MAPPING ICM ON PMS.ID = ICM.PK_ID
                            JOIN TB_M_INSP_CHECKITEM IC ON ICM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_DIVISION_MASTER PM ON MM.PK_ID_DIVISION = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_INSP_CHKITEM_GRP_MAPPING'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PK_ID_DIVISION = PM.PK_ID FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_CHKITEM_GR_ABNORML_CON_MAP CACM ON PMS.ID = CACM.PK_ID
                            JOIN TB_M_INSP_CHECKITEM IC ON CACM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_DIVISION_MASTER PM ON MM.PK_ID_DIVISION = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_CHKITEM_GR_ABNORML_CON_MAP'";
                queryLists.Add(strQry);

                strQry = @"UPDATE PMS SET PK_ID_DIVISION = PM.PK_ID FROM 
                            TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_CHECK_ITEM_SFX_PR_MAP CISPM ON PMS.ID = CISPM.PK_ID
                            JOIN TB_M_INSP_CHECKITEM IC ON CISPM.PK_ID_INSP_CHECK_ITEM = IC.PK_ID
                            JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                            JOIN TB_M_DIVISION_MASTER PM ON MM.PK_ID_DIVISION = PM.PK_ID WHERE PMS.TABLE_NAME ='TB_M_CHECK_ITEM_SFX_PR_MAP'";
                queryLists.Add(strQry);

                rc = dbc.ExecuteSql(ref errorMessage, queryLists);
            }
            catch (Exception Ex)
            {

            }
        }
        public int GetInsertQueriesForTable<T>(ref List<T> mlRows,ref DataTable oDtSyncQueries)
        {
            string errMessage = string.Empty;
            for (int i = 0; i < mlRows.Count; i++)
            {
                T t1 = mlRows[i];
                Insert(ref errMessage, ref t1, ref oDtSyncQueries);
            }
            return 0;
        }
        private int Insert<T>(ref String strErrorMessage, ref T dataRow, ref DataTable oDtSyncQueries)
        {
            Type mTableName = typeof(T);
            String strTableName = mTableName.Name;  //mTableName.GetType().Name;
            Dictionary<String, int> columns = new Dictionary<String, int>();
            DataRow drSyncDetails = oDtSyncQueries.NewRow();

            //strings used to createLogQuery
            String strCommandTextForLog = " VALUES(";
            String filePathForMasterSync = String.Empty;
            List<string> syncColumns = new List<string>();

            columns = dbc.GetMasterTableDetails(strTableName);

            MemberInfo[] arrMemberInfo;
            arrMemberInfo = mTableName.GetMembers();

            // Prepare Command Text names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        if (columns.ContainsKey(strColumnName))
                        {
                            strCommandTextForLog = strCommandTextForLog + "@" + strColumnName + ", ";
                            syncColumns.Add(strColumnName);
                        }
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        return -1;
                    }
                }
            }

            strCommandTextForLog = strCommandTextForLog.TrimEnd(' ');
            strCommandTextForLog = strCommandTextForLog.TrimEnd(',');
            strCommandTextForLog = strCommandTextForLog + ");";
            strCommandTextForLog = "INSERT INTO " + strTableName + "(" + string.Join(",", syncColumns) + ")" + strCommandTextForLog;

            SqlCommand cmdForLog = new SqlCommand(strCommandTextForLog);

            // AssignValues names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;

                        var property = dataRow.GetType().GetProperty(strColumnName);
                        var value = property.GetValue(dataRow);
                        if (value == null)
                        {
                            value = DBNull.Value;
                        }
                        if (columns.ContainsKey(strColumnName))
                        {
                            cmdForLog.Parameters.AddWithValue("@" + strColumnName, value);
                            if (columns[strColumnName] == 1)
                                filePathForMasterSync = value.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        return -1;
                    }
                }
            }

            if (columns.Count > 0)
            {
                String imageContent = String.Empty;
                strCommandTextForLog = GetGeneratedSQL(cmdForLog);

                var Newproperty = dataRow.GetType().GetProperty("PK_ID");
                var Newvalue = Newproperty.GetValue(dataRow);
                strCommandTextForLog = strCommandTextForLog.Replace("@PK_ID", Newvalue.ToString());

                if (columns.ContainsValue(1))
                {
                    string filePath = applicationPath + filePathForMasterSync;
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(filePath);
                    // Check if file is there  
                    if (syncFile.Exists)
                    {
                        byte[] filebyteArr = System.IO.File.ReadAllBytes(filePath);
                        imageContent = Convert.ToBase64String(filebyteArr);
                    }
                    else
                    {
                        imageContent = "";
                    }
                }
                drSyncDetails["QUERY_STRING"] = strCommandTextForLog;
                drSyncDetails["TABLE_NAME"] = strTableName;
                drSyncDetails["ID"] = Newvalue;
                drSyncDetails["IMAGE_CONTENT"] = imageContent;
                drSyncDetails["FILE_PATH"] = filePathForMasterSync;
                drSyncDetails["PLANT_CD"] = string.Empty;
                drSyncDetails["GROUP_ID"] = "";
                drSyncDetails["PK_ID_DIVISION"] = string.Empty;
            }
            oDtSyncQueries.Rows.Add(drSyncDetails);
            return rc;
        }
        public string GetGeneratedSQL(SqlCommand cmd)
        {
            string query = cmd.CommandText;

            foreach (SqlParameter prm in cmd.Parameters)
            {
                switch (prm.SqlDbType)
                {
                    case SqlDbType.Bit:
                        int boolToInt = (bool)prm.Value ? 1 : 0;
                        query = query.Replace(prm.ParameterName, string.Format("{0}", (bool)prm.Value ? 1 : 0));
                        break;
                    case SqlDbType.Decimal:
                    case SqlDbType.BigInt:
                    case SqlDbType.SmallInt:
                    case SqlDbType.TinyInt:
                    case SqlDbType.Float:
                    case SqlDbType.Int:
                        //query = query.Replace(prm.ParameterName, string.Format("{0}", prm.Value));
                        int place = query.IndexOf(prm.ParameterName);
                        query = query.Remove(place, prm.ParameterName.Length).Insert(place, prm.Value.ToString());
                        break;
                    case SqlDbType.VarChar:
                    case SqlDbType.Char:
                    case SqlDbType.NText:
                    case SqlDbType.NVarChar:
                    case SqlDbType.Text:
                    case SqlDbType.Time:
                    case SqlDbType.Xml:
                        string replaceSingleQuotes = prm.Value.ToString().Replace("'", "''");
                        query = query.Replace(prm.ParameterName, string.Format("'{0}'", replaceSingleQuotes));
                        break;
                    case SqlDbType.DateTime:
                    case SqlDbType.DateTime2:
                    case SqlDbType.DateTimeOffset:
                        DateTime myDateTime = DateTime.Now;
                        DateTime.TryParse(prm.Value.ToString(), out myDateTime);
                        string sqlFormattedDate = myDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff");
                        query = query.Replace(prm.ParameterName, string.Format("'{0}'", sqlFormattedDate));
                        break;
                    default:
                        query = query.Replace(prm.ParameterName, string.Format("'{0}'", prm.Value));
                        break;
                }
            }

            return query;
        }
    }
}
