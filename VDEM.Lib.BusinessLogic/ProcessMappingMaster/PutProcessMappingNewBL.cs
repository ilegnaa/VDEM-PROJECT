using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMappingMaster;
using System.Collections.Generic;
using System;
using System.Data;
using System.Data.SqlClient;

namespace VDEM.Lib.BusinessLogic.ProcessMappingMaster
{
    public class PutProcessMappingNewBL : BusinessLogicBC
    {
        public PutProcessMappingNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new ProcessMapping master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutProcessMappingNew(ref PutProcessMappingNewIP ip, ref PutProcessMappingNewOP op)
        {
            
            List<TB_M_PROCESS_GROUP_MAP> tmpProcess = new List<TB_M_PROCESS_GROUP_MAP>();

            for (int i = 0; i < ip.processMapMaster.Count; i++)
            {
                ip.processMapMaster[i].CREATED_DATE = DateTime.Now;
                ip.processMapMaster[i].UPDATE_DATE = DateTime.Now;
                ip.processMapMaster[i].IS_ACTIVE = true;
            }

            tmpProcess = ip.processMapMaster;

            rc = dbc.Save(ref errorMessage, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.processMapMaster.Add(tmpProcess[0]);
            return rc;
        }

        public int PutProcessMappingNewOld(ref PutProcessMappingNewIP ip, ref PutProcessMappingNewOP op)
        {
            DataSet oDsProcesss = new DataSet();
            DataTable oDtProcess = new DataTable();
            DataSet oDsQuerySync = new DataSet();
            DataTable oDtQuerySync = new DataTable();
            List<TB_M_PROCESS_GROUP_MAP> tmpInspProcess = new List<TB_M_PROCESS_GROUP_MAP>();
            DataTable oDtUnSyncProcess = new DataTable();
            try
            {
                SqlConnection sqlConn = new SqlConnection(ip.databaseCon);

                if (ip.processMapMaster.Count > 0)
                {
                    #region Columns - Process Mapping

                    oDtProcess.Columns.Add("PK_ID_PLANT", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_DIVISION", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_DEPT", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_LINE", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_PROCESS", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_GROUP", typeof(decimal));
                    oDtProcess.Columns.Add("IS_ACTIVE", typeof(Boolean));
                    oDtProcess.Columns.Add("CREATED_BY");
                    oDtProcess.Columns.Add("CREATED_DATE", typeof(DateTime));
                    oDtProcess.Columns.Add("UPDATE_BY");
                    oDtProcess.Columns.Add("UPDATE_DATE", typeof(DateTime));

                    #endregion

                    #region Assign data to dataset - Process Mapping

                    for (int i = 0; i < ip.processMapMaster.Count; i++)
                    {
                        DataRow process = oDtProcess.NewRow();
                        process["PK_ID_PLANT"] = ip.processMapMaster[i].PK_ID_PLANT;
                        process["PK_ID_DIVISION"] = ip.processMapMaster[i].PK_ID_DIVISION;
                        process["PK_ID_DEPT"] = ip.processMapMaster[i].PK_ID_DEPT;
                        process["PK_ID_LINE"] = ip.processMapMaster[i].PK_ID_LINE;
                        process["PK_ID_PROCESS"] = ip.processMapMaster[i].PK_ID_PROCESS;
                        process["PK_ID_GROUP"] = ip.processMapMaster[i].PK_ID_GROUP;
                        process["IS_ACTIVE"] = true;
                        process["CREATED_BY"] = ip.processMapMaster[i].CREATED_BY != null ? ip.processMapMaster[i].CREATED_BY : string.Empty;
                        process["CREATED_DATE"] = DateTime.Now;
                        process["UPDATE_BY"] = ip.processMapMaster[i].UPDATE_BY != null ? ip.processMapMaster[i].UPDATE_BY : string.Empty;
                        process["UPDATE_DATE"] = DateTime.Now;

                        oDtProcess.Rows.Add(process);
                    }
                    oDsProcesss.Tables.Add(oDtProcess);

                    #endregion

                    #region DB Insertion - Process Mapping

                    sqlConn.Open();
                    using (SqlBulkCopy sqlbc = new SqlBulkCopy(sqlConn))
                    {
                        sqlbc.DestinationTableName = "TB_M_PROCESS_GROUP_MAP";
                        sqlbc.ColumnMappings.Add("PK_ID_PLANT", "PK_ID_PLANT");
                        sqlbc.ColumnMappings.Add("PK_ID_DIVISION", "PK_ID_DIVISION");
                        sqlbc.ColumnMappings.Add("PK_ID_DEPT", "PK_ID_DEPT");
                        sqlbc.ColumnMappings.Add("PK_ID_LINE", "PK_ID_LINE");
                        sqlbc.ColumnMappings.Add("PK_ID_PROCESS", "PK_ID_PROCESS");
                        sqlbc.ColumnMappings.Add("PK_ID_GROUP", "PK_ID_GROUP");
                        sqlbc.ColumnMappings.Add("IS_ACTIVE", "IS_ACTIVE");
                        sqlbc.ColumnMappings.Add("CREATED_BY", "CREATED_BY");
                        sqlbc.ColumnMappings.Add("CREATED_DATE", "CREATED_DATE");
                        sqlbc.ColumnMappings.Add("UPDATE_BY", "UPDATE_BY");
                        sqlbc.ColumnMappings.Add("UPDATE_DATE", "UPDATE_DATE");
                        sqlbc.WriteToServer(oDsProcesss.Tables[0]);
                    }
                    #endregion

                    #region Fetch Inserted records with PK_ID

                    string strQuery = @"SELECT CK.PK_ID ,CK.PK_ID_PLANT , CK.PK_ID_DIVISION , CK.PK_ID_DEPT, CK.PK_ID_LINE,
                                        CK.PK_ID_PROCESS,CK.PK_ID_GROUP, CK.IS_ACTIVE ,PM.PLANT_CD,DM.PK_ID AS PK_ID_DIVISION
                                        FROM TB_M_PROCESS_GROUP_MAP CK
                                       JOIN TB_M_PLANT_MASTER PM ON CK.PK_ID_PLANT = PM.PK_ID 
                                        JOIN TB_M_DIVISION_MASTER DM ON CK.PK_ID_DIVISION = DM.PK_ID 
                                        WHERE CK.PK_ID NOT IN(SELECT ID FROM TB_M_PROCESS_MASTER_SYNC WHERE TABLE_NAME = 'TB_M_PROCESS_GROUP_MAP') ORDER BY CK.PK_ID";
                    rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncProcess);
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

                    if (oDtUnSyncProcess != null && oDtUnSyncProcess.Rows != null && oDtUnSyncProcess.Rows.Count > 0)
                    {
                        TB_M_PROCESS_GROUP_MAP item = new TB_M_PROCESS_GROUP_MAP();
                        item.PK_ID = Convert.ToInt32(oDtUnSyncProcess.Rows[0]["PK_ID"]);
                        op.processMapMaster.Add(item);

                        foreach (DataRow dr in oDtUnSyncProcess.Rows)
                        {
                            decimal pkId = 0;
                            decimal isActive = 0;
                            decimal pkIdPlant = 0;
                            decimal pkIdDivision = 0;
                            decimal pkIdDept = 0;
                            decimal pkIdLine = 0;
                            decimal pkIdProcess = 0;
                            decimal pkIdGroup = 0;

                            string InsertQry = string.Empty;

                            decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                            decimal.TryParse(dr["PK_ID_PLANT"].ToString(), out pkIdPlant);
                            decimal.TryParse(dr["PK_ID_DIVISION"].ToString(), out pkIdDivision);
                            decimal.TryParse(dr["PK_ID_DEPT"].ToString(), out pkIdDept);
                            decimal.TryParse(dr["PK_ID_LINE"].ToString(), out pkIdLine);
                            decimal.TryParse(dr["PK_ID_PROCESS"].ToString(), out pkIdProcess);
                            decimal.TryParse(dr["PK_ID_GROUP"].ToString(), out pkIdGroup);
                            decimal.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);
                            string plantCode = dr["PLANT_CD"].ToString();
                            string divisionPkId = dr["PK_ID_DIVISION"].ToString();
                            if (dr["IS_ACTIVE"].ToString() == "True")
                            {
                                isActive = 1;
                            }

                            InsertQry = @"INSERT INTO TB_M_PROCESS_GROUP_MAP(PK_ID,PK_ID_PLANT,PK_ID_DIVISION,PK_ID_DEPT,PK_ID_LINE,PK_ID_PROCESS,PK_ID_GROUP,IS_ACTIVE)  VALUES ({0},{1},{2},{3},{4},{5},{6},{7});";
                            List<string> param = new List<string>();
                            param.Add(pkId.ToString());
                            param.Add(pkIdPlant.ToString());
                            param.Add(pkIdDivision.ToString());
                            param.Add(pkIdDept.ToString());
                            param.Add(pkIdLine.ToString());
                            param.Add(pkIdProcess.ToString());
                            param.Add(pkIdGroup.ToString());
                            param.Add(isActive.ToString());

                            InsertQry = string.Format(InsertQry, param.ToArray());

                            DataRow drSyncDetails = oDtQuerySync.NewRow();
                            drSyncDetails["QUERY_STRING"] = InsertQry;
                            drSyncDetails["TABLE_NAME"] = "TB_M_PROCESS_GROUP_MAP";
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
