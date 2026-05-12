using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System;
using System.Data;
using System.Data.SqlClient;
using VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster;

namespace VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster
{
    public class PutCheckItemCommunicationMappingNewBL : BusinessLogicBC
    {
        public PutCheckItemCommunicationMappingNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new  CheckItemMapping master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemCommunicationMappingNew(ref PutCheckItemCommunicationMappingNewIP ip, ref PutCheckItemCommunicationMappingNewOP op)
        {
            List<TB_M_PROCESS_AB_COND_MAP> tmpCheckItem = new List<TB_M_PROCESS_AB_COND_MAP>();

            for (int i = 0; i < ip.checkItemCommunicationMapMaster.Count; i++)
            {
                ip.checkItemCommunicationMapMaster[i].CREATED_DATE = DateTime.Now;
                ip.checkItemCommunicationMapMaster[i].UPDATE_DATE = DateTime.Now;
                ip.checkItemCommunicationMapMaster[i].IS_ACTIVE = true;
                ip.checkItemCommunicationMapMaster[i].IS_MAPPED = true;
            }

            tmpCheckItem = ip.checkItemCommunicationMapMaster;

            rc = dbc.Save(ref errorMessage, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.checkItemCommunicationMapMaster.Add(tmpCheckItem[0]);

            return rc;
        }

        public int PutCheckItemCommunicationMappingNewOld(ref PutCheckItemCommunicationMappingNewIP ip, ref PutCheckItemCommunicationMappingNewOP op)
        {
            DataSet oDsProcesss = new DataSet();
            DataTable oDtProcess = new DataTable();
            DataSet oDsQuerySync = new DataSet();
            DataTable oDtQuerySync = new DataTable();
            List<TB_M_PROCESS_AB_COND_MAP> tmpItem = new List<TB_M_PROCESS_AB_COND_MAP>();
            DataTable oDtUnSyncCheckItem = new DataTable();
            try
            {
                SqlConnection sqlConn = new SqlConnection(ip.databaseCon);

                if (ip.checkItemCommunicationMapMaster.Count > 0)
                {
                    #region Columns - Item Mapping

                    oDtProcess.Columns.Add("PK_ID_PLANT", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_DIVISION", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_DEPT", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_LINE", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_PROCESS", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_CHECK_ITEM", typeof(decimal));
                    oDtProcess.Columns.Add("CHECK_ITEM_SEQUENCE", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_ABNORMAL_GROUP", typeof(decimal));
                    oDtProcess.Columns.Add("PK_ID_ABNORMAL_CONDITION", typeof(decimal));
                    oDtProcess.Columns.Add("IS_ACTIVE", typeof(Boolean));
                    oDtProcess.Columns.Add("CREATED_BY");
                    oDtProcess.Columns.Add("CREATED_DATE", typeof(DateTime));
                    oDtProcess.Columns.Add("UPDATE_BY");
                    oDtProcess.Columns.Add("UPDATE_DATE", typeof(DateTime));

                    #endregion

                    #region Assign data to dataset - Item Mapping

                    for (int i = 0; i < ip.checkItemCommunicationMapMaster.Count; i++)
                    {
                        DataRow process = oDtProcess.NewRow();
                        process["PK_ID_PLANT"] = ip.checkItemCommunicationMapMaster[i].PK_ID_PLANT;
                        process["PK_ID_DIVISION"] = ip.checkItemCommunicationMapMaster[i].PK_ID_DIVISION;
                        process["PK_ID_DEPT"] = ip.checkItemCommunicationMapMaster[i].PK_ID_DEPT;
                        process["PK_ID_LINE"] = ip.checkItemCommunicationMapMaster[i].PK_ID_LINE;
                        process["PK_ID_PROCESS"] = ip.checkItemCommunicationMapMaster[i].PK_ID_PROCESS;
                        process["PK_ID_CHECK_ITEM"] = ip.checkItemCommunicationMapMaster[i].PK_ID_CHECK_ITEM;
                        process["PK_ID_ABNORMAL_GROUP"] = ip.checkItemCommunicationMapMaster[i].PK_ID_ABNORMAL_GROUP;
                        process["PK_ID_ABNORMAL_CONDITION"] = ip.checkItemCommunicationMapMaster[i].PK_ID_ABNORMAL_CONDITION;
                        process["CHECK_ITEM_SEQUENCE"] = ip.checkItemCommunicationMapMaster[i].CHECK_ITEM_SEQUENCE;
                        process["IS_MAPPED"] = true;
                        process["IS_ACTIVE"] = true;
                        process["IS_SHOP_QG"] = false;
                        process["IS_PROBLEM_SOURCE"] = false;
                        process["CREATED_BY"] = ip.checkItemCommunicationMapMaster[i].CREATED_BY != null ? ip.checkItemCommunicationMapMaster[i].CREATED_BY : string.Empty;
                        process["CREATED_DATE"] = DateTime.Now;
                        process["UPDATE_BY"] = ip.checkItemCommunicationMapMaster[i].UPDATE_BY != null ? ip.checkItemCommunicationMapMaster[i].UPDATE_BY : string.Empty;
                        process["UPDATE_DATE"] = DateTime.Now;

                        oDtProcess.Rows.Add(process);
                    }
                    oDsProcesss.Tables.Add(oDtProcess);

                    #endregion

                    #region DB Insertion - Item Mapping

                    sqlConn.Open();
                    using (SqlBulkCopy sqlbc = new SqlBulkCopy(sqlConn))
                    {
                        sqlbc.DestinationTableName = "TB_M_PROCESS_AB_COND_MAP";
                        sqlbc.ColumnMappings.Add("PK_ID_PLANT", "PK_ID_PLANT");
                        sqlbc.ColumnMappings.Add("PK_ID_DIVISION", "PK_ID_DIVISION");
                        sqlbc.ColumnMappings.Add("PK_ID_DEPT", "PK_ID_DEPT");
                        sqlbc.ColumnMappings.Add("PK_ID_LINE", "PK_ID_LINE");
                        sqlbc.ColumnMappings.Add("PK_ID_PROCESS", "PK_ID_PROCESS");
                        sqlbc.ColumnMappings.Add("PK_ID_CHECK_ITEM", "PK_ID_CHECK_ITEM");
                        sqlbc.ColumnMappings.Add("PK_ID_ABNORMAL_GROUP", "PK_ID_ABNORMAL_GROUP");
                        sqlbc.ColumnMappings.Add("PK_ID_ABNORMAL_CONDITION", "PK_ID_ABNORMAL_CONDITION");
                        sqlbc.ColumnMappings.Add("CHECK_ITEM_SEQUENCE", "_CHECK_ITEM_SEQUENCE");
                        sqlbc.ColumnMappings.Add("IS_ACTIVE", "IS_ACTIVE");
                        sqlbc.ColumnMappings.Add("IS_MAPPED", "IS_MAPPED");
                        sqlbc.ColumnMappings.Add("IS_PROBLEM_SOURCE", "IS_PROBLEM_SOURCE");
                        sqlbc.ColumnMappings.Add("IS_SHOP_QG", "IS_SHOP_QG");
                        sqlbc.ColumnMappings.Add("CREATED_BY", "CREATED_BY");
                        sqlbc.ColumnMappings.Add("CREATED_DATE", "CREATED_DATE");
                        sqlbc.ColumnMappings.Add("UPDATE_BY", "UPDATE_BY");
                        sqlbc.ColumnMappings.Add("UPDATE_DATE", "UPDATE_DATE");
                        sqlbc.WriteToServer(oDsProcesss.Tables[0]);
                    }
                    #endregion

                    #region Fetch Inserted records with PK_ID

                    string strQuery = @"SELECT SM.PK_ID, SM.PK_ID_PROCESS ,SM.PK_ID_LINE  , SM.PK_ID_CHECK_ITEM, SM.CHECK_ITEM_SEQUENCE,
                                        SM.PK_ID_ABNORMAL_GROUP,SM.PK_ID_ABNORMAL_CONDITION, SM.IS_ACTIVE ,PM.PLANT_CD,DM.PK_ID
                                        FROM TB_M_PROCESS_AB_COND_MAP SM
                       
                                        JOIN TB_M_DIVISION_MASTER DM ON SM.PK_ID_DIVISION = DM.PK_ID 
                                        JOIN TB_M_PLANT_MASTER PM ON SM.PK_ID_PLANT = PM.PK_ID 
                                        WHERE SM.PK_ID NOT IN(SELECT ID FROM TB_M_PROCESS_MASTER_SYNC WHERE TABLE_NAME = 'TB_M_PROCESS_AB_COND_MAP') ORDER BY SM.PK_ID";
                    rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncCheckItem);
                    if (rc < 0)
                    {
                        throw new Exception(errorMessage);
                    }
                    TB_M_PROCESS_AB_COND_MAP item = new TB_M_PROCESS_AB_COND_MAP();
                    item.PK_ID = Convert.ToInt32(oDtUnSyncCheckItem.Rows[0]["PK_ID"]);
                    op.checkItemCommunicationMapMaster.Add(item);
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
                            decimal isMapped = 0;
                            decimal isProblemSource = 0;
                            decimal isShopQg = 0;
                            decimal pkIdPlant = 0;
                            decimal pkIdDivision = 0;
                            decimal pkIdDept = 0;
                            decimal pkIdLine = 0;
                            decimal pkIdProcess = 0;
                            decimal pkIdSequence = 0;
                            decimal pkIditem = 0;
                            decimal pkIdAbGrp = 0;
                            decimal pkIdAbCond = 0;
                            string InsertQry = string.Empty;

                            decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                            decimal.TryParse(dr["PK_ID_PROCESS"].ToString(), out pkIdProcess);
                            decimal.TryParse(dr["PK_ID_PLANT"].ToString(), out pkIdPlant);
                            decimal.TryParse(dr["PK_ID_DIVISION"].ToString(), out pkIdDivision);
                            decimal.TryParse(dr["PK_ID_DEPT"].ToString(), out pkIdDept);
                            decimal.TryParse(dr["PK_ID_CHECK_ITEM"].ToString(), out pkIditem);
                            decimal.TryParse(dr["PK_ID_ABNORMAL_GROUP"].ToString(), out pkIdAbGrp);
                            decimal.TryParse(dr["PK_ID_ABNORMAL_CONDITION"].ToString(), out pkIdAbCond);
                            decimal.TryParse(dr["CHECK_ITEM_SEQUENCE"].ToString(), out pkIdSequence);
                            decimal.TryParse(dr["IS_ACTIVE"].ToString(), out isActive);
                            decimal.TryParse(dr["IS_MAPPED"].ToString(), out isMapped);
                            decimal.TryParse(dr["IS_PROBLEM_SOURCE"].ToString(), out isProblemSource);
                            decimal.TryParse(dr["IS_SHOP_QG"].ToString(), out isShopQg);
                            string plantCode = dr["PLANT_CD"].ToString();
                            string divisionPkId = dr["PK_ID_DIVISION"].ToString();

                            if (dr["IS_ACTIVE"].ToString() == "True")
                            {
                                isActive = 1;
                            }
                            if (dr["IS_MAPPED"].ToString() == "True")
                            {
                                isMapped = 1;
                            }
                            if (dr["IS_PROBLEM_SOURCE"].ToString() == "True")
                            {
                                isProblemSource = 1;
                            }
                            if (dr["IS_SHOP_QG"].ToString() == "True")
                            {
                                isShopQg = 1;
                            }

                            InsertQry = @"INSERT INTO TB_M_PROCESS_AB_COND_MAP(PK_ID,PK_ID_PROCESS,PK_ID_PLANT,PK_ID_DIVISION,PK_ID_DEPT,PK_ID_CHECK_ITEM,CHECK_ITEM_SEQUENCE,PK_ID_ABNORMAL_GROUP,PK_ID_ABNORMAL_CONDITION,IS_ACTIVE) VALUES ({0},{1},{2},{3},{4},{5},{6},{7},{8});";

                            List<string> param = new List<string>();
                            param.Add(pkId.ToString());
                            param.Add(pkIdProcess.ToString());
                            param.Add(pkIdPlant.ToString());
                            param.Add(pkIdDivision.ToString());
                            param.Add(pkIdDept.ToString());
                            param.Add(pkIdLine.ToString());
                            param.Add(pkIditem.ToString());
                            param.Add(pkIdAbGrp.ToString());
                            param.Add(pkIdAbCond.ToString());
                            param.Add(pkIdSequence.ToString());
                            param.Add(isActive.ToString());

                            InsertQry = string.Format(InsertQry, param.ToArray());

                            DataRow drSyncDetails = oDtQuerySync.NewRow();
                            drSyncDetails["QUERY_STRING"] = InsertQry;
                            drSyncDetails["TABLE_NAME"] = "TB_M_PROCESS_AB_COND_MAP";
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
