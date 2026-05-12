using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Data;
using System.Data.SqlClient;
using VDEM.Lib.BusinessLogic.SpecCheckItemCommunicationMappingMaster;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemCommunicationMappingMaster
{
    public class PutSpecCheckItemCommunicationMappingEditBL : BusinessLogicBC
    {
        public PutSpecCheckItemCommunicationMappingEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Spec CheckItem Mapping master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemCommunicationMappingEdit(ref PutSpecCheckItemCommunicationMappingEditIP ip, ref PutSpecCheckItemCommunicationMappingEditOP op)
        {

            List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpAddList = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpEditList = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
         
            tmpAddList = ip.SpecCheckItemCommunicationMapMaster.Where(a => a.PK_ID == 0).ToList();
            tmpEditList = ip.SpecCheckItemCommunicationMapMaster.Where(a => (a.PK_ID > 0 && a.IS_ACTIVE == true)).ToList();
            
            if (tmpAddList.Count > 0)
            {
                PutSpecCheckItemCommunicationMappingNewIP newIp = new PutSpecCheckItemCommunicationMappingNewIP();
                PutSpecCheckItemCommunicationMappingNewOP newOp = new PutSpecCheckItemCommunicationMappingNewOP();
                PutSpecCheckItemCommunicationMappingNewBL BL = new PutSpecCheckItemCommunicationMappingNewBL(ref dbc);
                newIp.SpecCheckItemCommunicationMapMaster = tmpAddList;
                newIp.databaseCon = ip.databaseCon;
                int rc = BL.PutSpecCheckItemCommunicationMappingNew(ref newIp, ref newOp);
                if (newOp.SpecCheckItemCommunicationMapMaster.Count > 0)
                {
                    op.SpecCheckItemCommunicationMapMaster = newOp.SpecCheckItemCommunicationMapMaster[0];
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


                List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpSpecCheckItemCommunicationMap = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
                for (int i = 0; i < ip.SpecCheckItemCommunicationMapMaster.Count; i++)
                {
                    if (ip.SpecCheckItemCommunicationMapMaster[i].PK_ID == 0)
                    {
                        op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.SpecCheckItemCommunicationMapMaster[i].PK_ID.ToString();
                        op.returnValue = -1;
                        return -1;
                    }
                    whereCondition = "WHERE PK_ID = " + ip.SpecCheckItemCommunicationMapMaster[i].PK_ID.ToString();

                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCheckItemCommunicationMap);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    tmpSpecCheckItemCommunicationMap[i].PK_ID_PLANT = ip.SpecCheckItemCommunicationMapMaster[i].PK_ID_PLANT;
                    tmpSpecCheckItemCommunicationMap[i].PK_ID_DIVISION = ip.SpecCheckItemCommunicationMapMaster[i].PK_ID_DIVISION;
                    tmpSpecCheckItemCommunicationMap[i].PK_ID_DEPT = ip.SpecCheckItemCommunicationMapMaster[i].PK_ID_DEPT;
                    tmpSpecCheckItemCommunicationMap[i].PK_ID_SPEC_CHECK_ITEM = ip.SpecCheckItemCommunicationMapMaster[i].PK_ID_SPEC_CHECK_ITEM;
                    tmpSpecCheckItemCommunicationMap[i].PK_ID_SPEC_CONDITION = ip.SpecCheckItemCommunicationMapMaster[i].PK_ID_SPEC_CONDITION;
                    tmpSpecCheckItemCommunicationMap[i].PK_ID_PROCESS = ip.SpecCheckItemCommunicationMapMaster[i].PK_ID_PROCESS;
                    tmpSpecCheckItemCommunicationMap[i].IS_ACTIVE = ip.SpecCheckItemCommunicationMapMaster[i].IS_ACTIVE;
                    tmpSpecCheckItemCommunicationMap[i].IS_MAPPED = ip.SpecCheckItemCommunicationMapMaster[i].IS_MAPPED;
                    tmpSpecCheckItemCommunicationMap[i].IS_PROBLEM_SOURCE = ip.SpecCheckItemCommunicationMapMaster[i].IS_PROBLEM_SOURCE;
                    tmpSpecCheckItemCommunicationMap[i].IS_SHOP_QG = ip.SpecCheckItemCommunicationMapMaster[i].IS_SHOP_QG;
                    tmpSpecCheckItemCommunicationMap[i].UPDATE_BY = ip.SpecCheckItemCommunicationMapMaster[i].UPDATE_BY;
                    tmpSpecCheckItemCommunicationMap[i].UPDATE_DATE = DateTime.Now;

                    rc = dbc.Save(ref errorMessage, ref tmpSpecCheckItemCommunicationMap);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                if (tmpSpecCheckItemCommunicationMap.Count > 0)
                {
                    op.SpecCheckItemCommunicationMapMaster = tmpSpecCheckItemCommunicationMap[0]; ;
                }



              /*  List<string> updateQuery = new List<string>();
                DataSet oDsQuerySync = new DataSet();
                DataTable oDtQuerySync = new DataTable();
                DataTable oDtUnSyncCheckItem = new DataTable();
                
                
                string strQuery = @"Select PM.PLANT_CD from TB_M_PROCESS_MASTER MM LEFT JOIN  TB_M_PLANT_MASTER PM ON PM.PK_ID = MM.PK_ID_PLANT WHERE MM.PK_ID = " + tmpEditList[0].PK_ID_PROCESS;
                rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtUnSyncCheckItem);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }


                string plantCode = oDtUnSyncCheckItem.Rows[0]["PLANT_CD"].ToString();

                string strQuery2 = @"Select DM.DIVISION_CODE from TB_M_DIVISION_MASTER DM WHERE DM.PK_ID = " + tmpEditList[0].PK_ID_DIVISION;
                rc = dbc.ExecuteSql(ref errorMessage, strQuery2, ref oDtUnSyncCheckItem);
                if (rc < 0)
                {
                    throw new Exception(errorMessage);
                }


                string divisionCode = oDtUnSyncCheckItem.Rows[0]["DIVISION_CODE"].ToString();

                #region Columns - Sync Table
                oDtQuerySync = new DataTable();
                oDtQuerySync.Columns.Add("QUERY_STRING");
                oDtQuerySync.Columns.Add("TABLE_NAME");
                oDtQuerySync.Columns.Add("ID", typeof(decimal));
                oDtQuerySync.Columns.Add("IMAGE_CONTENT");
                oDtQuerySync.Columns.Add("FILE_PATH");
                oDtQuerySync.Columns.Add("PLANT_CD");
                oDtQuerySync.Columns.Add("GROUP_ID");
                oDtQuerySync.Columns.Add("DIVISION_CODE");
                #endregion

                foreach (var item in tmpEditList)
                {
                    string InsertQry = @"UPDATE TB_M_PROCESS_SPEC_CONDITION_MAP 
                         SET PK_ID_SPEC_CHECK_ITEM = {1}, 
                             PK_ID_SPEC_CONDITION = {2}, 
                             UPDATE_BY = '{3}', 
                             UPDATE_DATE = GETDATE() 
                         WHERE PK_ID = {0}";

                    string SyncQry = @"UPDATE TB_M_PROCESS_SPEC_CONDITION_MAP 
                       SET PK_ID_SPEC_CHECK_ITEM = {1}, 
                           PK_ID_SPEC_CONDITION = {2} 
                       WHERE PK_ID = {0}";

                    string pkId = item.PK_ID.ToString();
                    string pkIdSpecCheckItem = item.PK_ID_SPEC_CHECK_ITEM.ToString();
                    string pkIdSpecCondition = item.PK_ID_SPEC_CONDITION.ToString();
                    string updateBy = item.UPDATE_BY;


                    InsertQry = string.Format(InsertQry, pkId, pkIdSpecCheckItem, pkIdSpecCondition, updateBy);
                    SyncQry = string.Format(SyncQry, pkId, pkIdSpecCheckItem, pkIdSpecCondition);


                    updateQuery.Add(InsertQry);

                    DataRow drSyncDetails = oDtQuerySync.NewRow();
                    drSyncDetails["QUERY_STRING"] = SyncQry;
                    drSyncDetails["TABLE_NAME"] = "TB_M_PROCESS_SPEC_CONDITION_MAP";
                    drSyncDetails["ID"] = item.PK_ID;
                    drSyncDetails["IMAGE_CONTENT"] = "";
                    drSyncDetails["FILE_PATH"] = "";
                    drSyncDetails["PLANT_CD"] = plantCode;
                    drSyncDetails["GROUP_ID"] = "";
                    drSyncDetails["DIVISION_CODE"] = divisionCode;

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
                    sqlbc.ColumnMappings.Add("DIVISION_CODE", "DIVISION_CODE");
                    sqlbc.WriteToServer(oDsQuerySync.Tables[0]);
                }
                #endregion*/
            }

            op.returnValue = 2;

            return rc;
        }

        public int GetSpecItemCommunicationMappingCount(ref PutSpecCheckItemCommunicationMappingEditIP ip, ref PutSpecCheckItemCommunicationMappingEditOP op)
        {
            for (int i = 0; i < ip.delValues.Count; i++)
            {
                DataTable oData = new DataTable();
                string tempQuery = "Where PK_ID_SPEC_CHECK_ITEM = '" + ip.delValues[i].specItemPkid +
                                         "' and PK_ID_SPEC_CONDITION = '" + ip.delValues[i].specConditionPkid +
                                         "' and IS_ACTIVE = 1 ";

                string strQuery = "select Count(*) as tmpRow from TB_M_PROCESS_SPEC_CONDITION_MAP " + tempQuery;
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
        public int PutSpecItemCommunicationDelete(ref PutSpecCheckItemCommunicationMappingEditIP ip, ref PutSpecCheckItemCommunicationMappingEditOP op)
        {
           
            if (ip.pkIds == null || ip.pkIds.Count == 0)
            {
                op.returnMessage = "No pkIds provided.";
                op.returnValue = -1;
                return -1;
            }

            string whereCondition = "WHERE PK_ID IN (" + string.Join(",", ip.pkIds) + ")";

            List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpConmap = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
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

            foreach (var record in tmpConmap)
            {
                record.IS_ACTIVE = false;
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
